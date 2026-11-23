using System.Text;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using ProctoringApp.API.Data;
using ProctoringApp.API.Models;

var builder = WebApplication.CreateBuilder(args);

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
