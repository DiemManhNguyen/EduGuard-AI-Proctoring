using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ProctoringApp.API.Data;
using ProctoringApp.API.DTOs.Auth;
using ProctoringApp.API.Models;

namespace ProctoringApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _env;

        public AuthController(ApplicationDbContext context, IConfiguration configuration, IWebHostEnvironment env)
        {
            _context = context;
            _configuration = configuration;
            _env = env;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            if (await _context.Users.AnyAsync(u => u.Username == dto.Username))
                return BadRequest("Tài khoản đã tồn tại.");

            var user = new User
            {
                Username = dto.Username,
                FullName = dto.FullName,
                Role = dto.Role,
                // Băm mật khẩu bằng BCrypt
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password)
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Đăng ký thành công" });
        }

                [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var username = dto.Username?.Trim();
            var password = dto.Password?.Trim();
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
            
            if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
                return Unauthorized("Sai tài khoản hoặc mật khẩu.");

            if (!user.IsActive)
                return Unauthorized("Tài khoản đã bị khóa.");

            var token = GenerateJwtToken(user);
            return Ok(new { Token = token, FullName = user.FullName, Role = user.Role, AvatarUrl = user.AvatarUrl });
        }

        
        [HttpGet("profile")]
        [Microsoft.AspNetCore.Authorization.Authorize]
        public async Task<IActionResult> GetProfile()
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out int userId)) return Unauthorized();

            var user = await _context.Users.FindAsync(userId);
            if (user == null) return NotFound();

            return Ok(new {
                Username = user.Username,
                FullName = user.FullName,
                Role = user.Role,
                AvatarUrl = user.AvatarUrl
            });
        }

        public class UpdateProfileDto
        {
            public string FullName { get; set; } = string.Empty;
            public string CurrentPassword { get; set; } = string.Empty;
            public string NewPassword { get; set; } = string.Empty;
        }

        public class UploadAvatarDto
        {
            public string Base64Image { get; set; } = string.Empty;
            public int? TargetUserId { get; set; }
        }

        [HttpPost("upload-avatar")]
        [Microsoft.AspNetCore.Authorization.Authorize]
        public async Task<IActionResult> UploadAvatar([FromBody] UploadAvatarDto dto)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out int userId)) return Unauthorized();

            var callerRole = User.FindFirstValue(ClaimTypes.Role);
            var targetUserId = userId;

            if (dto.TargetUserId.HasValue && (callerRole == "Teacher" || callerRole == "Admin"))
            {
                targetUserId = dto.TargetUserId.Value;
            }

            var user = await _context.Users.FindAsync(targetUserId);
            if (user == null) return NotFound("Không tìm thấy thông tin người dùng.");

            if (string.IsNullOrWhiteSpace(dto.Base64Image))
                return BadRequest("Vui lòng cung cấp dữ liệu ảnh chân dung hợp lệ.");

            try
            {
                var base64Data = dto.Base64Image.Split(',').Last();
                var bytes = Convert.FromBase64String(base64Data);
                var folderPath = Path.Combine(_env.ContentRootPath, "wwwroot", "avatars");
                if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);

                var fileName = $"avatar_{targetUserId}_{DateTime.UtcNow.Ticks}.jpg";
                var fullPath = Path.Combine(folderPath, fileName);
                await System.IO.File.WriteAllBytesAsync(fullPath, bytes);

                user.AvatarUrl = $"/avatars/{fileName}";
                await _context.SaveChangesAsync();

                return Ok(new { Message = "Cập nhật ảnh hồ sơ sinh viên thành công!", AvatarUrl = user.AvatarUrl, UserId = user.Id });
            }
            catch (Exception ex)
            {
                return BadRequest("Không thể lưu ảnh hồ sơ: " + ex.Message);
            }
        }

        [HttpPut("profile")]
        [Microsoft.AspNetCore.Authorization.Authorize]
        public async Task<IActionResult> UpdateProfile(UpdateProfileDto dto)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out int userId)) return Unauthorized();

            var user = await _context.Users.FindAsync(userId);
            if (user == null) return NotFound();

            if (!string.IsNullOrWhiteSpace(dto.FullName))
            {
                user.FullName = dto.FullName;
            }

            // Nếu người dùng muốn đổi mật khẩu
            if (!string.IsNullOrWhiteSpace(dto.NewPassword))
            {
                var currentPw = dto.CurrentPassword?.Trim();
                var newPw = dto.NewPassword?.Trim();
                
                if (string.IsNullOrWhiteSpace(currentPw) || !BCrypt.Net.BCrypt.Verify(currentPw, user.PasswordHash))
                {
                    return BadRequest(new { Message = "Mật khẩu hiện tại không đúng." });
                }
                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPw);
            }

            await _context.SaveChangesAsync();

            return Ok(new { Message = "Cập nhật thông tin thành công!", FullName = user.FullName });
        }

        private string GenerateJwtToken(User user)
        {
            var jwtKey = _configuration["Jwt:Key"] ?? "EduGuard_Super_Secret_Jwt_Security_Key_2027_DATN_Default!";
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddDays(1), // Token sống 1 ngày
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
