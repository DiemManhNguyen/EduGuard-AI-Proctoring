using Microsoft.AspNetCore.Mvc;
using ProctoringApp.API.Controllers;
using ProctoringApp.API.Models;
using Xunit;

namespace ProctoringApp.Tests;

public class ExamControllerTests
{
    [Theory]
    [InlineData(0, 10f)]
    [InlineData(25, 7.5f)]
    [InlineData(50, 5f)]
    public async Task ApplyPenalty_ValidPercent_DeductsFromRawScoreAndUpdatesTotalScore(int penaltyPercent, float expectedTotalScore)
    {
        await using var context = TestHelpers.CreateInMemoryContext($"{nameof(ApplyPenalty_ValidPercent_DeductsFromRawScoreAndUpdatesTotalScore)}_{penaltyPercent}");
        var teacher = new User { Id = 1, Username = "teacher", PasswordHash = "hash", FullName = "Teacher", Role = "Teacher" };
        var student = new User { Id = 2, Username = "student", PasswordHash = "hash", FullName = "Student", Role = "Student" };
        var exam = new Exam
        {
            Title = "Penalty Exam",
            StartTime = DateTime.UtcNow.AddHours(-1),
            EndTime = DateTime.UtcNow.AddHours(1),
            DurationMinutes = 60,
            CreatedById = teacher.Id
        };
        context.Users.AddRange(teacher, student);
        context.Exams.Add(exam);
        await context.SaveChangesAsync();

        var q1 = new Question { ExamId = exam.Id, Content = "Q1", OptionsJSON = "[\"A\",\"B\"]", CorrectAnswer = "A", Points = 5 };
        var q2 = new Question { ExamId = exam.Id, Content = "Q2", OptionsJSON = "[\"A\",\"B\"]", CorrectAnswer = "B", Points = 5 };
        context.Questions.AddRange(q1, q2);

        var session = new ExamSession
        {
            ExamId = exam.Id,
            UserId = student.Id,
            StartTime = DateTime.UtcNow.AddMinutes(-30),
            SubmitTime = DateTime.UtcNow.AddMinutes(-5),
            Status = "Submitted",
            TotalScore = 10f
        };
        context.ExamSessions.Add(session);
        await context.SaveChangesAsync();

        context.StudentAnswers.AddRange(
            new StudentAnswer { ExamSessionId = session.Id, QuestionId = q1.Id, SelectedOption = "A", IsCorrect = true },
            new StudentAnswer { ExamSessionId = session.Id, QuestionId = q2.Id, SelectedOption = "B", IsCorrect = true }
        );
        await context.SaveChangesAsync();

        var sessionController = new ExamSessionController(context, new StubMediaStorageService());
        TestHelpers.AttachUser(sessionController, userId: teacher.Id, role: "Teacher");

        var result = await sessionController.ApplyPenalty(session.Id, new ExamSessionController.ApplyPenaltyDto
        {
            PenaltyPercent = penaltyPercent
        });

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(ok.Value);
        Assert.Equal(10, TestHelpers.GetProp<int>(ok.Value!, "RawScore"));
        Assert.Equal(penaltyPercent, TestHelpers.GetProp<int>(ok.Value!, "PenaltyPercent"));
        Assert.Equal(expectedTotalScore, TestHelpers.GetProp<float>(ok.Value!, "TotalScore"));

        var updated = await context.ExamSessions.FindAsync(session.Id);
        Assert.Equal(penaltyPercent, updated!.PenaltyPercent);
        Assert.Equal(expectedTotalScore, updated.TotalScore);
        Assert.True(updated.IsReviewed);
    }

    [Fact]
    public async Task GetLeaderboard_UsesPenalizedTotalScoreForRankingAndScore10()
    {
        await using var context = TestHelpers.CreateInMemoryContext(nameof(GetLeaderboard_UsesPenalizedTotalScoreForRankingAndScore10));
        var teacher = new User { Id = 1, Username = "teacher", PasswordHash = "hash", FullName = "Teacher", Role = "Teacher" };
        var studentA = new User { Id = 2, Username = "sv01", PasswordHash = "hash", FullName = "Student A", Role = "Student" };
        var studentB = new User { Id = 3, Username = "sv02", PasswordHash = "hash", FullName = "Student B", Role = "Student" };
        var exam = new Exam
        {
            Title = "Leaderboard Exam",
            StartTime = DateTime.UtcNow.AddHours(-2),
            EndTime = DateTime.UtcNow.AddHours(-1),
            DurationMinutes = 60,
            CreatedById = teacher.Id
        };
        context.Users.AddRange(teacher, studentA, studentB);
        context.Exams.Add(exam);
        await context.SaveChangesAsync();

        context.Questions.Add(new Question { ExamId = exam.Id, Content = "Q1", OptionsJSON = "[\"A\",\"B\"]", CorrectAnswer = "A", Points = 10 });
        context.ExamSessions.AddRange(
            new ExamSession
            {
                ExamId = exam.Id,
                UserId = studentA.Id,
                StartTime = DateTime.UtcNow.AddHours(-2),
                SubmitTime = DateTime.UtcNow.AddMinutes(-90),
                Status = "Submitted",
                PenaltyPercent = 0,
                TotalScore = 8f
            },
            new ExamSession
            {
                ExamId = exam.Id,
                UserId = studentB.Id,
                StartTime = DateTime.UtcNow.AddHours(-2),
                SubmitTime = DateTime.UtcNow.AddMinutes(-95),
                Status = "Submitted",
                PenaltyPercent = 50,
                TotalScore = 5f // 10 raw deducted by 50%
            }
        );
        await context.SaveChangesAsync();

        var controller = new ExamController(context);
        TestHelpers.AttachUser(controller, userId: teacher.Id, role: "Teacher");

        var result = await controller.GetLeaderboard(exam.Id);
        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(ok.Value);

        var sessions = TestHelpers.GetProp<IEnumerable<object>>(ok.Value!, "Leaderboard").ToList();
        Assert.Equal(2, sessions.Count);

        Assert.Equal(studentA.Id, TestHelpers.GetProp<int>(sessions[0], "StudentId"));
        Assert.Equal(8f, TestHelpers.GetProp<float>(sessions[0], "TotalScore"));
        Assert.Equal(8.0, TestHelpers.GetProp<double>(sessions[0], "Score10"));

        Assert.Equal(studentB.Id, TestHelpers.GetProp<int>(sessions[1], "StudentId"));
        Assert.Equal(5f, TestHelpers.GetProp<float>(sessions[1], "TotalScore"));
        Assert.Equal(5.0, TestHelpers.GetProp<double>(sessions[1], "Score10"));
    }

    [Fact]
    public async Task GetItemAnalysis_GroupsKelleyByRawScoreWhileSummaryUsesPenalizedTotalScore()
    {
        await using var context = TestHelpers.CreateInMemoryContext(nameof(GetItemAnalysis_GroupsKelleyByRawScoreWhileSummaryUsesPenalizedTotalScore));
        var teacher = new User { Id = 1, Username = "teacher", PasswordHash = "hash", FullName = "Teacher", Role = "Teacher" };
        var student1 = new User { Id = 2, Username = "sv01", PasswordHash = "hash", FullName = "Student One", Role = "Student" };
        var student2 = new User { Id = 3, Username = "sv02", PasswordHash = "hash", FullName = "Student Two", Role = "Student" };
        var exam = new Exam
        {
            Title = "Item Analysis Exam",
            StartTime = DateTime.UtcNow.AddHours(-2),
            EndTime = DateTime.UtcNow.AddHours(-1),
            DurationMinutes = 60,
            CreatedById = teacher.Id
        };
        context.Users.AddRange(teacher, student1, student2);
        context.Exams.Add(exam);
        await context.SaveChangesAsync();

        // MaxScore = 10 (Q1=6, Q2=4)
        var q1 = new Question { ExamId = exam.Id, Content = "Q1", OptionsJSON = "[\"A\",\"B\"]", CorrectAnswer = "A", Points = 6 };
        var q2 = new Question { ExamId = exam.Id, Content = "Q2", OptionsJSON = "[\"A\",\"B\"]", CorrectAnswer = "B", Points = 4 };
        context.Questions.AddRange(q1, q2);

        // Student 1: RawScore = 10, PenaltyPercent = 50 => TotalScore = 5.0
        // Student 2: RawScore = 6,  PenaltyPercent = 0  => TotalScore = 6.0
        // Note: TotalScore(Student 2) > TotalScore(Student 1), but RawScore(Student 1) > RawScore(Student 2).
        var s1 = new ExamSession
        {
            ExamId = exam.Id,
            UserId = student1.Id,
            StartTime = DateTime.UtcNow.AddHours(-2),
            SubmitTime = DateTime.UtcNow.AddMinutes(-90),
            Status = "Submitted",
            PenaltyPercent = 50,
            TotalScore = 5f
        };
        var s2 = new ExamSession
        {
            ExamId = exam.Id,
            UserId = student2.Id,
            StartTime = DateTime.UtcNow.AddHours(-2),
            SubmitTime = DateTime.UtcNow.AddMinutes(-85),
            Status = "Submitted",
            PenaltyPercent = 0,
            TotalScore = 6f
        };
        context.ExamSessions.AddRange(s1, s2);
        await context.SaveChangesAsync();

        context.StudentAnswers.AddRange(
            new StudentAnswer { ExamSessionId = s1.Id, QuestionId = q1.Id, SelectedOption = "A", IsCorrect = true },
            new StudentAnswer { ExamSessionId = s1.Id, QuestionId = q2.Id, SelectedOption = "B", IsCorrect = true },
            new StudentAnswer { ExamSessionId = s2.Id, QuestionId = q1.Id, SelectedOption = "A", IsCorrect = true },
            new StudentAnswer { ExamSessionId = s2.Id, QuestionId = q2.Id, SelectedOption = "A", IsCorrect = false }
        );
        await context.SaveChangesAsync();

        var controller = new ExamController(context);
        TestHelpers.AttachUser(controller, userId: teacher.Id, role: "Teacher");

        var result = await controller.GetItemAnalysis(exam.Id);
        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(ok.Value);

        // ClassSummary uses TotalScore (5.0 and 6.0 -> average 5.5 on 10-pt scale)
        var summary = TestHelpers.GetProp<object>(ok.Value!, "ClassSummary");
        Assert.Equal(5.5, TestHelpers.GetProp<double>(summary, "AverageScore10"));

        // Kelley 27% grouping uses RawScore: High={s1}, Low={s2}
        // For Q2: s1 answered B (correct), s2 answered A (wrong) => PHigh=1.0, PLow=0.0, DiscriminationD=1.0
        var analyzedQuestions = TestHelpers.GetProp<IEnumerable<object>>(ok.Value!, "Questions").ToList();
        Assert.Equal(2, analyzedQuestions.Count);

        var q2Analysis = analyzedQuestions[1];
        Assert.Equal(1.0, TestHelpers.GetProp<double>(q2Analysis, "PHigh"));
        Assert.Equal(0.0, TestHelpers.GetProp<double>(q2Analysis, "PLow"));
        Assert.Equal(1.0, TestHelpers.GetProp<double>(q2Analysis, "DiscriminationD"));
    }
}
