using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Logging.Abstractions;
using ProctoringApp.API.Controllers;
using ProctoringApp.API.Models;
using ProctoringApp.API.Services;
using Xunit;

namespace ProctoringApp.Tests;

public class AdminStorageCleanupTests
{
    private static async Task<(Exam oldExam, Exam recentExam, ExamSession oldSession, ExamSession recentSession)> SeedStorageTestDataAsync(
        ProctoringApp.API.Data.ApplicationDbContext context)
    {
        var teacher = new User { Id = 1, Username = "teacher1", PasswordHash = "h", FullName = "Teacher", Role = "Teacher" };
        var student = new User { Id = 2, Username = "student1", PasswordHash = "h", FullName = "Student", Role = "Student" };
        context.Users.AddRange(teacher, student);

        var oldExam = new Exam
        {
            Title = "Old Exam",
            StartTime = DateTime.UtcNow.AddDays(-50),
            EndTime = DateTime.UtcNow.AddDays(-45),
            DurationMinutes = 60,
            CreatedById = teacher.Id,
            AccessCode = "OLD1"
        };

        var recentExam = new Exam
        {
            Title = "Recent Exam",
            StartTime = DateTime.UtcNow.AddDays(-6),
            EndTime = DateTime.UtcNow.AddDays(-5),
            DurationMinutes = 60,
            CreatedById = teacher.Id,
            AccessCode = "REC1"
        };

        var activeExam = new Exam
        {
            Title = "Active Exam",
            StartTime = DateTime.UtcNow.AddMinutes(-15),
            EndTime = DateTime.UtcNow.AddMinutes(45),
            DurationMinutes = 60,
            CreatedById = teacher.Id,
            AccessCode = "ACT1"
        };

        context.Exams.AddRange(oldExam, recentExam, activeExam);
        await context.SaveChangesAsync();

        var oldSession = new ExamSession
        {
            ExamId = oldExam.Id,
            UserId = student.Id,
            StartTime = oldExam.StartTime.AddMinutes(1),
            SubmitTime = oldExam.StartTime.AddMinutes(40),
            TotalScore = 8.5f,
            Status = "Submitted",
            CheckinSnapshotUrl = "/checkin/old_checkin.jpg"
        };

        var recentSession = new ExamSession
        {
            ExamId = recentExam.Id,
            UserId = student.Id,
            StartTime = recentExam.StartTime.AddMinutes(1),
            SubmitTime = recentExam.StartTime.AddMinutes(40),
            TotalScore = 9.0f,
            Status = "Submitted",
            CheckinSnapshotUrl = "/checkin/recent_checkin.jpg"
        };

        context.ExamSessions.AddRange(oldSession, recentSession);
        await context.SaveChangesAsync();

        context.CheatingLogs.AddRange(
            new CheatingLog
            {
                ExamSessionId = oldSession.Id,
                CheatingType = "TabSwitch",
                Severity = "Hard",
                EvidenceSource = "Screen",
                SnapshotUrl = "/violations/old_snap1.jpg",
                AudioUrl = "/audio/old_audio1.webm"
            },
            new CheatingLog
            {
                ExamSessionId = oldSession.Id,
                CheatingType = "MultipleFaces",
                Severity = "Soft",
                EvidenceSource = "Webcam",
                SnapshotUrl = "/violations/old_snap2.jpg",
                AudioUrl = null
            },
            new CheatingLog
            {
                ExamSessionId = recentSession.Id,
                CheatingType = "TabSwitch",
                Severity = "Hard",
                EvidenceSource = "Screen",
                SnapshotUrl = "/violations/recent_snap.jpg",
                AudioUrl = "/audio/recent_audio.webm"
            });

        await context.SaveChangesAsync();
        return (oldExam, recentExam, oldSession, recentSession);
    }

    [Fact]
    public async Task GetStorageSummary_CountsOnlyEndedExamsOlderThanThreshold()
    {
        await using var context = TestHelpers.CreateInMemoryContext(nameof(GetStorageSummary_CountsOnlyEndedExamsOlderThanThreshold));
        await SeedStorageTestDataAsync(context);

        var storage = new StubMediaStorageService { IsCloudEnabled = true };
        var controller = new AdminController(context, storage);
        TestHelpers.AttachUser(controller, userId: 99, role: "Admin");

        var result = await controller.GetStorageSummary(olderThanDays: 30);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(30, TestHelpers.GetProp<int>(ok.Value!, "olderThanDays"));
        Assert.Equal(1, TestHelpers.GetProp<int>(ok.Value!, "endedExamsCount"));
        Assert.Equal(1, TestHelpers.GetProp<int>(ok.Value!, "checkinSnapshotsCount"));
        Assert.Equal(2, TestHelpers.GetProp<int>(ok.Value!, "violationSnapshotsCount"));
        Assert.Equal(1, TestHelpers.GetProp<int>(ok.Value!, "violationAudioCount"));
        Assert.Equal(4, TestHelpers.GetProp<int>(ok.Value!, "totalMediaFiles"));
        Assert.True(TestHelpers.GetProp<bool>(ok.Value!, "cloudStorageEnabled"));
    }

    [Fact]
    public async Task CleanupMedia_DeletesOldMediaAndClearsUrls_WhilePreservingScoresAndCheatingLogs()
    {
        await using var context = TestHelpers.CreateInMemoryContext(nameof(CleanupMedia_DeletesOldMediaAndClearsUrls_WhilePreservingScoresAndCheatingLogs));
        var (_, _, oldSession, recentSession) = await SeedStorageTestDataAsync(context);

        var storage = new StubMediaStorageService();
        var controller = new AdminController(context, storage);
        TestHelpers.AttachUser(controller, userId: 99, role: "Admin");

        var result = await controller.CleanupMedia(
            new AdminController.CleanupMediaDto { OlderThanDays = 30 },
            CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(4, TestHelpers.GetProp<int>(ok.Value!, "deletedFilesCount"));
        Assert.Equal(1, TestHelpers.GetProp<int>(ok.Value!, "clearedSessionsCount"));
        Assert.Equal(2, TestHelpers.GetProp<int>(ok.Value!, "clearedLogsCount"));
        Assert.False(string.IsNullOrWhiteSpace(TestHelpers.GetProp<string>(ok.Value!, "message")));

        Assert.Equal(4, storage.DeletedUrls.Count);
        Assert.Contains("/checkin/old_checkin.jpg", storage.DeletedUrls);
        Assert.Contains("/violations/old_snap1.jpg", storage.DeletedUrls);
        Assert.Contains("/audio/old_audio1.webm", storage.DeletedUrls);
        Assert.Contains("/violations/old_snap2.jpg", storage.DeletedUrls);

        // Old session score & status preserved, URL cleared
        var dbOldSession = await context.ExamSessions.FindAsync(oldSession.Id);
        Assert.NotNull(dbOldSession);
        Assert.Equal(8.5f, dbOldSession!.TotalScore);
        Assert.Equal("Submitted", dbOldSession.Status);
        Assert.Null(dbOldSession.CheckinSnapshotUrl);

        // Old cheating log text records preserved, URLs cleared
        var oldLogs = context.CheatingLogs.Where(l => l.ExamSessionId == oldSession.Id).ToList();
        Assert.Equal(2, oldLogs.Count);
        Assert.Contains(oldLogs, l => l.CheatingType == "TabSwitch" && l.Severity == "Hard");
        Assert.Contains(oldLogs, l => l.CheatingType == "MultipleFaces" && l.Severity == "Soft");
        Assert.All(oldLogs, l =>
        {
            Assert.Null(l.SnapshotUrl);
            Assert.Null(l.AudioUrl);
        });

        // Recent session & logs remain untouched
        var dbRecentSession = await context.ExamSessions.FindAsync(recentSession.Id);
        Assert.NotNull(dbRecentSession);
        Assert.Equal("/checkin/recent_checkin.jpg", dbRecentSession!.CheckinSnapshotUrl);

        var recentLogs = context.CheatingLogs.Where(l => l.ExamSessionId == recentSession.Id).ToList();
        Assert.Single(recentLogs);
        Assert.Equal("/violations/recent_snap.jpg", recentLogs[0].SnapshotUrl);
        Assert.Equal("/audio/recent_audio.webm", recentLogs[0].AudioUrl);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    [InlineData(3651)]
    public async Task CleanupMedia_InvalidOlderThanDays_ReturnsBadRequest(int olderThanDays)
    {
        await using var context = TestHelpers.CreateInMemoryContext($"{nameof(CleanupMedia_InvalidOlderThanDays_ReturnsBadRequest)}_{olderThanDays}");
        var controller = new AdminController(context, new StubMediaStorageService());
        TestHelpers.AttachUser(controller, userId: 99, role: "Admin");

        var result = await controller.CleanupMedia(
            new AdminController.CleanupMediaDto { OlderThanDays = olderThanDays },
            CancellationToken.None);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task MediaStorageService_DeleteByUrlAsync_DeletesLocalFileUnderWwwroot()
    {
        var tempRoot = Path.Combine(Path.GetTempPath(), $"proctoring-test-{Guid.NewGuid():N}");
        var wwwroot = Path.Combine(tempRoot, "wwwroot");
        var violationsDir = Path.Combine(wwwroot, "violations");
        Directory.CreateDirectory(violationsDir);

        var filePath = Path.Combine(violationsDir, "evidence.jpg");
        await File.WriteAllBytesAsync(filePath, new byte[] { 1, 2, 3 });

        var outsideFile = Path.Combine(tempRoot, "secret.txt");
        await File.WriteAllTextAsync(outsideFile, "keep");

        try
        {
            var config = new ConfigurationBuilder().AddInMemoryCollection().Build();
            var env = new TestWebHostEnvironment(tempRoot);
            var service = new MediaStorageService(config, env, NullLogger<MediaStorageService>.Instance);

            Assert.False(service.IsCloudEnabled);
            Assert.True(await service.DeleteByUrlAsync("/violations/evidence.jpg"));
            Assert.False(File.Exists(filePath));
            Assert.False(await service.DeleteByUrlAsync("/violations/evidence.jpg"));
            Assert.False(await service.DeleteByUrlAsync("/../secret.txt"));
            Assert.True(File.Exists(outsideFile));
        }
        finally
        {
            if (Directory.Exists(tempRoot))
                Directory.Delete(tempRoot, recursive: true);
        }
    }

    private sealed class TestWebHostEnvironment : IWebHostEnvironment
    {
        public TestWebHostEnvironment(string contentRootPath)
        {
            ContentRootPath = contentRootPath;
            WebRootPath = Path.Combine(contentRootPath, "wwwroot");
            ContentRootFileProvider = new NullFileProvider();
            WebRootFileProvider = new NullFileProvider();
        }

        public string ApplicationName { get; set; } = "ProctoringApp.API";
        public IFileProvider WebRootFileProvider { get; set; }
        public string WebRootPath { get; set; }
        public string EnvironmentName { get; set; } = "Development";
        public string ContentRootPath { get; set; }
        public IFileProvider ContentRootFileProvider { get; set; }
    }
}
