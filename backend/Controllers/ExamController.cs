using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProctoringApp.API.Data;
using ProctoringApp.API.DTOs.Exam;
using ProctoringApp.API.Models;
using System.Security.Claims;

namespace ProctoringApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Bắt buộc phải có Token (Đã đăng nhập) mới được gọi API này
    public class ExamController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ExamController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetExams()
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var role = User.FindFirstValue(ClaimTypes.Role);
            if (!int.TryParse(userIdStr, out int userId)) return Unauthorized();

            if (role == "Teacher" || role == "Admin")
            {
                // Quản trị viên thấy toàn bộ đề thi hệ thống; Giảng viên chỉ thấy đề do chính mình tạo
                var examsQuery = _context.Exams
                    .Include(e => e.Questions)
                    .Include(e => e.Enrollments)
                    .Include(e => e.CourseClass)
                    .Include(e => e.CreatedBy)
                    .AsQueryable();

                if (role != "Admin")
                {
                    examsQuery = examsQuery.Where(e =>
                        e.CreatedById == userId ||
                        (e.CourseClass != null && e.CourseClass.TeacherId == userId));
                }

                var exams = await examsQuery
                    .OrderByDescending(e => e.Id)
                    .ToListAsync();

                var examIds = exams.Select(e => e.Id).ToList();
                var sessionStats = await _context.ExamSessions
                    .Where(s => examIds.Contains(s.ExamId))
                    .GroupBy(s => s.ExamId)
                    .Select(g => new
                    {
                        ExamId = g.Key,
                        TotalSessions = g.Count(),
                        ActiveSessions = g.Count(s => s.Status == "InProgress")
                    })
                    .ToDictionaryAsync(x => x.ExamId, x => x);

                var teacherExams = exams.Select(e => new
                {
                    e.Id,
                    e.Title,
                    e.Description,
                    StartTime = DateTime.SpecifyKind(e.StartTime, DateTimeKind.Utc),
                    EndTime = DateTime.SpecifyKind(e.EndTime, DateTimeKind.Utc),
                    e.DurationMinutes,
                    e.AccessCode,
                    e.LateToleranceMinutes,
                    e.ShuffleQuestions,
                    e.ShuffleOptions,
                    e.RequireWhitelist,
                    e.MaxViolations,
                    e.RequireAiProctoring,
                    e.CourseClassId,
                    CourseClassCode = e.CourseClass != null ? e.CourseClass.Code : null,
                    CourseClassName = e.CourseClass != null ? e.CourseClass.Name : null,
                    e.IsArchived,
                    e.CreatedById,
                    CreatedByName = e.CreatedBy != null ? e.CreatedBy.FullName : null,
                    CreatedByUsername = e.CreatedBy != null ? e.CreatedBy.Username : null,
                    e.Questions,
                    EnrollmentsCount = e.Enrollments.Count,
                    SessionsCount = sessionStats.ContainsKey(e.Id) ? sessionStats[e.Id].TotalSessions : 0,
                    ActiveSessionsCount = sessionStats.ContainsKey(e.Id) ? sessionStats[e.Id].ActiveSessions : 0
                });
                return Ok(teacherExams);
            }
            else
            {
                // Học sinh thấy các đề đã tham gia bằng PIN HOẶC được gán qua Lớp học phần của mình
                var currentStudent = await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == userId);
                var studentUsernameLower = (currentStudent?.Username ?? string.Empty).Trim().ToLower();

                var studentClassIds = await _context.CourseClassMembers
                    .Where(m => m.CourseClass != null && !m.CourseClass.IsArchived &&
                        (m.UserId == userId || (studentUsernameLower != "" && m.StudentCode.ToLower() == studentUsernameLower)))
                    .Select(m => m.CourseClassId)
                    .Distinct()
                    .ToListAsync();

                var enrolledExamIds = await _context.ExamEnrollments
                    .Where(e => e.UserId == userId)
                    .Select(e => e.ExamId)
                    .ToListAsync();
                    
                var exams = await _context.Exams
                    .Where(e => enrolledExamIds.Contains(e.Id) ||
                                (e.CourseClassId.HasValue && studentClassIds.Contains(e.CourseClassId.Value) && !e.IsArchived))
                    .Include(e => e.Questions)
                    .Include(e => e.CourseClass)
                    .OrderByDescending(e => e.Id)
                    .ToListAsync();

                var visibleExamIds = exams.Select(e => e.Id).ToList();
                var sessions = await _context.ExamSessions
                    .Where(s => visibleExamIds.Contains(s.ExamId) && s.UserId == userId)
                    .ToListAsync();

                var result = exams.Select(e =>
                {
                    var s = sessions.FirstOrDefault(x => x.ExamId == e.Id);
                    return new
                    {
                        e.Id,
                        e.Title,
                        e.Description,
                        StartTime = DateTime.SpecifyKind(e.StartTime, DateTimeKind.Utc),
                        EndTime = DateTime.SpecifyKind(e.EndTime, DateTimeKind.Utc),
                        e.DurationMinutes,
                        e.AccessCode,
                        e.LateToleranceMinutes,
                        e.RequireWhitelist,
                        e.MaxViolations,
                        e.RequireAiProctoring,
                        e.CourseClassId,
                        CourseClassCode = e.CourseClass != null ? e.CourseClass.Code : null,
                        CourseClassName = e.CourseClass != null ? e.CourseClass.Name : null,
                        AssignedViaClass = e.CourseClassId.HasValue && studentClassIds.Contains(e.CourseClassId.Value),
                        ServerTimeUtc = DateTime.UtcNow,
                        Questions = e.Questions.Select(q => new { q.Id }),
                        Session = s == null ? null : new
                        {
                            s.Id,
                            s.Status,
                            s.TotalScore,
                            StartTime = DateTime.SpecifyKind(s.StartTime, DateTimeKind.Utc),
                            SubmitTime = s.SubmitTime.HasValue ? DateTime.SpecifyKind(s.SubmitTime.Value, DateTimeKind.Utc) : (DateTime?)null
                        }
                    };
                });

                return Ok(result);
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetExam(int id)
        {
            var role = User.FindFirstValue(ClaimTypes.Role);
            var exam = await _context.Exams
                .Include(e => e.Questions)
                .Include(e => e.CourseClass)
                .FirstOrDefaultAsync(e => e.Id == id);
            if (exam == null) return NotFound();

            // Nếu là Thí sinh: Bảo mật đề thi, KHÔNG trả về đáp án đúng (CorrectAnswer) trong JSON để chống F12
            if (role == "Student")
            {
                var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (!int.TryParse(userIdStr, out int uid)) return Unauthorized();

                var u = await _context.Users.FindAsync(uid);
                var avatarUrl = u?.AvatarUrl;

                if (exam.CourseClassId.HasValue)
                {
                    var uCodeLower = (u?.Username ?? string.Empty).Trim().ToLower();
                    var inClass = await _context.CourseClassMembers.AnyAsync(m =>
                        m.CourseClassId == exam.CourseClassId.Value &&
                        (m.UserId == uid || (uCodeLower != "" && m.StudentCode.ToLower() == uCodeLower)));
                    if (!inClass)
                    {
                        return Forbid();
                    }
                }
                else
                {
                    var isEnrolled = await _context.ExamEnrollments.AnyAsync(e => e.ExamId == exam.Id && e.UserId == uid);
                    if (!isEnrolled)
                    {
                        return Forbid();
                    }
                }

                var studentView = new
                {
                    exam.Id,
                    exam.Title,
                    exam.Description,
                    exam.DurationMinutes,
                    StartTime = DateTime.SpecifyKind(exam.StartTime, DateTimeKind.Utc),
                    EndTime = DateTime.SpecifyKind(exam.EndTime, DateTimeKind.Utc),
                    exam.AccessCode,
                    exam.ShuffleQuestions,
                    exam.ShuffleOptions,
                    exam.LateToleranceMinutes,
                    exam.RequireWhitelist,
                    exam.MaxViolations,
                    exam.RequireAiProctoring,
                    exam.CourseClassId,
                    CourseClassCode = exam.CourseClass?.Code,
                    CourseClassName = exam.CourseClass?.Name,
                    exam.IsArchived,
                    ServerTimeUtc = DateTime.UtcNow,
                    UserAvatarUrl = avatarUrl,
                    Questions = exam.Questions.Select(q => new
                    {
                        q.Id,
                        q.Content,
                        q.OptionsJSON,
                        q.Points,
                        q.ImageUrl
                    })
                };
                return Ok(studentView);
            }

            var callerIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (role != "Admin" && (!int.TryParse(callerIdStr, out int teacherCallerId) ||
                (exam.CreatedById != teacherCallerId && exam.CourseClass?.TeacherId != teacherCallerId)))
            {
                return Forbid();
            }

            var sessionCount = await _context.ExamSessions.CountAsync(s => s.ExamId == id);

            var teacherView = new
            {
                exam.Id,
                exam.Title,
                exam.Description,
                exam.DurationMinutes,
                StartTime = DateTime.SpecifyKind(exam.StartTime, DateTimeKind.Utc),
                EndTime = DateTime.SpecifyKind(exam.EndTime, DateTimeKind.Utc),
                exam.AccessCode,
                exam.ShuffleQuestions,
                exam.ShuffleOptions,
                exam.LateToleranceMinutes,
                exam.RequireWhitelist,
                exam.MaxViolations,
                exam.RequireAiProctoring,
                exam.CourseClassId,
                CourseClassCode = exam.CourseClass?.Code,
                CourseClassName = exam.CourseClass?.Name,
                exam.IsArchived,
                exam.CreatedById,
                SessionCount = sessionCount,
                IsQuestionsLocked = sessionCount > 0,
                exam.Questions
            };
            return Ok(teacherView);
        }

        [HttpPost("join")]
        public async Task<IActionResult> JoinExam([FromBody] JoinExamDto dto)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out int userId)) return Unauthorized();

            if (string.IsNullOrWhiteSpace(dto.AccessCode))
                return BadRequest(new { Message = "Vui lòng nhập mã phòng thi!" });

            var cleanCode = dto.AccessCode.Trim();
            var exam = await _context.Exams.Include(e => e.Questions).FirstOrDefaultAsync(e => e.AccessCode == cleanCode);
            if (exam == null) return NotFound(new { Message = "Mã phòng thi không chính xác hoặc không tồn tại!" });

            if (exam.IsArchived)
            {
                return BadRequest(new { Message = "Ca thi này đã được Giảng viên đóng và lưu trữ. Không thể tham gia thi nữa!" });
            }

            // Kiểm tra quyền vào lớp học phần nếu ca thi gắn với một lớp cố định
            if (exam.CourseClassId.HasValue)
            {
                var joinUser = await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == userId);
                var joinCodeLower = (joinUser?.Username ?? string.Empty).Trim().ToLower();
                var isClassMember = await _context.CourseClassMembers.AnyAsync(m =>
                    m.CourseClassId == exam.CourseClassId.Value &&
                    (m.UserId == userId || (joinCodeLower != "" && m.StudentCode.ToLower() == joinCodeLower)));

                if (!isClassMember)
                {
                    return BadRequest(new
                    {
                        Message = "Ca thi này chỉ dành riêng cho sinh viên thuộc lớp học phần được gán. Bạn không thuộc danh sách lớp này!",
                        Code = "NOT_IN_CLASS"
                    });
                }
            }

            // Kiểm tra Whitelist nếu ca thi yêu cầu danh sách lớp cố định
            if (exam.RequireWhitelist)
            {
                var user = await _context.Users.FindAsync(userId);
                if (user != null)
                {
                    var isWhitelisted = await _context.ExamWhitelists.AnyAsync(w => 
                        w.ExamId == exam.Id && 
                        (w.StudentCode.ToLower() == user.Username.ToLower() || 
                         w.FullName.ToLower() == user.FullName.ToLower()));
                    
                    if (!isWhitelisted)
                    {
                        return BadRequest(new { 
                            Message = $"Tài khoản/MSSV ({user.Username} - {user.FullName}) không có trong danh sách được cấp phép dự thi ca thi này. Vui lòng liên hệ Giảng viên hoặc Phòng Đào tạo!",
                            Code = "NOT_IN_WHITELIST"
                        });
                    }
                }
            }

            var alreadyJoined = await _context.ExamEnrollments.AnyAsync(e => e.ExamId == exam.Id && e.UserId == userId);
            if (!alreadyJoined)
            {
                _context.ExamEnrollments.Add(new ExamEnrollment { ExamId = exam.Id, UserId = userId });
                await _context.SaveChangesAsync();
            }

            var session = await _context.ExamSessions
                .FirstOrDefaultAsync(s => s.ExamId == exam.Id && s.UserId == userId);

            return Ok(new
            {
                Message = "Đã tìm thấy phòng thi",
                ExamId = exam.Id,
                ExamTitle = exam.Title,
                AccessCode = exam.AccessCode,
                Status = session != null ? session.Status : "NotStarted",
                SessionId = session?.Id
            });
        }

        [HttpDelete("enrollment/{examId}")]
        public async Task<IActionResult> LeaveExam(int examId)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out int userId)) return Unauthorized();

            // Chặn thí sinh tự rời phòng sau khi đã bắt đầu hoặc hoàn tất làm bài
            var hasSession = await _context.ExamSessions
                .AnyAsync(s => s.ExamId == examId && s.UserId == userId);
            if (hasSession)
                return BadRequest(new { Message = "Không thể rời khỏi phòng thi khi đã phát sinh phiên làm bài." });

            var enrollment = await _context.ExamEnrollments
                .FirstOrDefaultAsync(e => e.ExamId == examId && e.UserId == userId);

            if (enrollment != null)
            {
                _context.ExamEnrollments.Remove(enrollment);
                await _context.SaveChangesAsync();
            }

            return Ok(new { Message = "Đã rời khỏi phòng thi thành công." });
        }

        [HttpPost]
        [Authorize(Roles = "Teacher,Admin")]
        public async Task<IActionResult> CreateExam(CreateExamDto dto)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
            if (!int.TryParse(userIdStr, out int userId)) return Unauthorized();

            if (dto.CourseClassId.HasValue)
            {
                var targetClass = await _context.CourseClasses.AsNoTracking().FirstOrDefaultAsync(c => c.Id == dto.CourseClassId.Value);
                if (targetClass == null)
                {
                    return BadRequest(new { Message = "Lớp học phần được chọn không tồn tại." });
                }
                if (role != "Admin" && targetClass.TeacherId != userId)
                {
                    return Forbid();
                }
            }

            // Random mã PIN 6 số duy nhất
            string accessCode;
            do
            {
                accessCode = new Random().Next(100000, 999999).ToString();
            } while (await _context.Exams.AnyAsync(e => e.AccessCode == accessCode));

            var exam = new Exam
            {
                Title = dto.Title,
                Description = dto.Description,
                StartTime = dto.StartTime,
                EndTime = dto.EndTime,
                DurationMinutes = dto.DurationMinutes,
                CreatedById = userId,
                AccessCode = accessCode,
                ShuffleQuestions = dto.ShuffleQuestions,
                ShuffleOptions = dto.ShuffleOptions,
                LateToleranceMinutes = dto.LateToleranceMinutes >= 0 ? dto.LateToleranceMinutes : 0,
                RequireWhitelist = dto.RequireWhitelist,
                MaxViolations = Math.Clamp(dto.MaxViolations, 0, 20),
                RequireAiProctoring = dto.RequireAiProctoring,
                CourseClassId = dto.CourseClassId
            };

            _context.Exams.Add(exam);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetExam), new { id = exam.Id }, exam);
        }

        public class UpdateExamDto : CreateExamDto
        {
            public List<UpdateQuestionDto>? Questions { get; set; }
        }

        public class UpdateQuestionDto
        {
            public int? Id { get; set; }
            public string Content { get; set; } = string.Empty;
            public string OptionsJSON { get; set; } = string.Empty;
            public string CorrectAnswer { get; set; } = string.Empty;
            public int Points { get; set; } = 1;
            public string? ImageUrl { get; set; }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Teacher,Admin")]
        public async Task<IActionResult> UpdateExam(int id, [FromBody] UpdateExamDto dto)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var role = User.FindFirstValue(ClaimTypes.Role);
            if (!int.TryParse(userIdStr, out int userId)) return Unauthorized();

            var exam = await _context.Exams
                .Include(e => e.Questions)
                .Include(e => e.CourseClass)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (exam == null) return NotFound(new { Message = "Đề thi không tồn tại!" });

            if (role != "Admin" && exam.CreatedById != userId && exam.CourseClass?.TeacherId != userId)
            {
                return Forbid();
            }

            if (dto.CourseClassId.HasValue)
            {
                var targetClass = await _context.CourseClasses.AsNoTracking().FirstOrDefaultAsync(c => c.Id == dto.CourseClassId.Value);
                if (targetClass == null)
                {
                    return BadRequest(new { Message = "Lớp học phần được chọn không tồn tại." });
                }
                if (role != "Admin" && targetClass.TeacherId != userId)
                {
                    return Forbid();
                }
            }

            exam.Title = dto.Title;
            exam.Description = dto.Description;
            exam.StartTime = dto.StartTime;
            exam.EndTime = dto.EndTime;
            exam.DurationMinutes = dto.DurationMinutes;
            exam.LateToleranceMinutes = dto.LateToleranceMinutes >= 0 ? dto.LateToleranceMinutes : 0;
            exam.ShuffleQuestions = dto.ShuffleQuestions;
            exam.ShuffleOptions = dto.ShuffleOptions;
            exam.RequireWhitelist = dto.RequireWhitelist;
            exam.MaxViolations = Math.Clamp(dto.MaxViolations, 0, 20);
            exam.RequireAiProctoring = dto.RequireAiProctoring;
            exam.CourseClassId = dto.CourseClassId;

            // Nếu người dùng cập nhật lại danh sách câu hỏi
            if (dto.Questions != null && dto.Questions.Any())
            {
                var sessionCount = await _context.ExamSessions.CountAsync(s => s.ExamId == id);
                if (sessionCount > 0)
                {
                    return BadRequest(new
                    {
                        Message = $"Đề thi đã có {sessionCount} lượt thí sinh làm bài nên không thể thay đổi ngân hàng câu hỏi. Bạn chỉ có thể cập nhật tên, khung giờ hoặc cấu hình phòng thi."
                    });
                }

                if (exam.Questions.Any())
                {
                    _context.Questions.RemoveRange(exam.Questions);
                }

                foreach (var q in dto.Questions)
                {
                    _context.Questions.Add(new Question
                    {
                        ExamId = exam.Id,
                        Content = q.Content,
                        OptionsJSON = q.OptionsJSON,
                        CorrectAnswer = q.CorrectAnswer,
                        Points = q.Points > 0 ? q.Points : 1,
                        ImageUrl = string.IsNullOrWhiteSpace(q.ImageUrl) ? null : q.ImageUrl.Trim()
                    });
                }
            }

            await _context.SaveChangesAsync();
            return Ok(new { Message = "Cập nhật đề thi thành công!", Exam = exam });
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Teacher,Admin")]
        public async Task<IActionResult> DeleteExam(int id)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var role = User.FindFirstValue(ClaimTypes.Role);
            if (!int.TryParse(userIdStr, out int userId)) return Unauthorized();

            var exam = await _context.Exams
                .Include(e => e.Questions)
                .Include(e => e.Enrollments)
                .Include(e => e.Whitelists)
                .Include(e => e.CourseClass)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (exam == null) return NotFound(new { Message = "Đề thi không tồn tại!" });

            if (role != "Admin" && exam.CreatedById != userId && exam.CourseClass?.TeacherId != userId)
            {
                return Forbid();
            }

            // Kiểm tra quy chế khảo thí: Chặn xóa cứng nếu đề thi đã có sinh viên làm bài hoặc có bằng chứng gian lận
            var sessionCount = await _context.ExamSessions.CountAsync(s => s.ExamId == id);
            if (sessionCount > 0)
            {
                var cheatCount = await _context.CheatingLogs.CountAsync(l => l.ExamSession != null && l.ExamSession.ExamId == id);
                return BadRequest(new
                {
                    Message = $"Theo quy chế khảo thí và an toàn dữ liệu, bạn không thể xóa vĩnh viễn đề thi đã phát sinh {sessionCount} lượt làm bài và {cheatCount} bằng chứng giám sát AI. Vui lòng sử dụng tính năng 'Lưu trữ ca thi' (Archive) để bảo tồn hồ sơ thanh tra và phúc khảo!",
                    Code = "EXAM_HAS_SESSIONS_CANNOT_DELETE",
                    SessionsCount = sessionCount,
                    CheatingLogsCount = cheatCount
                });
            }

            // Nếu đề thi nháp (chưa có ai làm bài), cho phép xóa vĩnh viễn
            if (exam.Questions.Any()) _context.Questions.RemoveRange(exam.Questions);
            if (exam.Enrollments.Any()) _context.ExamEnrollments.RemoveRange(exam.Enrollments);
            if (exam.Whitelists.Any()) _context.ExamWhitelists.RemoveRange(exam.Whitelists);

            _context.Exams.Remove(exam);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Đã xóa vĩnh viễn đề thi thành công!" });
        }

        [HttpPut("{id}/archive")]
        [Authorize(Roles = "Teacher,Admin")]
        public async Task<IActionResult> ToggleArchiveExam(int id)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var role = User.FindFirstValue(ClaimTypes.Role);
            if (!int.TryParse(userIdStr, out int userId)) return Unauthorized();

            var exam = await _context.Exams
                .Include(e => e.CourseClass)
                .FirstOrDefaultAsync(e => e.Id == id);
            if (exam == null) return NotFound(new { Message = "Đề thi không tồn tại!" });

            if (role != "Admin" && exam.CreatedById != userId && exam.CourseClass?.TeacherId != userId)
            {
                return Forbid();
            }

            exam.IsArchived = !exam.IsArchived;
            await _context.SaveChangesAsync();

            var msg = exam.IsArchived
                ? "Đã lưu trữ ca thi thành công! Hồ sơ điểm số và bằng chứng AI được bảo toàn an toàn."
                : "Đã khôi phục ca thi về danh sách hoạt động!";

            return Ok(new
            {
                Message = msg,
                ExamId = exam.Id,
                IsArchived = exam.IsArchived
            });
        }

        [HttpGet("{id}/leaderboard")]
        [Authorize(Roles = "Teacher,Admin")]
        public async Task<IActionResult> GetLeaderboard(int id)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var role = User.FindFirstValue(ClaimTypes.Role);
            if (!int.TryParse(userIdStr, out int userId)) return Unauthorized();

            var exam = await _context.Exams
                .Include(e => e.Questions)
                .FirstOrDefaultAsync(e => e.Id == id && (role == "Admin" || e.CreatedById == userId || (e.CourseClass != null && e.CourseClass.TeacherId == userId)));
            if (exam == null) return NotFound(new { Message = "Kỳ thi không tồn tại hoặc bạn không có quyền xem." });

            var rawSessions = await _context.ExamSessions
                .Include(s => s.User)
                .Where(s => s.ExamId == id && (s.Status == "Submitted" || s.Status == "Banned"))
                .OrderBy(s => s.Status == "Banned" ? 1 : 0)
                .ThenByDescending(s => s.Status == "Banned" ? 0f : s.TotalScore)
                .ThenBy(s => s.SubmitTime)
                .ToListAsync();

            var maxScore = exam.Questions != null && exam.Questions.Any() ? exam.Questions.Sum(q => q.Points) : 10;
            if (maxScore <= 0) maxScore = 10;

            var sessions = rawSessions.Select(s => {
                bool isBanned = s.Status == "Banned";
                float effectiveTotalScore = isBanned ? 0f : s.TotalScore;
                double score10 = isBanned ? 0.0 : Math.Round(((double)effectiveTotalScore / maxScore) * 10.0, 2);
                string letterGrade = isBanned ? "F" : (score10 >= 8.5 ? "A" : score10 >= 7.0 ? "B" : score10 >= 5.5 ? "C" : score10 >= 4.0 ? "D" : "F");
                double gpa4 = isBanned ? 0.0 : (score10 >= 8.5 ? 4.0 : score10 >= 7.0 ? 3.0 : score10 >= 5.5 ? 2.0 : score10 >= 4.0 ? 1.0 : 0.0);
                string passStatus = isBanned ? "Đình chỉ thi" : (score10 >= 4.0 ? "Đạt" : "Học lại");
                string classification = isBanned ? "Vi phạm quy chế (0đ)" : (score10 >= 8.5 ? "Giỏi" : score10 >= 7.0 ? "Khá" : score10 >= 5.5 ? "Trung bình" : score10 >= 4.0 ? "Trung bình yếu" : "Kém");

                return new {
                    SessionId = s.Id,
                    StudentId = s.UserId,
                    Status = s.Status,
                    IsBanned = isBanned,
                    StudentName = s.User != null ? s.User.FullName : "Ẩn danh",
                    StudentUsername = s.User != null ? s.User.Username : "",
                    StudentCode = s.User != null ? s.User.Username : "",
                    TotalScore = effectiveTotalScore,
                    Score10 = score10,
                    LetterGrade = letterGrade,
                    Gpa4 = gpa4,
                    PassStatus = passStatus,
                    Classification = classification,
                    StartTime = s.StartTime,
                    SubmitTime = s.SubmitTime
                };
            }).ToList();

            var scores10 = sessions.Select(s => s.Score10).ToList();
            var stats = new {
                TotalSubmissions = sessions.Count,
                BannedCount = sessions.Count(s => s.IsBanned),
                AverageScore10 = scores10.Any() ? Math.Round(scores10.Average(), 2) : 0,
                HighestScore10 = scores10.Any() ? scores10.Max() : 0,
                LowestScore10 = scores10.Any() ? scores10.Min() : 0,
                PassCount = sessions.Count(s => !s.IsBanned && s.Score10 >= 4.0),
                FailCount = sessions.Count(s => s.IsBanned || s.Score10 < 4.0),
                PassRatePercent = sessions.Any() ? Math.Round((double)sessions.Count(s => !s.IsBanned && s.Score10 >= 4.0) / sessions.Count * 100.0, 1) : 0,
                CountA = sessions.Count(s => s.LetterGrade == "A"),
                CountB = sessions.Count(s => s.LetterGrade == "B"),
                CountC = sessions.Count(s => s.LetterGrade == "C"),
                CountD = sessions.Count(s => s.LetterGrade == "D"),
                CountF = sessions.Count(s => s.LetterGrade == "F")
            };

            return Ok(new { 
                ExamTitle = exam.Title, 
                MaxScore = maxScore, 
                Leaderboard = sessions,
                ClassStats = stats
            });
        }

        // Phòng giám sát thời gian thực (Live Proctoring Classroom Monitoring)
        [HttpGet("{id}/live-status")]
        [Authorize(Roles = "Teacher,Admin")]
        public async Task<IActionResult> GetLiveStatus(int id)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var role = User.FindFirstValue(ClaimTypes.Role);
            if (!int.TryParse(userIdStr, out int userId)) return Unauthorized();

            var exam = await _context.Exams
                .Include(e => e.Questions)
                .Include(e => e.CourseClass)
                .FirstOrDefaultAsync(e => e.Id == id && (role == "Admin" || e.CreatedById == userId || (e.CourseClass != null && e.CourseClass.TeacherId == userId)));
            if (exam == null) return NotFound(new { Message = "Kỳ thi không tồn tại hoặc bạn không có quyền xem." });

            var enrollments = await _context.ExamEnrollments
                .Where(ee => ee.ExamId == id)
                .Include(ee => ee.User)
                .ToListAsync();

            var sessions = await _context.ExamSessions
                .Where(s => s.ExamId == id)
                .Include(s => s.User)
                .Include(s => s.StudentAnswers)
                .Include(s => s.CheatingLogs)
                .ToListAsync();

            var candidateUsers = new List<User>();
            candidateUsers.AddRange(enrollments.Select(ee => ee.User).Where(u => u != null)!);
            candidateUsers.AddRange(sessions.Select(s => s.User).Where(u => u != null)!);

            if (exam.CourseClassId.HasValue)
            {
                var classMembers = await _context.CourseClassMembers
                    .Where(m => m.CourseClassId == exam.CourseClassId.Value)
                    .Include(m => m.User)
                    .ToListAsync();

                candidateUsers.AddRange(classMembers.Where(m => m.User != null).Select(m => m.User!));

                var unlinkedCodes = classMembers
                    .Where(m => m.User == null && !string.IsNullOrWhiteSpace(m.StudentCode))
                    .Select(m => m.StudentCode.Trim().ToLower())
                    .Distinct()
                    .ToList();

                if (unlinkedCodes.Count > 0)
                {
                    var matchedClassUsers = await _context.Users
                        .AsNoTracking()
                        .Where(u => unlinkedCodes.Contains(u.Username.ToLower()))
                        .ToListAsync();
                    candidateUsers.AddRange(matchedClassUsers);
                }
            }

            var enrolledUsers = candidateUsers
                .GroupBy(u => u.Id)
                .Select(g => g.First())
                .ToList();

            var students = enrolledUsers.Select(user =>
            {
                var session = sessions.FirstOrDefault(s => s.UserId == user!.Id);
                var logs = session?.CheatingLogs.OrderByDescending(cl => cl.CreatedAt).ToList() ?? new List<CheatingLog>();
                ExamSessionController.LiveSnapshotState? liveSnap = null;
                if (session != null && session.Status == "InProgress")
                {
                    ExamSessionController.LiveSnapshots.TryGetValue(session.Id, out liveSnap);
                }

                return new
                {
                    UserId = user!.Id,
                    FullName = user.FullName,
                    Username = user.Username,
                    AvatarUrl = user.AvatarUrl,
                    SessionId = session?.Id,
                    Status = session == null ? "NotStarted" : session.Status,
                    ExtraMinutes = session?.ExtraMinutes ?? 0,
                    StartTime = session?.StartTime,
                    SubmitTime = session?.SubmitTime,
                    TotalScore = session?.TotalScore ?? 0,
                    AnsweredCount = session?.StudentAnswers.Count ?? 0,
                    TotalQuestions = exam.Questions.Count,
                    ViolationsCount = logs.Count,
                    HardViolationsCount = logs.Count(l => !string.Equals(l.Severity, "Soft", StringComparison.OrdinalIgnoreCase)),
                    SoftWarningsCount = logs.Count(l => string.Equals(l.Severity, "Soft", StringComparison.OrdinalIgnoreCase)),
                    CheckinSnapshotUrl = session?.CheckinSnapshotUrl,
                    LiveWebcamUrl = liveSnap?.WebcamDataUrl,
                    LiveScreenUrl = liveSnap?.ScreenDataUrl,
                    LastLiveSnapshotAt = liveSnap?.UpdatedAtUtc,
                    LatestLog = logs.Select(l => new {
                        l.Id,
                        l.CheatingType,
                        l.SnapshotUrl,
                        l.AudioUrl,
                        l.EvidenceSource,
                        l.Severity,
                        l.CreatedAt
                    }).FirstOrDefault(),
                    RecentLogs = logs.Take(5).Select(l => new {
                        l.Id,
                        l.CheatingType,
                        l.SnapshotUrl,
                        l.AudioUrl,
                        l.EvidenceSource,
                        l.Severity,
                        l.CreatedAt
                    }).ToList()
                };
            }).OrderByDescending(s => s.ViolationsCount).ThenBy(s => s.Status).ToList();

            var stats = new
            {
                TotalEnrolled = enrolledUsers.Count,
                InProgressCount = students.Count(s => s.Status == "InProgress"),
                SubmittedCount = students.Count(s => s.Status == "Submitted"),
                BannedCount = students.Count(s => s.Status == "Banned"),
                NotStartedCount = students.Count(s => s.Status == "NotStarted"),
                ViolatingStudentsCount = students.Count(s => s.ViolationsCount > 0),
                TotalViolations = students.Sum(s => s.ViolationsCount)
            };

            return Ok(new
            {
                Exam = new
                {
                    exam.Id,
                    exam.Title,
                    exam.Description,
                    exam.DurationMinutes,
                    exam.AccessCode,
                    exam.StartTime,
                    exam.EndTime,
                    exam.ShuffleQuestions,
                    exam.ShuffleOptions,
                    exam.MaxViolations,
                    exam.RequireAiProctoring,
                    TotalQuestions = exam.Questions.Count
                },
                Stats = stats,
                Students = students
            });
        }

        // ==========================================
        // NHÓM 3: PHÂN TÍCH CHỈ SỐ SƯ PHẠM ĐỀ THI (ITEM ANALYSIS & PSYCHOMETRICS CTT)
        // ==========================================
        [HttpGet("{id}/item-analysis")]
        [Authorize(Roles = "Teacher,Admin")]
        public async Task<IActionResult> GetItemAnalysis(int id)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out int userId)) return Unauthorized();
            var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;

            var exam = await _context.Exams
                .Include(e => e.Questions)
                .FirstOrDefaultAsync(e => e.Id == id && (role == "Admin" || e.CreatedById == userId || (e.CourseClass != null && e.CourseClass.TeacherId == userId)));
            if (exam == null) return NotFound(new { Message = "Kỳ thi không tồn tại hoặc bạn không có quyền xem." });

            var submittedSessions = await _context.ExamSessions
                .Where(s => s.ExamId == id && s.Status == "Submitted")
                .Include(s => s.StudentAnswers)
                .OrderByDescending(s => s.TotalScore)
                .ToListAsync();

            int totalSubmissions = submittedSessions.Count;
            var questions = exam.Questions.OrderBy(q => q.Id).ToList();
            var maxScore = exam.Questions.Any() ? exam.Questions.Sum(q => q.Points) : 10;
            if (maxScore <= 0) maxScore = 10;

            if (totalSubmissions == 0)
            {
                return Ok(new
                {
                    ExamId = exam.Id,
                    ExamTitle = exam.Title,
                    TotalQuestions = questions.Count,
                    TotalSubmissions = 0,
                    ClassSummary = new
                    {
                        TotalSubmissions = 0,
                        MaxPossibleScore = maxScore,
                        AverageScore10 = 0.0,
                        MedianScore10 = 0.0,
                        HighestScore10 = 0.0,
                        LowestScore10 = 0.0,
                        StandardDeviation = 0.0,
                        PassRatePercent = 0.0,
                        FailRatePercent = 0.0,
                        KelleyGroupSize = 0,
                        GradeCounts = new Dictionary<string, int> { { "A", 0 }, { "B", 0 }, { "C", 0 }, { "D", 0 }, { "F", 0 } }
                    },
                    Questions = questions.Select((q, idx) => new
                    {
                        QuestionIndex = idx + 1,
                        q.Id,
                        q.Content,
                        q.OptionsJSON,
                        q.CorrectAnswer,
                        q.Points,
                        DifficultyP = 0.0,
                        DifficultyLabel = "Chưa có dữ liệu",
                        DifficultyColor = "zinc",
                        DiscriminationD = 0.0,
                        DiscriminationLabel = "Chưa có dữ liệu",
                        DiscriminationColor = "zinc",
                        DistractorCounts = new Dictionary<string, int> { { "A", 0 }, { "B", 0 }, { "C", 0 }, { "D", 0 }, { "Trống", 0 } },
                        TotalAnswers = 0,
                        CorrectCount = 0,
                        PHigh = 0.0,
                        PLow = 0.0,
                        Recommendation = "Cần ít nhất 1 bài thi hoàn thành nộp bài để hệ thống phân tích chỉ số sư phạm."
                    })
                });
            }

            // 1. Phân nhóm Kelley 27% theo điểm thực làm (RawScore từ StudentAnswers) để kỷ luật -25%/-50% không làm lệch chỉ số phân cách D
            var questionPointsMap = questions.ToDictionary(q => q.Id, q => q.Points);
            var questionCorrectMap = questions.ToDictionary(q => q.Id, q => q.CorrectAnswer.Trim());
            var sessionsByRawScore = submittedSessions
                .OrderByDescending(s => s.StudentAnswers.Sum(sa =>
                {
                    if (!questionPointsMap.TryGetValue(sa.QuestionId, out var pts)) return 0f;
                    var isRight = sa.IsCorrect || (questionCorrectMap.TryGetValue(sa.QuestionId, out var corr) &&
                        sa.SelectedOption.Trim().Equals(corr, StringComparison.OrdinalIgnoreCase));
                    return isRight ? pts : 0f;
                }))
                .ToList();

            int groupSize = Math.Max(1, (int)Math.Round(totalSubmissions * 0.27));
            if (totalSubmissions < 4) groupSize = Math.Max(1, totalSubmissions / 2);

            var highGroup = sessionsByRawScore.Take(groupSize).ToList();
            var lowGroup = sessionsByRawScore.Skip(Math.Max(0, totalSubmissions - groupSize)).Take(groupSize).ToList();

            // 2. Tính toán từng câu hỏi
            var analyzedQuestions = questions.Select((q, idx) =>
            {
                var allAnswers = submittedSessions
                    .SelectMany(s => s.StudentAnswers.Where(sa => sa.QuestionId == q.Id))
                    .ToList();

                int totalAnswered = allAnswers.Count;
                int correctCount = allAnswers.Count(a => a.IsCorrect || a.SelectedOption.Trim().Equals(q.CorrectAnswer.Trim(), StringComparison.OrdinalIgnoreCase));

                var distractorCounts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
                {
                    { "A", 0 }, { "B", 0 }, { "C", 0 }, { "D", 0 }, { "Trống", 0 }
                };

                foreach (var ans in allAnswers)
                {
                    var opt = ans.SelectedOption?.Trim().ToUpper() ?? "";
                    if (string.IsNullOrEmpty(opt)) distractorCounts["Trống"]++;
                    else if (distractorCounts.ContainsKey(opt)) distractorCounts[opt]++;
                    else distractorCounts[opt] = 1;
                }

                // Độ khó P-value = R / N (0.00 -> 1.00)
                double pValue = totalSubmissions > 0 ? Math.Round((double)correctCount / totalSubmissions, 2) : 0;
                string diffLabel = "Trung bình (Chuẩn ĐH)";
                string diffColor = "blue";
                if (pValue >= 0.85) { diffLabel = "Rất dễ (Ít phân hóa)"; diffColor = "emerald"; }
                else if (pValue >= 0.60) { diffLabel = "Dễ vừa phải (Đạt chuẩn)"; diffColor = "teal"; }
                else if (pValue >= 0.40) { diffLabel = "Trung bình (Chuẩn ĐH)"; diffColor = "blue"; }
                else if (pValue >= 0.20) { diffLabel = "Khó"; diffColor = "amber"; }
                else { diffLabel = "Rất khó / Nguy cơ lỗi đề"; diffColor = "rose"; }

                // Độ phân cách D-index = P_high - P_low
                int highCorrect = highGroup.Count(s => s.StudentAnswers.Any(sa => sa.QuestionId == q.Id && (sa.IsCorrect || sa.SelectedOption.Trim().Equals(q.CorrectAnswer.Trim(), StringComparison.OrdinalIgnoreCase))));
                int lowCorrect = lowGroup.Count(s => s.StudentAnswers.Any(sa => sa.QuestionId == q.Id && (sa.IsCorrect || sa.SelectedOption.Trim().Equals(q.CorrectAnswer.Trim(), StringComparison.OrdinalIgnoreCase))));

                double pHigh = highGroup.Count > 0 ? (double)highCorrect / highGroup.Count : 0;
                double pLow = lowGroup.Count > 0 ? (double)lowCorrect / lowGroup.Count : 0;
                double dIndex = Math.Round(pHigh - pLow, 2);

                string discLabel = "Tốt";
                string discColor = "blue";
                string recommendation = "Câu hỏi đạt chuẩn khảo thí.";

                if (dIndex >= 0.40)
                {
                    discLabel = "Xuất sắc (Phân hóa cao)";
                    discColor = "emerald";
                    recommendation = "Câu hỏi xuất sắc! Phân loại học lực sinh viên rất rõ rệt. Nên đưa vào ngân hàng đề thi chuẩn.";
                }
                else if (dIndex >= 0.30)
                {
                    discLabel = "Tốt";
                    discColor = "teal";
                    recommendation = "Câu hỏi chất lượng tốt, đảm bảo độ phân hóa chuẩn mực.";
                }
                else if (dIndex >= 0.20)
                {
                    discLabel = "Tạm chấp nhận";
                    discColor = "amber";
                    recommendation = "Câu hỏi có độ phân hóa trung bình, nên tinh chỉnh lại các phương án gây nhiễu để tăng chất lượng.";
                }
                else if (dIndex >= 0)
                {
                    discLabel = "Kém (Ít phân hóa)";
                    discColor = "zinc";
                    recommendation = "Độ phân hóa kém. Cả sinh viên giỏi và yếu đều trả lời giống nhau. Cần biên tập lại câu hỏi.";
                }
                else
                {
                    discLabel = "BÁO ĐỘNG ĐẢO CHIỀU (D < 0)";
                    discColor = "rose";
                    recommendation = "CẢNH BÁO: Điểm phân cách âm! Sinh viên giỏi lại chọn sai, sinh viên yếu lại làm đúng. Cần kiểm tra ngay xem đáp án đúng có bị nhập nhầm hoặc câu hỏi gây bẫy oan hay không!";
                }

                // Nhận diện phương án nhiễu vô hiệu (0 người chọn)
                var deadDistractors = distractorCounts
                    .Where(kv => !kv.Key.Equals(q.CorrectAnswer.Trim(), StringComparison.OrdinalIgnoreCase) && kv.Key != "Trống" && kv.Value == 0)
                    .Select(kv => kv.Key)
                    .ToList();
                if (deadDistractors.Any() && dIndex >= 0)
                {
                    recommendation += $" Gợi ý: Phương án ({string.Join(", ", deadDistractors)}) không có ai chọn (nhiễu vô hiệu), nên thay đổi nội dung.";
                }

                return new
                {
                    QuestionIndex = idx + 1,
                    q.Id,
                    q.Content,
                    q.OptionsJSON,
                    q.CorrectAnswer,
                    q.Points,
                    DifficultyP = pValue,
                    DifficultyLabel = diffLabel,
                    DifficultyColor = diffColor,
                    DiscriminationD = dIndex,
                    DiscriminationLabel = discLabel,
                    DiscriminationColor = discColor,
                    DistractorCounts = distractorCounts,
                    TotalAnswers = totalAnswered,
                    CorrectCount = correctCount,
                    PHigh = Math.Round(pHigh, 2),
                    PLow = Math.Round(pLow, 2),
                    Recommendation = recommendation
                };
            }).ToList();

            // 3. Thống kê điểm số tổng thể theo chuẩn Đại học
            var scores10 = submittedSessions.Select(s => (s.TotalScore / (double)maxScore) * 10.0).ToList();
            double avgScore10 = Math.Round(scores10.Average(), 2);

            double variance = scores10.Select(val => Math.Pow(val - avgScore10, 2)).Average();
            double stdDev = Math.Round(Math.Sqrt(variance), 2);

            var sortedScores = scores10.OrderBy(v => v).ToList();
            double median = sortedScores.Count % 2 == 1 
                ? Math.Round(sortedScores[sortedScores.Count / 2], 2)
                : Math.Round((sortedScores[(sortedScores.Count / 2) - 1] + sortedScores[sortedScores.Count / 2]) / 2.0, 2);

            int countA = scores10.Count(s => s >= 8.5);
            int countB = scores10.Count(s => s >= 7.0 && s < 8.5);
            int countC = scores10.Count(s => s >= 5.5 && s < 7.0);
            int countD = scores10.Count(s => s >= 4.0 && s < 5.5);
            int countF = scores10.Count(s => s < 4.0);

            double passRate = Math.Round(((double)(countA + countB + countC + countD) / totalSubmissions) * 100.0, 1);

            var classSummary = new
            {
                TotalSubmissions = totalSubmissions,
                MaxPossibleScore = maxScore,
                AverageScore10 = avgScore10,
                MedianScore10 = median,
                HighestScore10 = Math.Round(scores10.Max(), 2),
                LowestScore10 = Math.Round(scores10.Min(), 2),
                StandardDeviation = stdDev,
                PassRatePercent = passRate,
                FailRatePercent = Math.Round(100.0 - passRate, 1),
                KelleyGroupSize = groupSize,
                GradeCounts = new Dictionary<string, int>
                {
                    { "A", countA },
                    { "B", countB },
                    { "C", countC },
                    { "D", countD },
                    { "F", countF }
                }
            };

            return Ok(new
            {
                ExamId = exam.Id,
                ExamTitle = exam.Title,
                TotalQuestions = questions.Count,
                ClassSummary = classSummary,
                Questions = analyzedQuestions
            });
        }

        // ==========================================
        // NHÓM 3: QUẢN TRỊ DANH SÁCH LỚP TÍN CHỈ THEO MSSV (WHITELIST & ENROLLMENT)
        // ==========================================
        [HttpGet("{id}/whitelist")]
        [Authorize(Roles = "Teacher,Admin")]
        public async Task<IActionResult> GetWhitelist(int id)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
            if (!int.TryParse(userIdStr, out int userId)) return Unauthorized();

            var exam = await _context.Exams.FirstOrDefaultAsync(e =>
                e.Id == id &&
                (role == "Admin" || e.CreatedById == userId || (e.CourseClass != null && e.CourseClass.TeacherId == userId)));
            if (exam == null) return NotFound(new { Message = "Kỳ thi không tồn tại hoặc bạn không có quyền xem." });

            var whitelist = await _context.ExamWhitelists
                .Where(w => w.ExamId == id)
                .OrderBy(w => w.StudentCode)
                .ToListAsync();

            var sessions = await _context.ExamSessions
                .Where(s => s.ExamId == id)
                .Include(s => s.User)
                .ToListAsync();

            var maxScore = await _context.Questions.Where(q => q.ExamId == id).SumAsync(q => q.Points);
            if (maxScore <= 0) maxScore = 10;

            var result = whitelist.Select(w =>
            {
                var session = sessions.FirstOrDefault(s => 
                    s.User != null && 
                    (s.User.Username.ToLower() == w.StudentCode.ToLower() || 
                     s.User.FullName.ToLower() == w.FullName.ToLower()));

                string status = "Absent"; // Vắng thi
                double? score10 = null;
                string? letterGrade = null;
                double? gpa4 = null;

                if (session != null)
                {
                    status = session.Status;
                    if (session.Status == "Submitted")
                    {
                        score10 = Math.Round(((double)session.TotalScore / maxScore) * 10.0, 2);
                        letterGrade = score10 >= 8.5 ? "A" : score10 >= 7.0 ? "B" : score10 >= 5.5 ? "C" : score10 >= 4.0 ? "D" : "F";
                        gpa4 = score10 >= 8.5 ? 4.0 : score10 >= 7.0 ? 3.0 : score10 >= 5.5 ? 2.0 : score10 >= 4.0 ? 1.0 : 0.0;
                    }
                }

                return new
                {
                    w.Id,
                    w.ExamId,
                    w.StudentCode,
                    w.FullName,
                    w.ClassRoom,
                    w.Notes,
                    w.CreatedAt,
                    Status = status,
                    SessionId = session?.Id,
                    TotalScore = session?.TotalScore,
                    Score10 = score10,
                    LetterGrade = letterGrade,
                    Gpa4 = gpa4,
                    CheckinSnapshotUrl = session?.CheckinSnapshotUrl
                };
            }).ToList();

            var stats = new
            {
                TotalWhitelisted = whitelist.Count,
                PresentCount = result.Count(r => r.Status == "Submitted" || r.Status == "InProgress"),
                SubmittedCount = result.Count(r => r.Status == "Submitted"),
                InProgressCount = result.Count(r => r.Status == "InProgress"),
                BannedCount = result.Count(r => r.Status == "Banned"),
                AbsentCount = result.Count(r => r.Status == "Absent"),
                AttendanceRate = whitelist.Any() ? Math.Round((double)result.Count(r => r.Status != "Absent") / whitelist.Count * 100.0, 1) : 0
            };

            return Ok(new
            {
                ExamId = exam.Id,
                ExamTitle = exam.Title,
                RequireWhitelist = exam.RequireWhitelist,
                Stats = stats,
                Students = result
            });
        }

        [HttpPost("{id}/whitelist/import")]
        [Authorize(Roles = "Teacher,Admin")]
        public async Task<IActionResult> ImportWhitelist(int id, [FromBody] ImportWhitelistDto dto)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
            if (!int.TryParse(userIdStr, out int userId)) return Unauthorized();

            var exam = await _context.Exams.FirstOrDefaultAsync(e =>
                e.Id == id &&
                (role == "Admin" || e.CreatedById == userId || (e.CourseClass != null && e.CourseClass.TeacherId == userId)));
            if (exam == null) return NotFound(new { Message = "Kỳ thi không tồn tại hoặc bạn không có quyền chỉnh sửa." });

            if (dto.Students == null || !dto.Students.Any())
                return BadRequest(new { Message = "Danh sách sinh viên không được để trống!" });

            int addedCount = 0;
            int updatedCount = 0;

            foreach (var item in dto.Students)
            {
                if (string.IsNullOrWhiteSpace(item.StudentCode) || string.IsNullOrWhiteSpace(item.FullName))
                    continue;

                var cleanCode = item.StudentCode.Trim();
                var cleanName = item.FullName.Trim();
                var cleanClass = item.ClassRoom?.Trim();

                var existing = await _context.ExamWhitelists.FirstOrDefaultAsync(w => w.ExamId == id && w.StudentCode.ToLower() == cleanCode.ToLower());
                if (existing != null)
                {
                    existing.FullName = cleanName;
                    existing.ClassRoom = cleanClass;
                    existing.Notes = item.Notes?.Trim();
                    updatedCount++;
                }
                else
                {
                    _context.ExamWhitelists.Add(new ExamWhitelist
                    {
                        ExamId = id,
                        StudentCode = cleanCode,
                        FullName = cleanName,
                        ClassRoom = cleanClass,
                        Notes = item.Notes?.Trim()
                    });
                    addedCount++;
                }
            }

            await _context.SaveChangesAsync();

            return Ok(new
            {
                Message = $"Đã nhập danh sách thành công! Thêm mới: {addedCount}, Cập nhật: {updatedCount}",
                AddedCount = addedCount,
                UpdatedCount = updatedCount
            });
        }

        [HttpPost("{id}/whitelist/toggle")]
        [Authorize(Roles = "Teacher,Admin")]
        public async Task<IActionResult> ToggleWhitelistMode(int id)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
            if (!int.TryParse(userIdStr, out int userId)) return Unauthorized();

            var exam = await _context.Exams.FirstOrDefaultAsync(e =>
                e.Id == id &&
                (role == "Admin" || e.CreatedById == userId || (e.CourseClass != null && e.CourseClass.TeacherId == userId)));
            if (exam == null) return NotFound(new { Message = "Kỳ thi không tồn tại hoặc bạn không có quyền chỉnh sửa." });

            exam.RequireWhitelist = !exam.RequireWhitelist;
            await _context.SaveChangesAsync();

            return Ok(new
            {
                Message = exam.RequireWhitelist 
                    ? "Đã BẬT chế độ khóa phòng theo danh sách lớp tín chỉ! Chỉ sinh viên có trong danh sách mới được vào thi." 
                    : "Đã TẮT chế độ khóa phòng. Mọi thí sinh có mã PIN đều có thể vào thi tự do.",
                RequireWhitelist = exam.RequireWhitelist
            });
        }

        [HttpDelete("{id}/whitelist/{studentId}")]
        [Authorize(Roles = "Teacher,Admin")]
        public async Task<IActionResult> RemoveFromWhitelist(int id, int studentId)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
            if (!int.TryParse(userIdStr, out int userId)) return Unauthorized();

            var exam = await _context.Exams.FirstOrDefaultAsync(e =>
                e.Id == id &&
                (role == "Admin" || e.CreatedById == userId || (e.CourseClass != null && e.CourseClass.TeacherId == userId)));
            if (exam == null) return NotFound(new { Message = "Kỳ thi không tồn tại hoặc bạn không có quyền chỉnh sửa." });

            var item = await _context.ExamWhitelists.FirstOrDefaultAsync(w => w.Id == studentId && w.ExamId == id);
            if (item == null) return NotFound(new { Message = "Không tìm thấy sinh viên trong danh sách." });

            _context.ExamWhitelists.Remove(item);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Đã xóa sinh viên khỏi danh sách lớp thành công." });
        }

        [HttpDelete("{id}/whitelist/clear")]
        [Authorize(Roles = "Teacher,Admin")]
        public async Task<IActionResult> ClearWhitelist(int id)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
            if (!int.TryParse(userIdStr, out int userId)) return Unauthorized();

            var exam = await _context.Exams.FirstOrDefaultAsync(e =>
                e.Id == id &&
                (role == "Admin" || e.CreatedById == userId || (e.CourseClass != null && e.CourseClass.TeacherId == userId)));
            if (exam == null) return NotFound(new { Message = "Kỳ thi không tồn tại hoặc bạn không có quyền chỉnh sửa." });

            var list = await _context.ExamWhitelists.Where(w => w.ExamId == id).ToListAsync();
            _context.ExamWhitelists.RemoveRange(list);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Đã dọn dẹp toàn bộ danh sách sinh viên của ca thi này." });
        }
    }
}
