using Microsoft.AspNetCore.Mvc;
using ProctoringApp.API.Controllers;
using ProctoringApp.API.Models;
using Xunit;

namespace ProctoringApp.Tests;

public class ExamSessionControllerTests
{
    private static Exam CreateActiveExam(int teacherId = 10, int durationMinutes = 60) => new()
    {
        Title = "Midterm Exam",
        StartTime = DateTime.UtcNow.AddMinutes(-10),
        EndTime = DateTime.UtcNow.AddMinutes(50),
        DurationMinutes = durationMinutes,
        CreatedById = teacherId,
        AccessCode = "CODE123",
        LateToleranceMinutes = 15
    };

    [Fact]
    public async Task StartExam_WithConsentAcceptedTrue_RecordsPrivacyConsentAtUtc()
    {
        await using var context = TestHelpers.CreateInMemoryContext(nameof(StartExam_WithConsentAcceptedTrue_RecordsPrivacyConsentAtUtc));
        var exam = CreateActiveExam();
        context.Exams.Add(exam);
        await context.SaveChangesAsync();

        var controller = new ExamSessionController(context, new StubMediaStorageService());
        TestHelpers.AttachUser(controller, userId: 101, role: "Student");

        var before = DateTime.UtcNow;
        var result = await controller.StartExam(exam.Id, new ExamSessionController.StartExamDto
        {
            ConsentAccepted = true
        });
        var after = DateTime.UtcNow;

        var ok = Assert.IsType<OkObjectResult>(result);
        var session = Assert.IsType<ExamSession>(ok.Value);
        Assert.Equal("InProgress", session.Status);
        Assert.NotNull(session.PrivacyConsentAtUtc);
        Assert.InRange(session.PrivacyConsentAtUtc!.Value, before, after);
    }

    [Fact]
    public async Task StartExam_WithConsentAcceptedFalse_LeavesPrivacyConsentAtUtcNull()
    {
        await using var context = TestHelpers.CreateInMemoryContext(nameof(StartExam_WithConsentAcceptedFalse_LeavesPrivacyConsentAtUtcNull));
        var exam = CreateActiveExam();
        context.Exams.Add(exam);
        await context.SaveChangesAsync();

        var controller = new ExamSessionController(context, new StubMediaStorageService());
        TestHelpers.AttachUser(controller, userId: 102, role: "Student");

        var result = await controller.StartExam(exam.Id, new ExamSessionController.StartExamDto
        {
            ConsentAccepted = false
        });

        var ok = Assert.IsType<OkObjectResult>(result);
        var session = Assert.IsType<ExamSession>(ok.Value);
        Assert.Null(session.PrivacyConsentAtUtc);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    [InlineData(121)]
    public async Task ExtendTime_InvalidAdditionalMinutes_ReturnsBadRequest(int additionalMinutes)
    {
        await using var context = TestHelpers.CreateInMemoryContext($"{nameof(ExtendTime_InvalidAdditionalMinutes_ReturnsBadRequest)}_{additionalMinutes}");
        var controller = new ExamSessionController(context, new StubMediaStorageService());
        TestHelpers.AttachUser(controller, userId: 10, role: "Teacher");

        var result = await controller.ExtendTime(sessionId: 1, new ExamSessionController.ExtendTimeDto
        {
            AdditionalMinutes = additionalMinutes
        });

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(15)]
    [InlineData(120)]
    public async Task ExtendTime_ValidAdditionalMinutes_UpdatesExtraMinutesAndRemainingSeconds(int additionalMinutes)
    {
        await using var context = TestHelpers.CreateInMemoryContext($"{nameof(ExtendTime_ValidAdditionalMinutes_UpdatesExtraMinutesAndRemainingSeconds)}_{additionalMinutes}");
        var teacher = new User { Id = 10, Username = "teacher1", PasswordHash = "hash", FullName = "Teacher One", Role = "Teacher" };
        var student = new User { Id = 20, Username = "student1", PasswordHash = "hash", FullName = "Student One", Role = "Student" };
        var exam = CreateActiveExam(teacherId: teacher.Id, durationMinutes: 60);
        context.Users.AddRange(teacher, student);
        context.Exams.Add(exam);
        await context.SaveChangesAsync();

        var session = new ExamSession
        {
            ExamId = exam.Id,
            UserId = student.Id,
            StartTime = DateTime.UtcNow.AddMinutes(-10),
            Status = "InProgress",
            ExtraMinutes = 0
        };
        context.ExamSessions.Add(session);
        await context.SaveChangesAsync();

        var controller = new ExamSessionController(context, new StubMediaStorageService());
        TestHelpers.AttachUser(controller, userId: teacher.Id, role: "Teacher");

        var result = await controller.ExtendTime(session.Id, new ExamSessionController.ExtendTimeDto
        {
            AdditionalMinutes = additionalMinutes,
            Reason = "Network disconnect"
        });

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(ok.Value);
        Assert.Equal(additionalMinutes, TestHelpers.GetProp<int>(ok.Value!, "ExtraMinutes"));

        var remainingSeconds = TestHelpers.GetProp<int>(ok.Value!, "RemainingSeconds");
        // Elapsed is ~10m (600s), so remaining is ~ (50 + additionalMinutes) * 60
        var expectedApprox = (50 + additionalMinutes) * 60;
        Assert.InRange(remainingSeconds, expectedApprox - 5, expectedApprox + 5);

        var updated = await context.ExamSessions.FindAsync(session.Id);
        Assert.Equal(additionalMinutes, updated!.ExtraMinutes);
    }

    [Fact]
    public async Task SubmitExam_ComputesScoreAndMarksSessionSubmitted()
    {
        await using var context = TestHelpers.CreateInMemoryContext(nameof(SubmitExam_ComputesScoreAndMarksSessionSubmitted));
        var exam = CreateActiveExam();
        context.Exams.Add(exam);
        await context.SaveChangesAsync();

        var q1 = new Question { ExamId = exam.Id, Content = "Q1", OptionsJSON = "[\"A\",\"B\"]", CorrectAnswer = "A", Points = 2 };
        var q2 = new Question { ExamId = exam.Id, Content = "Q2", OptionsJSON = "[\"A\",\"B\"]", CorrectAnswer = "B", Points = 3 };
        var q3 = new Question { ExamId = exam.Id, Content = "Q3", OptionsJSON = "[\"A\",\"C\"]", CorrectAnswer = "C", Points = 5 };
        context.Questions.AddRange(q1, q2, q3);

        var session = new ExamSession
        {
            ExamId = exam.Id,
            UserId = 200,
            StartTime = DateTime.UtcNow.AddMinutes(-15),
            Status = "InProgress"
        };
        context.ExamSessions.Add(session);
        await context.SaveChangesAsync();

        var controller = new ExamSessionController(context, new StubMediaStorageService());
        TestHelpers.AttachUser(controller, userId: 200, role: "Student");

        var result = await controller.SubmitExam(new ExamSessionController.SubmitDto
        {
            ExamId = exam.Id,
            Answers = new Dictionary<int, string>
            {
                [q1.Id] = "A", // correct (+2)
                [q2.Id] = "A", // wrong (+0)
                [q3.Id] = "C"  // correct (+5)
            }
        });

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(ok.Value);
        Assert.Equal(session.Id, TestHelpers.GetProp<int>(ok.Value!, "SessionId"));
        Assert.Equal(7f, TestHelpers.GetProp<float>(ok.Value!, "Score"));

        var saved = await context.ExamSessions.FindAsync(session.Id);
        Assert.Equal("Submitted", saved!.Status);
        Assert.Equal(7f, saved.TotalScore);
        Assert.NotNull(saved.SubmitTime);
        Assert.Equal(3, context.StudentAnswers.Count(sa => sa.ExamSessionId == session.Id));
        Assert.Equal(2, context.StudentAnswers.Count(sa => sa.ExamSessionId == session.Id && sa.IsCorrect));
    }
}
