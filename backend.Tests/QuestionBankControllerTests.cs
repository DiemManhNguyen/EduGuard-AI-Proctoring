using Microsoft.AspNetCore.Mvc;
using ProctoringApp.API.Controllers;
using ProctoringApp.API.DTOs.QuestionBank;
using ProctoringApp.API.Models;
using Xunit;

namespace ProctoringApp.Tests;

public class QuestionBankControllerTests
{
    [Fact]
    public async Task GetAll_TeacherSeesOnlyOwn_AdminSeesAll_WithStatsAndSubjects()
    {
        await using var context = TestHelpers.CreateInMemoryContext(nameof(GetAll_TeacherSeesOnlyOwn_AdminSeesAll_WithStatsAndSubjects));
        context.QuestionBankItems.AddRange(
            new QuestionBankItem { CreatedById = 1, Subject = "Toán", Topic = "Đạo hàm", Difficulty = "Easy", Content = "T1 Easy", OptionsJSON = "[\"A\",\"B\"]", CorrectAnswer = "A" },
            new QuestionBankItem { CreatedById = 1, Subject = "Lý", Topic = "Cơ học", Difficulty = "Hard", Content = "T1 Hard", OptionsJSON = "[\"A\",\"B\"]", CorrectAnswer = "B" },
            new QuestionBankItem { CreatedById = 2, Subject = "Hóa", Topic = "Hữu cơ", Difficulty = "Medium", Content = "T2 Medium", OptionsJSON = "[\"A\",\"B\"]", CorrectAnswer = "A" }
        );
        await context.SaveChangesAsync();

        var controller = new QuestionBankController(context);
        TestHelpers.AttachUser(controller, userId: 1, role: "Teacher");

        var teacherResult = Assert.IsType<OkObjectResult>(await controller.GetAll(null, null, null, null));
        var teacherItems = TestHelpers.GetProp<List<QuestionBankItem>>(teacherResult.Value!, "items");
        var teacherSubjects = TestHelpers.GetProp<List<string>>(teacherResult.Value!, "subjects");
        var teacherStats = TestHelpers.GetProp<object>(teacherResult.Value!, "stats");

        Assert.Equal(2, teacherItems.Count);
        Assert.Equal(new[] { "Lý", "Toán" }, teacherSubjects);
        Assert.Equal(2, TestHelpers.GetProp<int>(teacherStats, "total"));
        Assert.Equal(1, TestHelpers.GetProp<int>(teacherStats, "easy"));
        Assert.Equal(0, TestHelpers.GetProp<int>(teacherStats, "medium"));
        Assert.Equal(1, TestHelpers.GetProp<int>(teacherStats, "hard"));

        TestHelpers.AttachUser(controller, userId: 99, role: "Admin");
        var adminResult = Assert.IsType<OkObjectResult>(await controller.GetAll(null, null, null, null));
        var adminItems = TestHelpers.GetProp<List<QuestionBankItem>>(adminResult.Value!, "items");
        Assert.Equal(3, adminItems.Count);
    }

    [Fact]
    public async Task UpdateAndDelete_NonOwnerTeacher_ReturnsForbid_OwnerSucceeds()
    {
        await using var context = TestHelpers.CreateInMemoryContext(nameof(UpdateAndDelete_NonOwnerTeacher_ReturnsForbid_OwnerSucceeds));
        var item = new QuestionBankItem
        {
            CreatedById = 1,
            Subject = "CNTT",
            Topic = "Cơ sở dữ liệu",
            Difficulty = "Medium",
            Content = "SQL là gì?",
            OptionsJSON = "[\"A\",\"B\"]",
            CorrectAnswer = "A"
        };
        context.QuestionBankItems.Add(item);
        await context.SaveChangesAsync();

        var controller = new QuestionBankController(context);
        TestHelpers.AttachUser(controller, userId: 2, role: "Teacher");

        var updateDto = new CreateQuestionBankItemDto
        {
            Subject = "CNTT",
            Topic = "SQL",
            Difficulty = "Hard",
            Content = "Updated?",
            OptionsJSON = "[\"A\",\"B\"]",
            CorrectAnswer = "B",
            Points = 2
        };

        Assert.IsType<ForbidResult>(await controller.Update(item.Id, updateDto));
        Assert.IsType<ForbidResult>(await controller.Delete(item.Id));

        TestHelpers.AttachUser(controller, userId: 1, role: "Teacher");
        var updatedResult = Assert.IsType<OkObjectResult>(await controller.Update(item.Id, updateDto));
        var updatedItem = Assert.IsType<QuestionBankItem>(updatedResult.Value);
        Assert.Equal("Hard", updatedItem.Difficulty);
        Assert.Equal("Updated?", updatedItem.Content);

        Assert.IsType<OkObjectResult>(await controller.Delete(item.Id));
        Assert.Empty(context.QuestionBankItems);
    }

    [Fact]
    public async Task BulkCreate_ValidAndOver500Validation()
    {
        await using var context = TestHelpers.CreateInMemoryContext(nameof(BulkCreate_ValidAndOver500Validation));
        var controller = new QuestionBankController(context);
        TestHelpers.AttachUser(controller, userId: 1, role: "Teacher");

        var over500 = Enumerable.Range(1, 501).Select(i => new BulkQuestionBankItemDto
        {
            Content = $"Câu {i}",
            OptionsJSON = "[\"A\",\"B\"]",
            CorrectAnswer = "A"
        }).ToList();

        var badResult = await controller.BulkCreate(new BulkCreateQuestionBankDto
        {
            Subject = "Toán",
            Difficulty = "Easy",
            Questions = over500
        });
        Assert.IsType<BadRequestObjectResult>(badResult);

        var okResult = Assert.IsType<OkObjectResult>(await controller.BulkCreate(new BulkCreateQuestionBankDto
        {
            Subject = "Toán",
            Topic = "Tích phân",
            Difficulty = "Medium",
            Questions = new List<BulkQuestionBankItemDto>
            {
                new() { Content = "Q1", OptionsJSON = "[\"A\",\"B\"]", CorrectAnswer = "A", Points = 1 },
                new() { Content = "Q2", OptionsJSON = "[\"A\",\"B\"]", CorrectAnswer = "B", Points = 2, Difficulty = "Hard" }
            }
        }));

        Assert.Equal(2, TestHelpers.GetProp<int>(okResult.Value!, "Count"));
        Assert.Equal(2, context.QuestionBankItems.Count());
        Assert.Equal(1, context.QuestionBankItems.Count(q => q.Difficulty == "Hard"));
    }

    [Fact]
    public async Task GenerateMatrix_SufficientQuestions_ReturnsUniqueRandomSample()
    {
        await using var context = TestHelpers.CreateInMemoryContext(nameof(GenerateMatrix_SufficientQuestions_ReturnsUniqueRandomSample));
        for (int i = 1; i <= 5; i++)
        {
            context.QuestionBankItems.Add(new QuestionBankItem { CreatedById = 1, Subject = "Mạng máy tính", Topic = "TCP/IP", Difficulty = "Easy", Content = $"Easy {i}", OptionsJSON = "[\"A\",\"B\"]", CorrectAnswer = "A" });
            context.QuestionBankItems.Add(new QuestionBankItem { CreatedById = 1, Subject = "Mạng máy tính", Topic = "TCP/IP", Difficulty = "Medium", Content = $"Medium {i}", OptionsJSON = "[\"A\",\"B\"]", CorrectAnswer = "B" });
            context.QuestionBankItems.Add(new QuestionBankItem { CreatedById = 1, Subject = "Mạng máy tính", Topic = "TCP/IP", Difficulty = "Hard", Content = $"Hard {i}", OptionsJSON = "[\"A\",\"B\"]", CorrectAnswer = "C" });
        }
        // Another teacher's question should not be included for Teacher 1
        context.QuestionBankItems.Add(new QuestionBankItem { CreatedById = 2, Subject = "Mạng máy tính", Topic = "TCP/IP", Difficulty = "Easy", Content = "Other Teacher", OptionsJSON = "[\"A\",\"B\"]", CorrectAnswer = "A" });
        await context.SaveChangesAsync();

        var controller = new QuestionBankController(context);
        TestHelpers.AttachUser(controller, userId: 1, role: "Teacher");

        var result = Assert.IsType<OkObjectResult>(await controller.GenerateMatrix(new GenerateMatrixDto
        {
            Subject = "Mạng máy tính",
            Topic = "TCP",
            EasyCount = 2,
            MediumCount = 3,
            HardCount = 1
        }));

        var questions = TestHelpers.GetProp<List<QuestionBankItem>>(result.Value!, "Questions");
        Assert.Equal(6, questions.Count);
        Assert.Equal(6, questions.Select(q => q.Id).Distinct().Count());
        Assert.Equal(2, questions.Count(q => q.Difficulty == "Easy"));
        Assert.Equal(3, questions.Count(q => q.Difficulty == "Medium"));
        Assert.Equal(1, questions.Count(q => q.Difficulty == "Hard"));
        Assert.All(questions, q => Assert.Equal(1, q.CreatedById));
    }

    [Fact]
    public async Task GenerateMatrix_InsufficientTier_ReturnsBadRequestWithVietnameseMessage()
    {
        await using var context = TestHelpers.CreateInMemoryContext(nameof(GenerateMatrix_InsufficientTier_ReturnsBadRequestWithVietnameseMessage));
        context.QuestionBankItems.Add(new QuestionBankItem { CreatedById = 1, Subject = "Lập trình C#", Difficulty = "Easy", Content = "E1", OptionsJSON = "[\"A\",\"B\"]", CorrectAnswer = "A" });
        context.QuestionBankItems.Add(new QuestionBankItem { CreatedById = 1, Subject = "Lập trình C#", Difficulty = "Medium", Content = "M1", OptionsJSON = "[\"A\",\"B\"]", CorrectAnswer = "A" });
        await context.SaveChangesAsync();

        var controller = new QuestionBankController(context);
        TestHelpers.AttachUser(controller, userId: 1, role: "Teacher");

        var result = Assert.IsType<BadRequestObjectResult>(await controller.GenerateMatrix(new GenerateMatrixDto
        {
            Subject = "Lập trình C#",
            EasyCount = 2,
            MediumCount = 1,
            HardCount = 1
        }));

        var message = TestHelpers.GetProp<string>(result.Value!, "Message");
        Assert.Contains("Không đủ câu hỏi", message);
        Assert.Contains("Mức Dễ cần 2 nhưng chỉ có 1", message);
        Assert.Contains("Mức Khó cần 1 nhưng chỉ có 0", message);
    }
}
