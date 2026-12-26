using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProctoringApp.API.Data;
using ProctoringApp.API.Models;
using ProctoringApp.API.Services;

namespace ProctoringApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IMediaStorageService _storage;

        public AdminController(ApplicationDbContext context, IMediaStorageService storage)
        {
            _context = context;
            _storage = storage;
        }

        public class CleanupMediaDto
        {
            public int OlderThanDays { get; set; } = 90;
        }

        public class CreateUserByAdminDto
        {
            public string Username { get; set; } = string.Empty;
            public string FullName { get; set; } = string.Empty;
            public string Password { get; set; } = string.Empty;
            public string Role { get; set; } = "Student";
        }

        public class UpdateUserRoleDto
        {
            public string Role { get; set; } = string.Empty;
        }

        public class ResetPasswordByAdminDto
        {
            public string NewPassword { get; set; } = string.Empty;
        }

        private static string? NormalizeRole(string? role)
        {
            var clean = (role ?? string.Empty).Trim().ToLowerInvariant();
            return clean switch
            {
                "admin" => "Admin",
                "teacher" => "Teacher",
                "student" => "Student",
                _ => null
            };
        }

        [HttpGet("users")]
        public async Task<IActionResult> GetUsers(
            [FromQuery] string? search = null,
            [FromQuery] string? role = null,
            [FromQuery] string? status = null)
        {
            var allUsers = await _context.Users
                .AsNoTracking()
                .ToListAsync();

            var summary = new
            {
                TotalUsers = allUsers.Count,
                AdminCount = allUsers.Count(u => string.Equals(u.Role, "Admin", StringComparison.OrdinalIgnoreCase)),
                TeacherCount = allUsers.Count(u => string.Equals(u.Role, "Teacher", StringComparison.OrdinalIgnoreCase)),
                StudentCount = allUsers.Count(u => string.Equals(u.Role, "Student", StringComparison.OrdinalIgnoreCase)),
                ActiveCount = allUsers.Count(u => u.IsActive),
                LockedCount = allUsers.Count(u => !u.IsActive)
            };

            var examCounts = await _context.Exams
                .AsNoTracking()
                .GroupBy(e => e.CreatedById)
                .Select(g => new { g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Key, x => x.Count);

            var sessionCounts = await _context.ExamSessions
                .AsNoTracking()
                .GroupBy(s => s.UserId)
                .Select(g => new { g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Key, x => x.Count);

            IEnumerable<User> filtered = allUsers;

            if (!string.IsNullOrWhiteSpace(role) && !string.Equals(role.Trim(), "all", StringComparison.OrdinalIgnoreCase))
            {
                var targetRole = NormalizeRole(role) ?? role.Trim();
                filtered = filtered.Where(u => string.Equals(u.Role, targetRole, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(status) && !string.Equals(status.Trim(), "all", StringComparison.OrdinalIgnoreCase))
            {
                var cleanStatus = status.Trim().ToLowerInvariant();
                if (cleanStatus == "active")
                    filtered = filtered.Where(u => u.IsActive);
                else if (cleanStatus == "locked")
                    filtered = filtered.Where(u => !u.IsActive);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var keyword = search.Trim();
                filtered = filtered.Where(u =>
                    u.Username.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                    u.FullName.Contains(keyword, StringComparison.OrdinalIgnoreCase));
            }

            var users = filtered
                .OrderBy(u => string.Equals(u.Role, "Admin", StringComparison.OrdinalIgnoreCase) ? 0 :
                              string.Equals(u.Role, "Teacher", StringComparison.OrdinalIgnoreCase) ? 1 : 2)
                .ThenByDescending(u => u.Id)
                .Select(u => new
                {
                    u.Id,
                    u.Username,
                    u.FullName,
                    Role = NormalizeRole(u.Role) ?? u.Role,
                    u.IsActive,
                    u.AvatarUrl,
                    ExamsCreatedCount = examCounts.TryGetValue(u.Id, out var ec) ? ec : 0,
                    SessionsCount = sessionCounts.TryGetValue(u.Id, out var sc) ? sc : 0
                })
                .ToList();

            return Ok(new { Summary = summary, Users = users });
        }

        [HttpPost("users")]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserByAdminDto dto)
        {
            var username = (dto.Username ?? string.Empty).Trim();
            var fullName = (dto.FullName ?? string.Empty).Trim();
            var password = dto.Password ?? string.Empty;
            var normalizedRole = NormalizeRole(dto.Role);

            if (string.IsNullOrWhiteSpace(username) || username.Length > 50 ||
                string.IsNullOrWhiteSpace(fullName) || fullName.Length > 100)
            {
                return BadRequest(new { Message = "Tên đăng nhập (tối đa 50 ký tự) và họ tên (tối đa 100 ký tự) không được để trống." });
            }

            var (isStrongPassword, passwordError) = PasswordPolicy.Validate(password);
            if (!isStrongPassword)
            {
                return BadRequest(new { Message = passwordError });
            }

            if (normalizedRole == null)
            {
                return BadRequest(new { Message = "Vai trò không hợp lệ (chỉ chấp nhận Admin, Teacher, Student)." });
            }

            if (await _context.Users.AnyAsync(u => u.Username == username))
            {
                return BadRequest(new { Message = "Tên đăng nhập đã tồn tại trong hệ thống." });
            }

            var user = new User
            {
                Username = username,
                FullName = fullName,
                Role = normalizedRole,
                IsActive = true,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(password)
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                Message = $"Đã tạo tài khoản {user.Username} thành công.",
                User = new
                {
                    user.Id,
                    user.Username,
                    user.FullName,
                    user.Role,
                    user.IsActive,
                    user.AvatarUrl
                }
            });
        }

        [HttpPut("users/{id}/toggle-active")]
        public async Task<IActionResult> ToggleUserActive(int id)
        {
            var callerIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(callerIdStr, out int callerId)) return Unauthorized();

            if (id == callerId)
            {
                return BadRequest(new { Message = "Không thể tự khóa tài khoản quản trị đang đăng nhập." });
            }

            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound(new { Message = "Không tìm thấy tài khoản." });

            if (string.Equals(user.Role, "Admin", StringComparison.OrdinalIgnoreCase) && user.IsActive)
            {
                var activeAdminsCount = await _context.Users.CountAsync(u => u.Role == "Admin" && u.IsActive);
                if (activeAdminsCount <= 1)
                {
                    return BadRequest(new { Message = "Hệ thống phải giữ tối thiểu 1 tài khoản Quản trị viên đang hoạt động." });
                }
            }

            user.IsActive = !user.IsActive;
            await _context.SaveChangesAsync();

            return Ok(new
            {
                Message = user.IsActive ? $"Đã mở khóa tài khoản {user.Username}." : $"Đã khóa tài khoản {user.Username}.",
                Id = user.Id,
                IsActive = user.IsActive
            });
        }

        [HttpPut("users/{id}/role")]
        public async Task<IActionResult> UpdateUserRole(int id, [FromBody] UpdateUserRoleDto dto)
        {
            var callerIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(callerIdStr, out int callerId)) return Unauthorized();

            var normalizedRole = NormalizeRole(dto.Role);
            if (normalizedRole == null)
            {
                return BadRequest(new { Message = "Vai trò không hợp lệ (chỉ chấp nhận Admin, Teacher, Student)." });
            }

            if (id == callerId && normalizedRole != "Admin")
            {
                return BadRequest(new { Message = "Không thể tự hạ quyền tài khoản quản trị đang đăng nhập." });
            }

            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound(new { Message = "Không tìm thấy tài khoản." });

            if (string.Equals(user.Role, "Admin", StringComparison.OrdinalIgnoreCase) && user.IsActive && normalizedRole != "Admin")
            {
                var activeAdminsCount = await _context.Users.CountAsync(u => u.Role == "Admin" && u.IsActive);
                if (activeAdminsCount <= 1)
                {
                    return BadRequest(new { Message = "Hệ thống phải giữ tối thiểu 1 tài khoản Quản trị viên đang hoạt động." });
                }
            }

            user.Role = normalizedRole;
            await _context.SaveChangesAsync();

            return Ok(new
            {
                Message = $"Đã cập nhật vai trò tài khoản {user.Username} thành {normalizedRole}.",
                Id = user.Id,
                Role = user.Role
            });
        }

        [HttpPut("users/{id}/reset-password")]
        public async Task<IActionResult> ResetPassword(int id, [FromBody] ResetPasswordByAdminDto dto)
        {
            var newPassword = dto.NewPassword ?? string.Empty;
            var (isStrongPassword, passwordError) = PasswordPolicy.Validate(newPassword);
            if (!isStrongPassword)
            {
                return BadRequest(new { Message = passwordError });
            }

            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound(new { Message = "Không tìm thấy tài khoản." });

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
            await _context.SaveChangesAsync();

            return Ok(new { Message = $"Đã đặt lại mật khẩu cho tài khoản {user.Username}." });
        }

        [HttpGet("storage-summary")]
        public async Task<IActionResult> GetStorageSummary([FromQuery] int olderThanDays = 30)
        {
            if (olderThanDays < 1 || olderThanDays > 3650)
            {
                return BadRequest(new { Message = "Số ngày lưu trữ phải nằm trong khoảng 1 đến 3650 ngày." });
            }

            var cutoff = DateTime.UtcNow.AddDays(-olderThanDays);

            var oldExamIds = await _context.Exams
                .AsNoTracking()
                .Where(e => e.EndTime < cutoff)
                .Select(e => e.Id)
                .ToListAsync();

            int checkinSnapshotsCount = 0;
            int violationSnapshotsCount = 0;
            int violationAudioCount = 0;

            if (oldExamIds.Count > 0)
            {
                var oldSessionIds = await _context.ExamSessions
                    .AsNoTracking()
                    .Where(s => oldExamIds.Contains(s.ExamId))
                    .Select(s => s.Id)
                    .ToListAsync();

                checkinSnapshotsCount = await _context.ExamSessions
                    .AsNoTracking()
                    .CountAsync(s => oldExamIds.Contains(s.ExamId) &&
                                     s.CheckinSnapshotUrl != null &&
                                     s.CheckinSnapshotUrl != "");

                if (oldSessionIds.Count > 0)
                {
                    violationSnapshotsCount = await _context.CheatingLogs
                        .AsNoTracking()
                        .CountAsync(l => oldSessionIds.Contains(l.ExamSessionId) &&
                                         l.SnapshotUrl != null &&
                                         l.SnapshotUrl != "");

                    violationAudioCount = await _context.CheatingLogs
                        .AsNoTracking()
                        .CountAsync(l => oldSessionIds.Contains(l.ExamSessionId) &&
                                         l.AudioUrl != null &&
                                         l.AudioUrl != "");
                }
            }

            var totalMediaFiles = checkinSnapshotsCount + violationSnapshotsCount + violationAudioCount;

            return Ok(new
            {
                olderThanDays,
                endedExamsCount = oldExamIds.Count,
                checkinSnapshotsCount,
                violationSnapshotsCount,
                violationAudioCount,
                totalMediaFiles,
                cloudStorageEnabled = _storage.IsCloudEnabled
            });
        }

        [HttpPost("cleanup-media")]
        public async Task<IActionResult> CleanupMedia([FromBody] CleanupMediaDto? dto, CancellationToken ct)
        {
            if (dto == null || dto.OlderThanDays < 1 || dto.OlderThanDays > 3650)
            {
                return BadRequest(new { Message = "Số ngày lưu trữ phải nằm trong khoảng 1 đến 3650 ngày." });
            }

            var result = await MediaRetentionBackgroundService.CleanupExpiredMediaAsync(
                _context,
                _storage,
                dto.OlderThanDays,
                ct);

            var message = result.ClearedSessionsCount == 0 && result.ClearedLogsCount == 0
                ? $"Không có tệp media cũ nào cần dọn dẹp (quá {dto.OlderThanDays} ngày)."
                : $"Đã dọn {result.DeletedFilesCount} tệp media cũ (quá {dto.OlderThanDays} ngày), làm sạch {result.ClearedSessionsCount} phiên thi và {result.ClearedLogsCount} nhật ký vi phạm.";

            return Ok(new
            {
                message,
                deletedFilesCount = result.DeletedFilesCount,
                clearedSessionsCount = result.ClearedSessionsCount,
                clearedLogsCount = result.ClearedLogsCount
            });
        }
    }
}
