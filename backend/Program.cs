using System.Data;
using System.Text;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using ProctoringApp.API.Data;
using ProctoringApp.API.Models;
using ProctoringApp.API.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IMediaStorageService, MediaStorageService>();
builder.Services.AddHostedService<MediaRetentionBackgroundService>();

// DB Context
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(
        connectionString,
        new MySqlServerVersion(new Version(8, 0, 2)),
        mySqlOptions => mySqlOptions.EnableRetryOnFailure(
            maxRetryCount: 3,
            maxRetryDelay: TimeSpan.FromSeconds(5),
            errorNumbersToAdd: null)));

// JWT Configuration
var jwtKey = builder.Configuration["Jwt:Key"];
if (string.IsNullOrEmpty(jwtKey)) throw new ArgumentNullException("Jwt:Key is missing");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors(policy => policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());

var wwwrootPath = Path.Combine(app.Environment.ContentRootPath, "wwwroot");
Directory.CreateDirectory(wwwrootPath);

var contentTypeProvider = new FileExtensionContentTypeProvider();
contentTypeProvider.Mappings[".wav"] = "audio/wav";
contentTypeProvider.Mappings[".webm"] = "audio/webm";

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(wwwrootPath),
    ContentTypeProvider = contentTypeProvider
}); // Bật tính năng cho phép đọc ảnh & âm thanh từ thư mục wwwroot (có CORS header)

if (app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

// Authentication phải đứng trước Authorization
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapGet("/health", () => Results.Ok(new { status = "ok", utc = DateTime.UtcNow }));

// Tự động chạy migration (nếu bật) và đảm bảo luôn có ít nhất 1 tài khoản Quản trị viên mặc định
using (var scope = app.Services.CreateScope())
{
    try
    {
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var autoMigrate = !string.Equals(
            builder.Configuration["Database:AutoMigrate"],
            "false",
            StringComparison.OrdinalIgnoreCase);
        if (autoMigrate)
        {
            await db.Database.MigrateAsync();
            await EnsureLegacySchemaColumnsAsync(db);
        }

        if (!await db.Users.AnyAsync(u => u.Role == "Admin"))
        {
            var adminUsername = builder.Configuration["DefaultAdmin:Username"]?.Trim();
            if (string.IsNullOrEmpty(adminUsername)) adminUsername = "admin";
            var adminPassword = builder.Configuration["DefaultAdmin:Password"]?.Trim();
            if (string.IsNullOrEmpty(adminPassword)) adminPassword = "Admin@123";

            if (!await db.Users.AnyAsync(u => u.Username == adminUsername))
            {
                db.Users.Add(new User
                {
                    Username = adminUsername,
                    FullName = "Quản trị viên Hệ thống",
                    Role = "Admin",
                    IsActive = true,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(adminPassword)
                });
                await db.SaveChangesAsync();
            }
        }
    }
    catch (Exception ex)
    {
        app.Logger.LogWarning(ex, "Không thể chạy migration hoặc khởi tạo tài khoản Admin mặc định.");
    }
}

app.Run();

static async Task EnsureLegacySchemaColumnsAsync(ApplicationDbContext db)
{
    var conn = db.Database.GetDbConnection();
    var shouldClose = conn.State != ConnectionState.Open;
    if (shouldClose)
    {
        await conn.OpenAsync();
    }

    try
    {
        var columnPatches = new (string Table, string Column, string AlterSql)[]
        {
            ("Users", "AvatarUrl", "ALTER TABLE `Users` ADD COLUMN `AvatarUrl` varchar(255) CHARACTER SET utf8mb4 NULL;"),
            ("Exams", "ShuffleQuestions", "ALTER TABLE `Exams` ADD COLUMN `ShuffleQuestions` tinyint(1) NOT NULL DEFAULT 1;"),
            ("Exams", "ShuffleOptions", "ALTER TABLE `Exams` ADD COLUMN `ShuffleOptions` tinyint(1) NOT NULL DEFAULT 1;"),
            ("Exams", "LateToleranceMinutes", "ALTER TABLE `Exams` ADD COLUMN `LateToleranceMinutes` int NOT NULL DEFAULT 15;"),
            ("Exams", "RequireWhitelist", "ALTER TABLE `Exams` ADD COLUMN `RequireWhitelist` tinyint(1) NOT NULL DEFAULT 0;"),
            ("ExamSessions", "CheckinSnapshotUrl", "ALTER TABLE `ExamSessions` ADD COLUMN `CheckinSnapshotUrl` varchar(255) CHARACTER SET utf8mb4 NULL;"),
            ("ExamSessions", "IsReviewed", "ALTER TABLE `ExamSessions` ADD COLUMN `IsReviewed` tinyint(1) NOT NULL DEFAULT 0;"),
            ("ExamSessions", "PenaltyPercent", "ALTER TABLE `ExamSessions` ADD COLUMN `PenaltyPercent` int NOT NULL DEFAULT 0;"),
            ("ExamSessions", "ExtraMinutes", "ALTER TABLE `ExamSessions` ADD COLUMN `ExtraMinutes` int NOT NULL DEFAULT 0;"),
            ("ExamSessions", "PrivacyConsentAtUtc", "ALTER TABLE `ExamSessions` ADD COLUMN `PrivacyConsentAtUtc` datetime(6) NULL;"),
            ("CheatingLogs", "Severity", "ALTER TABLE `CheatingLogs` ADD COLUMN `Severity` varchar(10) CHARACTER SET utf8mb4 NOT NULL DEFAULT 'Hard';")
        };

        foreach (var (table, column, alterSql) in columnPatches)
        {
            await using var checkCmd = conn.CreateCommand();
            checkCmd.CommandText = @"
                SELECT COUNT(*)
                FROM INFORMATION_SCHEMA.COLUMNS
                WHERE TABLE_SCHEMA = DATABASE()
                  AND LOWER(TABLE_NAME) = LOWER(@tableName)
                  AND LOWER(COLUMN_NAME) = LOWER(@columnName);";

            var pTable = checkCmd.CreateParameter();
            pTable.ParameterName = "@tableName";
            pTable.Value = table;
            checkCmd.Parameters.Add(pTable);

            var pCol = checkCmd.CreateParameter();
            pCol.ParameterName = "@columnName";
            pCol.Value = column;
            checkCmd.Parameters.Add(pCol);

            var exists = Convert.ToInt64(await checkCmd.ExecuteScalarAsync()) > 0;
            if (!exists)
            {
                await using var alterCmd = conn.CreateCommand();
                alterCmd.CommandText = alterSql;
                await alterCmd.ExecuteNonQueryAsync();
            }
        }

        await using var createWhitelistCmd = conn.CreateCommand();
        createWhitelistCmd.CommandText = @"
            CREATE TABLE IF NOT EXISTS `ExamWhitelists` (
                `Id` int NOT NULL AUTO_INCREMENT,
                `ExamId` int NOT NULL,
                `StudentCode` varchar(50) CHARACTER SET utf8mb4 NOT NULL,
                `FullName` varchar(100) CHARACTER SET utf8mb4 NOT NULL,
                `ClassRoom` varchar(50) CHARACTER SET utf8mb4 NULL,
                `Notes` varchar(255) CHARACTER SET utf8mb4 NULL,
                `CreatedAt` datetime(6) NOT NULL,
                CONSTRAINT `PK_ExamWhitelists` PRIMARY KEY (`Id`),
                KEY `IX_ExamWhitelists_ExamId` (`ExamId`),
                CONSTRAINT `FK_ExamWhitelists_Exams_ExamId` FOREIGN KEY (`ExamId`) REFERENCES `Exams` (`Id`) ON DELETE CASCADE
            ) CHARACTER SET=utf8mb4;";
        await createWhitelistCmd.ExecuteNonQueryAsync();

        await using var createQuestionBankCmd = conn.CreateCommand();
        createQuestionBankCmd.CommandText = @"
            CREATE TABLE IF NOT EXISTS `QuestionBankItems` (
                `Id` int NOT NULL AUTO_INCREMENT,
                `CreatedById` int NOT NULL,
                `Subject` varchar(120) CHARACTER SET utf8mb4 NOT NULL,
                `Topic` varchar(150) CHARACTER SET utf8mb4 NULL,
                `Difficulty` varchar(20) CHARACTER SET utf8mb4 NOT NULL DEFAULT 'Medium',
                `Content` longtext CHARACTER SET utf8mb4 NOT NULL,
                `OptionsJSON` longtext CHARACTER SET utf8mb4 NOT NULL,
                `CorrectAnswer` varchar(10) CHARACTER SET utf8mb4 NOT NULL,
                `Points` int NOT NULL DEFAULT 1,
                `ImageUrl` varchar(500) CHARACTER SET utf8mb4 NULL,
                `CreatedAt` datetime(6) NOT NULL,
                CONSTRAINT `PK_QuestionBankItems` PRIMARY KEY (`Id`),
                KEY `IX_QuestionBankItems_CreatedById` (`CreatedById`),
                KEY `IX_QuestionBankItems_Subject_Difficulty` (`Subject`, `Difficulty`),
                CONSTRAINT `FK_QuestionBankItems_Users_CreatedById` FOREIGN KEY (`CreatedById`) REFERENCES `Users` (`Id`) ON DELETE RESTRICT
            ) CHARACTER SET=utf8mb4;";
        await createQuestionBankCmd.ExecuteNonQueryAsync();
    }
    finally
    {
        if (shouldClose)
        {
            await conn.CloseAsync();
        }
    }
}
