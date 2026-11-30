using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProctoringApp.API.Data;
using ProctoringApp.API.Services;

namespace ProctoringApp.Tests;

internal static class TestHelpers
{
    public static ApplicationDbContext CreateInMemoryContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        return new ApplicationDbContext(options);
    }

    public static void AttachUser(ControllerBase controller, int userId, string role)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
            new Claim(ClaimTypes.Role, role)
        };

        var identity = new ClaimsIdentity(claims, "TestAuth");
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(identity)
            }
        };
    }

    public static T GetProp<T>(object target, string propertyName)
    {
        var prop = target.GetType().GetProperty(propertyName);
        if (prop == null)
            throw new InvalidOperationException($"Property '{propertyName}' was not found on type '{target.GetType().Name}'.");

        var value = prop.GetValue(target);
        return (T)value!;
    }
}

internal sealed class StubMediaStorageService : IMediaStorageService
{
    public bool IsCloudEnabled { get; set; }
    public List<string> DeletedUrls { get; } = new();

    public Task<string> SaveBytesAsync(string folder, string fileName, byte[] bytes, string contentType, CancellationToken ct = default)
        => Task.FromResult($"/uploads/{folder}/{fileName}");

    public Task<bool> DeleteByUrlAsync(string? mediaUrl, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(mediaUrl))
            return Task.FromResult(false);

        DeletedUrls.Add(mediaUrl);
        return Task.FromResult(true);
    }
}
