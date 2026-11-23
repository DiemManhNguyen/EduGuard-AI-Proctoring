using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProctoringApp.API.Data;
using ProctoringApp.API.Models;

namespace ProctoringApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CourseClassController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CourseClassController(ApplicationDbContext context)
        {
            _context = context;
        }

        public class CreateCourseClassDto
        {
            public string Code { get; set; } = string.Empty;
            public string Name { get; set; } = string.Empty;
            public string? Semester { get; set; }
            public string? Description { get; set; }
            public int? TeacherId { get; set; }
        }

        public class UpdateCourseClassDto
        {
            public string Code { get; set; } = string.Empty;
            public string Name { get; set; } = string.Empty;
            public string? Semester { get; set; }
            public string? Description { get; set; }
            public bool IsArchived { get; set; } = false;
            public int? TeacherId { get; set; }
        }

        public class ClassMemberInputDto
        {
            public string StudentCode { get; set; } = string.Empty;
            public string FullName { get; set; } = string.Empty;
        }

        public class ImportClassMembersDto
        {
            public List<ClassMemberInputDto> Students { get; set; } = new();
        }

        public class JoinClassDto
        {
            public string JoinCode { get; set; } = string.Empty;
        }

        private async Task<string> GenerateUniqueJoinCodeAsync()
        {
            const string alphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
            for (int attempt = 0; attempt < 20; attempt++)
            {
                var chars = new char[6];
                for (int i = 0; i < chars.Length; i++)
                {
                    chars[i] = alphabet[RandomNumberGenerator.GetInt32(alphabet.Length)];
                }
                var code = new string(chars);
                if (!await _context.CourseClasses.AnyAsync(c => c.JoinCode == code))
                {
                    return code;
                }
            }
            return Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();
        }

        [HttpGet]
        public async Task<IActionResult> GetClasses()
        {
            var callerIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
            if (!int.TryParse(callerIdStr, out int callerId)) return Unauthorized();

            if (role == "Admin")
            {
                var classes = await _context.CourseClasses
                    .AsNoTracking()
                    .Include(c => c.Teacher)
                    .OrderBy(c => c.IsArchived)
                    .ThenByDescending(c => c.Id)
                    .Select(c => new
                    {
                        c.Id,
                        c.Code,
                        c.Name,
                        c.Semester,
                        c.Description,
                        c.JoinCode,
                        c.TeacherId,
                        TeacherName = c.Teacher != null ? c.Teacher.FullName : "",
                        TeacherUsername = c.Teacher != null ? c.Teacher.Username : "",
                        c.IsArchived,
                        c.CreatedAt,
                        MembersCount = c.Members.Count,
                        ExamsCount = c.Exams.Count
                    })
                    .ToListAsync();
                return Ok(classes);
            }

            if (role == "Teacher")
            {
                var classes = await _context.CourseClasses
                    .AsNoTracking()
                    .Where(c => c.TeacherId == callerId)
                    .Include(c => c.Teacher)
                    .OrderBy(c => c.IsArchived)
                    .ThenByDescending(c => c.Id)
                    .Select(c => new
                    {
                        c.Id,
                        c.Code,
                        c.Name,
                        c.Semester,
                        c.Description,
                        c.JoinCode,
                        c.TeacherId,
                        TeacherName = c.Teacher != null ? c.Teacher.FullName : "",
                        TeacherUsername = c.Teacher != null ? c.Teacher.Username : "",
                        c.IsArchived,
                        c.CreatedAt,
                        MembersCount = c.Members.Count,
                        ExamsCount = c.Exams.Count
                    })
                    .ToListAsync();
                return Ok(classes);
            }

            // Student: chỉ thấy các lớp học phần đang mở mà mình là thành viên (qua UserId hoặc khớp MSSV/Username)
            var currentUser = await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == callerId);
            var studentUsernameLower = (currentUser?.Username ?? string.Empty).Trim().ToLower();

            var studentClasses = await _context.CourseClasses
                .AsNoTracking()
                .Where(c => !c.IsArchived && c.Members.Any(m =>
                    m.UserId == callerId ||
                    (studentUsernameLower != "" && m.StudentCode.ToLower() == studentUsernameLower)))
                .Include(c => c.Teacher)
                .OrderByDescending(c => c.Id)
                .Select(c => new
                {
                    c.Id,
                    c.Code,
                    c.Name,
                    c.Semester,
                    c.Description,
                    c.JoinCode,
                    c.TeacherId,
                    TeacherName = c.Teacher != null ? c.Teacher.FullName : "",
                    TeacherUsername = c.Teacher != null ? c.Teacher.Username : "",
                    c.IsArchived,
                    c.CreatedAt,
                    MembersCount = c.Members.Count,
                    ExamsCount = c.Exams.Count(e => !e.IsArchived)
                })
                .ToListAsync();

            return Ok(studentClasses);
        }

        [HttpGet("teachers")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAssignableTeachers()
        {
            var teachers = await _context.Users
                .AsNoTracking()
                .Where(u => u.IsActive && (u.Role == "Teacher" || u.Role == "Admin"))
                .OrderBy(u => u.Role == "Teacher" ? 0 : 1)
                .ThenBy(u => u.FullName)
                .Select(u => new
                {
                    u.Id,
                    u.Username,
                    u.FullName,
                    u.Role
                })
                .ToListAsync();

            return Ok(teachers);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Teacher,Admin")]
        public async Task<IActionResult> GetClassDetails(int id)
        {
            var callerIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
            if (!int.TryParse(callerIdStr, out int callerId)) return Unauthorized();

            var cls = await _context.CourseClasses
                .Include(c => c.Teacher)
                .Include(c => c.Members)
                    .ThenInclude(m => m.User)
                .Include(c => c.Exams)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (cls == null) return NotFound(new { Message = "Không tìm thấy lớp học phần." });
            if (role != "Admin" && cls.TeacherId != callerId) return Forbid();

            var memberCodesLower = cls.Members
                .Where(m => m.UserId == null && !string.IsNullOrWhiteSpace(m.StudentCode))
                .Select(m => m.StudentCode.Trim().ToLower())
                .Distinct()
                .ToList();

            Dictionary<string, User> usersByCode = new();
            if (memberCodesLower.Count > 0)
            {
                var matchedUsers = await _context.Users
                    .AsNoTracking()
                    .Where(u => memberCodesLower.Contains(u.Username.ToLower()))
                    .ToListAsync();
                usersByCode = matchedUsers.ToDictionary(u => u.Username.Trim().ToLower(), u => u);
            }

            return Ok(new
            {
                cls.Id,
                cls.Code,
                cls.Name,
                cls.Semester,
                cls.Description,
                cls.JoinCode,
                cls.TeacherId,
                TeacherName = cls.Teacher?.FullName ?? "",
                TeacherUsername = cls.Teacher?.Username ?? "",
                cls.IsArchived,
                cls.CreatedAt,
                Members = cls.Members
                    .OrderBy(m => m.StudentCode)
                    .Select(m =>
                    {
                        var linkedUser = m.User ?? (usersByCode.TryGetValue(m.StudentCode.Trim().ToLower(), out var u) ? u : null);
                        return new
                        {
                            m.Id,
                            m.StudentCode,
                            m.FullName,
                            UserId = m.UserId ?? linkedUser?.Id,
                            HasAccount = (m.UserId ?? linkedUser?.Id) != null,
                            AvatarUrl = linkedUser?.AvatarUrl,
                            m.AddedAt
                        };
                    })
                    .ToList(),
                Exams = cls.Exams
                    .OrderByDescending(e => e.Id)
                    .Select(e => new
                    {
                        e.Id,
                        e.Title,
                        e.AccessCode,
                        StartTime = DateTime.SpecifyKind(e.StartTime, DateTimeKind.Utc),
                        EndTime = DateTime.SpecifyKind(e.EndTime, DateTimeKind.Utc),
                        e.DurationMinutes,
                        e.IsArchived
                    })
                    .ToList()
            });
        }

        [HttpPost]
        [Authorize(Roles = "Teacher,Admin")]
        public async Task<IActionResult> CreateClass([FromBody] CreateCourseClassDto dto)
        {
            var callerIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
            if (!int.TryParse(callerIdStr, out int callerId)) return Unauthorized();

            var code = (dto.Code ?? string.Empty).Trim();
            var name = (dto.Name ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(code) || code.Length > 50 ||
                string.IsNullOrWhiteSpace(name) || name.Length > 150)
            {
                return BadRequest(new { Message = "Mã lớp (tối đa 50 ký tự) và tên lớp học phần (tối đa 150 ký tự) không được để trống." });
            }

            int assignedTeacherId = callerId;
            if (role == "Admin" && dto.TeacherId.HasValue && dto.TeacherId.Value > 0)
            {
                var targetTeacher = await _context.Users.AsNoTracking().FirstOrDefaultAsync(u =>
                    u.Id == dto.TeacherId.Value && (u.Role == "Teacher" || u.Role == "Admin"));
                if (targetTeacher == null)
                {
                    return BadRequest(new { Message = "Giảng viên được phân công không hợp lệ." });
                }
                assignedTeacherId = targetTeacher.Id;
            }

            var courseClass = new CourseClass
            {
                Code = code,
                Name = name,
                Semester = string.IsNullOrWhiteSpace(dto.Semester) ? null : dto.Semester.Trim(),
                Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim(),
                JoinCode = await GenerateUniqueJoinCodeAsync(),
                TeacherId = assignedTeacherId,
                IsArchived = false,
                CreatedAt = DateTime.UtcNow
            };

            _context.CourseClasses.Add(courseClass);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                Message = $"Đã tạo lớp học phần {courseClass.Code} thành công.",
                CourseClass = new
                {
                    courseClass.Id,
                    courseClass.Code,
                    courseClass.Name,
                    courseClass.Semester,
                    courseClass.Description,
                    courseClass.JoinCode,
                    courseClass.TeacherId,
                    courseClass.IsArchived,
                    courseClass.CreatedAt
                }
            });
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Teacher,Admin")]
        public async Task<IActionResult> UpdateClass(int id, [FromBody] UpdateCourseClassDto dto)
        {
            var callerIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
            if (!int.TryParse(callerIdStr, out int callerId)) return Unauthorized();

            var cls = await _context.CourseClasses.FirstOrDefaultAsync(c => c.Id == id);
            if (cls == null) return NotFound(new { Message = "Không tìm thấy lớp học phần." });
            if (role != "Admin" && cls.TeacherId != callerId) return Forbid();

            var code = (dto.Code ?? string.Empty).Trim();
            var name = (dto.Name ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(code) || code.Length > 50 ||
                string.IsNullOrWhiteSpace(name) || name.Length > 150)
            {
                return BadRequest(new { Message = "Mã lớp (tối đa 50 ký tự) và tên lớp học phần (tối đa 150 ký tự) không được để trống." });
            }

            if (role == "Admin" && dto.TeacherId.HasValue && dto.TeacherId.Value > 0 && dto.TeacherId.Value != cls.TeacherId)
            {
                var targetTeacher = await _context.Users.AsNoTracking().FirstOrDefaultAsync(u =>
                    u.Id == dto.TeacherId.Value && (u.Role == "Teacher" || u.Role == "Admin"));
                if (targetTeacher == null)
                {
                    return BadRequest(new { Message = "Giảng viên được phân công không hợp lệ." });
                }
                cls.TeacherId = targetTeacher.Id;
            }

            cls.Code = code;
            cls.Name = name;
            cls.Semester = string.IsNullOrWhiteSpace(dto.Semester) ? null : dto.Semester.Trim();
            cls.Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim();
            cls.IsArchived = dto.IsArchived;

            await _context.SaveChangesAsync();
            return Ok(new { Message = "Đã cập nhật lớp học phần thành công." });
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Teacher,Admin")]
        public async Task<IActionResult> DeleteClass(int id)
        {
            var callerIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
            if (!int.TryParse(callerIdStr, out int callerId)) return Unauthorized();

            var cls = await _context.CourseClasses
                .Include(c => c.Exams)
                .FirstOrDefaultAsync(c => c.Id == id);
            if (cls == null) return NotFound(new { Message = "Không tìm thấy lớp học phần." });
            if (role != "Admin" && cls.TeacherId != callerId) return Forbid();

            var examIds = cls.Exams.Select(e => e.Id).ToList();
            if (examIds.Count > 0)
            {
                var hasSessions = await _context.ExamSessions.AnyAsync(s => examIds.Contains(s.ExamId));
                if (hasSessions)
                {
                    return BadRequest(new
                    {
                        Message = "Lớp học phần đã có đề thi phát sinh lượt làm bài của sinh viên nên không thể xóa. Vui lòng chuyển lớp sang trạng thái lưu trữ!"
                    });
                }

                foreach (var exam in cls.Exams)
                {
                    exam.CourseClassId = null;
                }
            }

            _context.CourseClasses.Remove(cls);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Đã xóa lớp học phần thành công." });
        }

        [HttpPost("{id}/members/import")]
        [Authorize(Roles = "Teacher,Admin")]
        public async Task<IActionResult> ImportMembers(int id, [FromBody] ImportClassMembersDto dto)
        {
            var callerIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
            if (!int.TryParse(callerIdStr, out int callerId)) return Unauthorized();

            var cls = await _context.CourseClasses
                .Include(c => c.Members)
                .FirstOrDefaultAsync(c => c.Id == id);
            if (cls == null) return NotFound(new { Message = "Không tìm thấy lớp học phần." });
            if (role != "Admin" && cls.TeacherId != callerId) return Forbid();

            if (dto.Students == null || !dto.Students.Any())
            {
                return BadRequest(new { Message = "Danh sách sinh viên không được để trống." });
            }

            var incomingCodesLower = dto.Students
                .Where(s => !string.IsNullOrWhiteSpace(s.StudentCode))
                .Select(s => s.StudentCode.Trim().ToLower())
                .Distinct()
                .ToList();

            var matchedUsers = await _context.Users
                .AsNoTracking()
                .Where(u => incomingCodesLower.Contains(u.Username.ToLower()))
                .ToListAsync();
            var usersByCode = matchedUsers.ToDictionary(u => u.Username.Trim().ToLower(), u => u);

            int addedCount = 0;
            int updatedCount = 0;

            foreach (var item in dto.Students)
            {
                var cleanCode = (item.StudentCode ?? string.Empty).Trim();
                var cleanName = (item.FullName ?? string.Empty).Trim();
                if (string.IsNullOrWhiteSpace(cleanCode) || cleanCode.Length > 50 ||
                    string.IsNullOrWhiteSpace(cleanName) || cleanName.Length > 100)
                {
                    continue;
                }

                var codeLower = cleanCode.ToLower();
                usersByCode.TryGetValue(codeLower, out var matchedUser);

                var existing = cls.Members.FirstOrDefault(m => m.StudentCode.Trim().ToLower() == codeLower);
                if (existing != null)
                {
                    existing.StudentCode = cleanCode;
                    existing.FullName = cleanName;
                    if (matchedUser != null) existing.UserId = matchedUser.Id;
                    updatedCount++;
                }
                else
                {
                    _context.CourseClassMembers.Add(new CourseClassMember
                    {
                        CourseClassId = cls.Id,
                        StudentCode = cleanCode,
                        FullName = cleanName,
                        UserId = matchedUser?.Id,
                        AddedAt = DateTime.UtcNow
                    });
                    addedCount++;
                }
            }

            await _context.SaveChangesAsync();
            var totalMembers = await _context.CourseClassMembers.CountAsync(m => m.CourseClassId == cls.Id);

            return Ok(new
            {
                Message = $"Đã cập nhật danh sách lớp thành công! Thêm mới: {addedCount}, Cập nhật: {updatedCount}.",
                AddedCount = addedCount,
                UpdatedCount = updatedCount,
                TotalMembers = totalMembers
            });
        }

        [HttpDelete("{id}/members/{memberId}")]
        [Authorize(Roles = "Teacher,Admin")]
        public async Task<IActionResult> RemoveMember(int id, int memberId)
        {
            var callerIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
            if (!int.TryParse(callerIdStr, out int callerId)) return Unauthorized();

            var cls = await _context.CourseClasses.FirstOrDefaultAsync(c => c.Id == id);
            if (cls == null) return NotFound(new { Message = "Không tìm thấy lớp học phần." });
            if (role != "Admin" && cls.TeacherId != callerId) return Forbid();

            var member = await _context.CourseClassMembers.FirstOrDefaultAsync(m => m.Id == memberId && m.CourseClassId == id);
            if (member == null) return NotFound(new { Message = "Không tìm thấy sinh viên trong lớp học phần này." });

            _context.CourseClassMembers.Remove(member);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Đã xóa sinh viên khỏi lớp học phần." });
        }

        [HttpPost("join")]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> JoinClassByCode([FromBody] JoinClassDto dto)
        {
            var callerIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(callerIdStr, out int callerId)) return Unauthorized();

            var joinCode = (dto.JoinCode ?? string.Empty).Trim().ToUpperInvariant();
            if (string.IsNullOrWhiteSpace(joinCode))
            {
                return BadRequest(new { Message = "Vui lòng nhập mã lớp học phần." });
            }

            var cls = await _context.CourseClasses
                .Include(c => c.Teacher)
                .FirstOrDefaultAsync(c => c.JoinCode.ToUpper() == joinCode);

            if (cls == null)
            {
                return NotFound(new { Message = "Mã lớp học phần không chính xác hoặc không tồn tại." });
            }
            if (cls.IsArchived)
            {
                return BadRequest(new { Message = "Lớp học phần này đã được lưu trữ nên không nhận sinh viên mới." });
            }

            var student = await _context.Users.FindAsync(callerId);
            if (student == null) return Unauthorized();

            var studentUsernameLower = student.Username.Trim().ToLower();
            var existingMember = await _context.CourseClassMembers.FirstOrDefaultAsync(m =>
                m.CourseClassId == cls.Id &&
                (m.UserId == callerId || m.StudentCode.ToLower() == studentUsernameLower));

            if (existingMember != null)
            {
                if (existingMember.UserId == null)
                {
                    existingMember.UserId = student.Id;
                    await _context.SaveChangesAsync();
                }

                return Ok(new
                {
                    Message = $"Bạn đã nằm trong danh sách lớp \"{cls.Code} - {cls.Name}\".",
                    ClassId = cls.Id,
                    ClassName = cls.Name,
                    ClassCode = cls.Code
                });
            }

            _context.CourseClassMembers.Add(new CourseClassMember
            {
                CourseClassId = cls.Id,
                UserId = student.Id,
                StudentCode = student.Username,
                FullName = student.FullName,
                AddedAt = DateTime.UtcNow
            });
            await _context.SaveChangesAsync();

            return Ok(new
            {
                Message = $"Đã tham gia lớp học phần \"{cls.Code} - {cls.Name}\" thành công!",
                ClassId = cls.Id,
                ClassName = cls.Name,
                ClassCode = cls.Code
            });
        }
    }
}
