using Microsoft.AspNetCore.Mvc;
using ProctoringApp.API.Controllers;
using ProctoringApp.API.DTOs.Question;
using ProctoringApp.API.Models;
using Xunit;

namespace ProctoringApp.Tests;

public class QuestionControllerTests
{
    [Fact]
    public async Task AddQuestionsBulk_EmptyList_ReturnsBadRequest()
    {
        await using var context = TestHelpers.CreateInMemoryContext(nameof(AddQuestionsBulk_EmptyList_ReturnsBadRequest));
        var controller = new QuestionController(context, new StubMediaStorageService());
        TestHelpers.AttachUser(controller, userId: 1, role: "Teacher");

        var result = await controller.AddQuestionsBulk(new BulkCreateQuestionsDto
        {
            ExamId = 1,
            Questions = new List<BulkQuestionItemDto>()
        });

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task AddQuestionsBulk_Over500Questions_ReturnsBadRequest()
    {
        await using var context = TestHelpers.CreateInMemoryContext(nameof(AddQuestionsBulk_Over500Questions_ReturnsBadRequest));
        var controller = new QuestionController(context, new StubMediaStorageService());
        TestHelpers.AttachUser(controller, userId: 1, role: "Teacher");

        var items = Enumerable.Range(1, 501).Select(i => new BulkQuestionItemDto
        {
            Content = $"Question {i}",
            OptionsJSON = "[\"A\",\"B\"]",
            CorrectAnswer = "A",
            Points = 1
        }).ToList();

        var result = await controller.AddQuestionsBulk(new BulkCreateQuestionsDto
        {
            ExamId = 1,
            Questions = items
        });

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task AddQuestionsBulk_NonOwnerTeacher_ReturnsForbid()
    {
        await using var context = TestHelpers.CreateInMemoryContext(nameof(AddQuestionsBulk_NonOwnerTeacher_ReturnsForbid));
        var exam = new Exam
        {
            Title = "Owned by Teacher 1",
            StartTime = DateTime.UtcNow,
            EndTime = DateTime.UtcNow.AddHours(1),
            DurationMinutes = 60,
            CreatedById = 1
        };
        context.Exams.Add(exam);
        await context.SaveChangesAsync();

        var controller = new QuestionController(context, new StubMediaStorageService());
        TestHelpers.AttachUser(controller, userId: 2, role: "Teacher");

        var result = await controller.AddQuestionsBulk(new BulkCreateQuestionsDto
        {
            ExamId = exam.Id,
            Questions = new List<BulkQuestionItemDto>
            {
                new() { Content = "Q1", OptionsJSON = "[\"A\",\"B\"]", CorrectAnswer = "A", Points = 1 }
            }
        });

        Assert.IsType<ForbidResult>(result);
    }

    [Fact]
    public async Task AddQuestionsBulk_ExamAlreadyHasSessions_ReturnsBadRequest()
    {
        await using var context = TestHelpers.CreateInMemoryContext(nameof(AddQuestionsBulk_ExamAlreadyHasSessions_ReturnsBadRequest));
        var exam = new Exam
        {
            Title = "Started Exam",
            StartTime = DateTime.UtcNow.AddMinutes(-10),
            EndTime = DateTime.UtcNow.AddMinutes(50),
            DurationMinutes = 60,
            CreatedById = 1
        };
        context.Exams.Add(exam);
        await context.SaveChangesAsync();

        context.ExamSessions.Add(new ExamSession
        {
            ExamId = exam.Id,
            UserId = 99,
            StartTime = DateTime.UtcNow.AddMinutes(-5),
            Status = "InProgress"
        });
        await context.SaveChangesAsync();

        var controller = new QuestionController(context, new StubMediaStorageService());
        TestHelpers.AttachUser(controller, userId: 1, role: "Teacher");

        var result = await controller.AddQuestionsBulk(new BulkCreateQuestionsDto
        {
            ExamId = exam.Id,
            Questions = new List<BulkQuestionItemDto>
            {
                new() { Content = "Q1", OptionsJSON = "[\"A\",\"B\"]", CorrectAnswer = "A", Points = 1 }
            }
        });

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task AddQuestionsBulk_ValidBatch_InsertsAndNormalizesQuestions()
    {
        await using var context = TestHelpers.CreateInMemoryContext(nameof(AddQuestionsBulk_ValidBatch_InsertsAndNormalizesQuestions));
        var exam = new Exam
        {
            Title = "Clean Exam",
            StartTime = DateTime.UtcNow.AddHours(1),
            EndTime = DateTime.UtcNow.AddHours(2),
            DurationMinutes = 60,
            CreatedById = 1
        };
        context.Exams.Add(exam);
        await context.SaveChangesAsync();

        var controller = new QuestionController(context, new StubMediaStorageService());
        TestHelpers.AttachUser(controller, userId: 1, role: "Teacher");

        var result = await controller.AddQuestionsBulk(new BulkCreateQuestionsDto
        {
            ExamId = exam.Id,
            Questions = new List<BulkQuestionItemDto>
            {
                new()
                {
                    Content = "  What is 2 + 2?  ",
                    OptionsJSON = "[\"A. 3\",\"B. 4\"]",
                    CorrectAnswer = " b ",
                    Points = 2,
                    ImageUrl = "   "
                },
                new()
                {
                    Content = "Capital of France?",
                    OptionsJSON = "[\"A. Paris\",\"B. Lyon\"]",
                    CorrectAnswer = "a",
                    Points = 0, // should default to 1
                    ImageUrl = " https://cdn.example.com/q2.png "
                }
            }
        });

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(ok.Value);
        Assert.Equal(2, TestHelpers.GetProp<int>(ok.Value!, "Count"));

        var saved = context.Questions.Where(q => q.ExamId == exam.Id).OrderBy(q => q.Id).ToList();
        Assert.Equal(2, saved.Count);

        Assert.Equal("What is 2 + 2?", saved[0].Content);
        Assert.Equal("B", saved[0].CorrectAnswer);
        Assert.Equal(2, saved[0].Points);
        Assert.Null(saved[0].ImageUrl);

        Assert.Equal("Capital of France?", saved[1].Content);
        Assert.Equal("A", saved[1].CorrectAnswer);
        Assert.Equal(1, saved[1].Points);
        Assert.Equal("https://cdn.example.com/q2.png", saved[1].ImageUrl);
    }
}
