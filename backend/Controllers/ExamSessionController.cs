using System.Collections.Concurrent;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProctoringApp.API.Data;
using ProctoringApp.API.Models;
using ProctoringApp.API.Services;
using System.Security.Claims;

namespace ProctoringApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Người dùng đã xác thực (Học sinh hoặc Giảng viên)
    public class ExamSessionController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IMediaStorageService _storage;

        public sealed record LiveSnapshotState(string? WebcamDataUrl, string? ScreenDataUrl, DateTime UpdatedAtUtc);

        // Lưu thông điệp nhắc nhở trực tiếp từ Giám thị gửi tới từng phiên thi
        public static readonly ConcurrentDictionary<int, string> ProctorWarnings = new();

        // Lưu ảnh thu nhỏ (Webcam + Màn hình) cập nhật định kỳ 15s của các thí sinh đang thi
        public static readonly ConcurrentDictionary<int, LiveSnapshotState> LiveSnapshots = new();

        public ExamSessionController(ApplicationDbContext context, IMediaStorageService storage)
        {
            _context = context;
            _storage = storage;
        }

        // Lấy thông tin phiên thi hiện tại (để khôi phục trạng thái khi F5 hoặc rớt mạng)
        [HttpGet("current/{examId}")]
        public async Task<IActionResult> GetCurrentSession(int examId)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out int userId)) return Unauthorized();

            var session = await _context.ExamSessions
                .Include(s => s.Exam)
                .Include(s => s.StudentAnswers)
                .Include(s => s.CheatingLogs)
                .FirstOrDefaultAsync(s => s.ExamId == examId && s.UserId == userId);

            if (session == null) return Ok(new { HasSession = false });

            int remainingSeconds = ComputeRemainingSeconds(session);

            var savedAnswers = session.StudentAnswers.ToDictionary(sa => sa.QuestionId, sa => sa.SelectedOption);

            ProctorWarnings.TryRemove(session.Id, out var warning);

            return Ok(new
            {
                HasSession = true,
                SessionId = session.Id,
                Status = session.Status,
                RemainingSeconds = remainingSeconds,
                ExtraMinutes = session.ExtraMinutes,
                SavedAnswers = savedAnswers,
                ViolationsCount = session.CheatingLogs.Count,
                ProctorWarning = warning,
                CheckinSnapshotUrl = session.CheckinSnapshotUrl
            });
        }

        private static int ComputeRemainingSeconds(ExamSession session)
        {
            if (session.Exam == null || session.Status != "InProgress") return 0;

            var elapsedSeconds = (int)(DateTime.UtcNow - session.StartTime).TotalSeconds;
            var totalAllowedSeconds = (session.Exam.DurationMinutes + session.ExtraMinutes) * 60;
            var standardRemaining = Math.Max(0, totalAllowedSeconds - elapsedSeconds);

            // Giới hạn thời gian kết thúc theo giờ đóng ca thi của đề thi (+ thời gian được gia hạn)
            var endTimeUtc = DateTime.SpecifyKind(session.Exam.EndTime, DateTimeKind.Utc).AddMinutes(session.ExtraMinutes);
            var secondsUntilExamEnd = Math.Max(0, (int)(endTimeUtc - DateTime.UtcNow).TotalSeconds);
            return Math.Min(standardRemaining, secondsUntilExamEnd);
        }

        // Nhịp tim định kỳ (6s) để nhận nhắc nhở/đình chỉ từ Giám thị tức thì và đồng bộ đồng hồ máy chủ
        [HttpGet("{sessionId}/heartbeat")]
        public async Task<IActionResult> Heartbeat(int sessionId)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out int userId)) return Unauthorized();

            var session = await _context.ExamSessions
                .Include(s => s.Exam)
                .FirstOrDefaultAsync(s => s.Id == sessionId && s.UserId == userId);

            if (session == null) return NotFound(new { Message = "Không tìm thấy phiên thi." });

            int remainingSeconds = ComputeRemainingSeconds(session);

            ProctorWarnings.TryRemove(session.Id, out var proctorWarning);

            return Ok(new
            {
                Status = session.Status,
                IsBanned = session.Status == "Banned",
                ProctorWarning = proctorWarning,
                RemainingSeconds = remainingSeconds,
                ExtraMinutes = session.ExtraMinutes,
                ServerUtcNow = DateTime.UtcNow
            });
        }

        public class StartExamDto
        {
            public string? CheckinSnapshotBase64 { get; set; }
            public bool ConsentAccepted { get; set; } = false;
        }

        // Bắt đầu làm bài & Lưu ảnh chân dung điểm danh đầu vào
        [HttpPost("start/{examId}")]
        public async Task<IActionResult> StartExam(int examId, [FromBody] StartExamDto? dto = null)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out int userId)) return Unauthorized();

            var exam = await _context.Exams.FindAsync(examId);
            if (exam == null) return NotFound("Kỳ thi không tồn tại.");

            var now = DateTime.UtcNow;
            var startTimeUtc = DateTime.SpecifyKind(exam.StartTime, DateTimeKind.Utc);
            var endTimeUtc = DateTime.SpecifyKind(exam.EndTime, DateTimeKind.Utc);

            // 1. Kiểm tra chưa đến giờ mở ca thi
            if (now < startTimeUtc)
            {
                return BadRequest(new 
                { 
                    Message = $"Ca thi chưa bắt đầu. Thời gian mở ca thi: {startTimeUtc.ToLocalTime():HH:mm dd/MM/yyyy}. Vui lòng quay lại đúng giờ!", 
                    Code = "NOT_STARTED", 
                    StartTime = startTimeUtc,
                    ServerTimeUtc = now
                });
            }

            // 2. Kiểm tra ca thi đã kết thúc
            if (now > endTimeUtc)
            {
                return BadRequest(new 
                { 
                    Message = "Ca thi đã kết thúc. Bạn không thể tham gia ca thi này!", 
                    Code = "EXPIRED", 
                    EndTime = endTimeUtc,
                    ServerTimeUtc = now
                });
            }

            // 2.5a. Kiểm tra quyền vào ca thi theo Lớp học phần (nếu kỳ thi gắn với lớp học phần)
            if (exam.CourseClassId.HasValue)
            {
                var classUser = await _context.Users.FindAsync(userId);
                var classUserCodeLower = (classUser?.Username ?? string.Empty).Trim().ToLower();
                var inCourseClass = await _context.CourseClassMembers.AnyAsync(m =>
                    m.CourseClassId == exam.CourseClassId.Value &&
                    (m.UserId == userId || (classUserCodeLower != "" && m.StudentCode.ToLower() == classUserCodeLower)));

                if (!inCourseClass)
                {
                    return BadRequest(new
                    {
                        Message = "Ca thi này chỉ dành riêng cho sinh viên thuộc lớp học phần được gán!",
                        Code = "NOT_IN_CLASS",
                        ServerTimeUtc = now
                    });
                }

                var hasEnrollment = await _context.ExamEnrollments.AnyAsync(ee => ee.ExamId == examId && ee.UserId == userId);
                if (!hasEnrollment)
                {
                    _context.ExamEnrollments.Add(new ExamEnrollment { ExamId = examId, UserId = userId });
                    await _context.SaveChangesAsync();
                }
            }

            // 2.5. Kiểm tra quyền vào phòng thi theo danh sách Whitelist lớp tín chỉ (nếu kỳ thi kích hoạt)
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
                        return BadRequest(new
                        {
                            Message = $"Tài khoản/MSSV ({user.Username} - {user.FullName}) không có trong danh sách được cấp phép dự thi ca thi này. Vui lòng liên hệ Giảng viên hoặc Phòng Khảo thí!",
                            Code = "NOT_IN_WHITELIST",
                            ServerTimeUtc = now
                        });
                    }
                }
            }

            // Kiểm tra xem đã tạo phiên thi chưa
            var existingSession = await _context.ExamSessions
                .FirstOrDefaultAsync(s => s.ExamId == examId && s.UserId == userId);
            
            // 3. Quy chế vào muộn: CHỈ áp dụng khi LateToleranceMinutes > 0 và thí sinh chưa có phiên thi trước đó
            if (existingSession == null && exam.LateToleranceMinutes > 0)
            {
                var lateLimit = startTimeUtc.AddMinutes(exam.LateToleranceMinutes);
                if (now > lateLimit)
                {
                    return BadRequest(new 
                    { 
                        Message = $"Bạn đã đến trễ quá thời gian quy định ({exam.LateToleranceMinutes} phút sau giờ mở đề). Theo quy chế thi, hệ thống đã khóa cổng phòng thi!", 
                        Code = "TOO_LATE", 
                        LateLimit = lateLimit,
                        LateToleranceMinutes = exam.LateToleranceMinutes,
                        ServerTimeUtc = now
                    });
                }
            }
            
            if (existingSession != null)
            {
                if (existingSession.Status == "Submitted") 
                    return BadRequest("Bạn đã hoàn thành và nộp bài cho kỳ thi này.");
                if (existingSession.Status == "Banned") 
                    return BadRequest("Bạn đã bị đình chỉ thi do vi phạm quy chế.");

                if (string.IsNullOrEmpty(existingSession.CheckinSnapshotUrl) && !string.IsNullOrEmpty(dto?.CheckinSnapshotBase64))
                {
                    existingSession.CheckinSnapshotUrl = await SaveCheckinSnapshotAsync(existingSession.Id, dto.CheckinSnapshotBase64);
                    var u = await _context.Users.FindAsync(userId);
                    if (u != null && string.IsNullOrEmpty(u.AvatarUrl))
                    {
                        u.AvatarUrl = existingSession.CheckinSnapshotUrl;
                    }
                    await _context.SaveChangesAsync();
                }

                return Ok(existingSession);
            }

            var session = new ExamSession
            {
                ExamId = examId,
                UserId = userId,
                StartTime = DateTime.UtcNow,
                Status = "InProgress",
                PrivacyConsentAtUtc = dto?.ConsentAccepted == true ? DateTime.UtcNow : null
            };

            _context.ExamSessions.Add(session);
            await _context.SaveChangesAsync();

            if (!string.IsNullOrEmpty(dto?.CheckinSnapshotBase64))
            {
                session.CheckinSnapshotUrl = await SaveCheckinSnapshotAsync(session.Id, dto.CheckinSnapshotBase64);
                var u = await _context.Users.FindAsync(userId);
                if (u != null && string.IsNullOrEmpty(u.AvatarUrl))
                {
                    u.AvatarUrl = session.CheckinSnapshotUrl;
                }
                await _context.SaveChangesAsync();
            }
            
            return Ok(session);
        }

        private async Task<string?> SaveCheckinSnapshotAsync(int sessionId, string? base64Image)
        {
            if (string.IsNullOrWhiteSpace(base64Image)) return null;
            try
            {
                var base64Data = base64Image.Split(',').Last();
                var bytes = Convert.FromBase64String(base64Data);
                var fileName = $"checkin_{sessionId}_{DateTime.UtcNow.Ticks}.jpg";
                return await _storage.SaveBytesAsync("snapshots", fileName, bytes, "image/jpeg");
            }
            catch
            {
                return null;
            }
        }

        // DTO lưu tiến độ làm bài
        public class SaveProgressDto
        {
            public int ExamId { get; set; }
            public Dictionary<int, string> Answers { get; set; } = new();
        }

        // Tự động lưu tiến độ làm bài thời gian thực (Auto-Save)
        [HttpPost("save-progress")]
        public async Task<IActionResult> SaveProgress([FromBody] SaveProgressDto dto)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out int userId)) return Unauthorized();

            var session = await _context.ExamSessions
                .Include(s => s.Exam)
                .Include(s => s.StudentAnswers)
                .FirstOrDefaultAsync(s => s.ExamId == dto.ExamId && s.UserId == userId);

            if (session == null) return BadRequest("Phiên thi không hợp lệ.");
            if (session.Status == "Banned") 
                return BadRequest(new { Message = "Bạn đã bị giám thị đình chỉ thi do vi phạm quy chế.", IsBanned = true });
            if (session.Status != "InProgress")
                return BadRequest("Phiên thi đã kết thúc hoặc không thể lưu.");

            // Kiểm tra hết giờ (cho phép độ trễ mạng 30s + thời gian được gia hạn)
            if (session.Exam != null)
            {
                var elapsedSeconds = (int)(DateTime.UtcNow - session.StartTime).TotalSeconds;
                var maxStandard = ((session.Exam.DurationMinutes + session.ExtraMinutes) * 60) + 30;
                var secondsToExamEnd = (int)(session.Exam.EndTime.AddMinutes(session.ExtraMinutes).AddSeconds(30) - session.StartTime).TotalSeconds;
                var effectiveMaxSeconds = Math.Min(maxStandard, Math.Max(0, secondsToExamEnd));
                if (elapsedSeconds > effectiveMaxSeconds)
                {
                    return BadRequest("Thời gian làm bài đã kết thúc.");
                }
            }

            foreach (var (questionId, option) in dto.Answers)
            {
                var existing = session.StudentAnswers.FirstOrDefault(sa => sa.QuestionId == questionId);
                if (existing != null)
                {
                    existing.SelectedOption = option;
                }
                else
                {
                    session.StudentAnswers.Add(new StudentAnswer
                    {
                        ExamSessionId = session.Id,
                        QuestionId = questionId,
                        SelectedOption = option,
                        IsCorrect = false
                    });
                }
            }

            ProctorWarnings.TryRemove(session.Id, out var proctorWarning);

            await _context.SaveChangesAsync();
            return Ok(new { Message = "Đã lưu tiến độ thành công.", SavedAt = DateTime.UtcNow, ProctorWarning = proctorWarning });
        }

        // DTO nhận bài nộp
        public class SubmitDto 
        { 
            public int ExamId { get; set; } 
            public Dictionary<int, string> Answers { get; set; } = new(); 
        }

        // Nộp bài và chấm điểm tự động
        [HttpPost("submit")]
        public async Task<IActionResult> SubmitExam([FromBody] SubmitDto dto)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out int userId)) return Unauthorized();

            var session = await _context.ExamSessions
                .Include(s => s.Exam)
                .Include(s => s.StudentAnswers)
                .FirstOrDefaultAsync(s => s.ExamId == dto.ExamId && s.UserId == userId && s.Status == "InProgress");
            
            if (session == null) return BadRequest("Phiên thi không hợp lệ hoặc đã nộp trước đó.");

            if (session.Exam != null)
            {
                var elapsedSeconds = (int)(DateTime.UtcNow - session.StartTime).TotalSeconds;
                var maxStandard = ((session.Exam.DurationMinutes + session.ExtraMinutes) * 60) + 60;
                var endTimeUtc = DateTime.SpecifyKind(session.Exam.EndTime, DateTimeKind.Utc).AddMinutes(session.ExtraMinutes).AddSeconds(60);
                if (elapsedSeconds > maxStandard || DateTime.UtcNow > endTimeUtc)
                {
                    return BadRequest("Thời gian làm bài đã kết thúc.");
                }
            }

            var questions = await _context.Questions.Where(q => q.ExamId == dto.ExamId).ToListAsync();
            float score = 0;

            foreach (var q in questions)
            {
                bool isCorrect = false;
                string selectedOption = "";

                if (dto.Answers.TryGetValue(q.Id, out var studentAnswer) && !string.IsNullOrWhiteSpace(studentAnswer))
                {
                    selectedOption = studentAnswer.Trim();
                    if (string.Equals(selectedOption, q.CorrectAnswer?.Trim(), StringComparison.OrdinalIgnoreCase))
                    {
                        score += q.Points;
                        isCorrect = true;
                    }
                }

                var existingAnswer = session.StudentAnswers.FirstOrDefault(sa => sa.QuestionId == q.Id);
                if (existingAnswer != null)
                {
                    existingAnswer.SelectedOption = selectedOption;
                    existingAnswer.IsCorrect = isCorrect;
                }
                else
                {
                    session.StudentAnswers.Add(new StudentAnswer
                    {
                        ExamSessionId = session.Id,
                        QuestionId = q.Id,
                        SelectedOption = selectedOption,
                        IsCorrect = isCorrect
                    });
                }
            }

            session.TotalScore = score;
            session.SubmitTime = DateTime.UtcNow;
            session.Status = "Submitted";
            ProctorWarnings.TryRemove(session.Id, out _);
            LiveSnapshots.TryRemove(session.Id, out _);
            
            await _context.SaveChangesAsync();

            return Ok(new { SessionId = session.Id, Score = score, Message = "Nộp bài thành công!" });
        }

        // Xem kết quả chi tiết (Niêm phong đáp án đúng cho tới khi kết thúc khung giờ thi để chống lộ đề)
        [HttpGet("{sessionId}/result")]
        public async Task<IActionResult> GetResult(int sessionId)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var role = User.FindFirstValue(ClaimTypes.Role);
            if (!int.TryParse(userIdStr, out int userId)) return Unauthorized();

            var session = await _context.ExamSessions
                .Include(s => s.Exam)
                .Include(s => s.StudentAnswers)
                .ThenInclude(sa => sa.Question)
                .FirstOrDefaultAsync(s =>
                    s.Id == sessionId &&
                    (role == "Admin" ||
                     s.UserId == userId ||
                     (role == "Teacher" && s.Exam != null &&
                      (s.Exam.CreatedById == userId || (s.Exam.CourseClass != null && s.Exam.CourseClass.TeacherId == userId)))));

            if (session == null) return NotFound("Không tìm thấy kết quả hoặc không có quyền truy cập.");
            if (session.Status != "Submitted") return BadRequest("Bài thi chưa hoàn thành.");

            var isStaff = role == "Teacher" || role == "Admin";
            var canViewAnswers = isStaff || (session.Exam != null && DateTime.UtcNow >= DateTime.SpecifyKind(session.Exam.EndTime, DateTimeKind.Utc));

            var result = new
            {
                SessionId = session.Id,
                ExamId = session.ExamId,
                ExamTitle = session.Exam?.Title,
                TotalScore = session.TotalScore,
                SubmitTime = session.SubmitTime,
                CanViewAnswers = canViewAnswers,
                AnswersUnlockTime = session.Exam?.EndTime,
                TotalQuestions = session.StudentAnswers.Count,
                CorrectCount = session.StudentAnswers.Count(sa => sa.IsCorrect),
                Details = session.StudentAnswers.Select(sa => new {
                    QuestionId = sa.QuestionId,
                    Content = sa.Question?.Content,
                    OptionsJSON = sa.Question?.OptionsJSON,
                    CorrectAnswer = canViewAnswers ? sa.Question?.CorrectAnswer : null,
                    SelectedOption = sa.SelectedOption,
                    IsCorrect = canViewAnswers ? (bool?)sa.IsCorrect : null,
                    Points = sa.Question?.Points,
                    ImageUrl = sa.Question?.ImageUrl
                })
            };

            return Ok(result);
        }

        // Đặt lại phiên thi (Chỉ Giảng viên phụ trách đề thi hoặc Admin mới có quyền cấp phép thi lại; chặn tuyệt đối Thí sinh tự xóa bài & bằng chứng)
        [HttpPost("reset/{examId}")]
        [Authorize(Roles = "Teacher,Admin")]
        public async Task<IActionResult> ResetExam(int examId, [FromQuery] int? studentId = null)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var callerRole = User.FindFirstValue(ClaimTypes.Role);
            if (!int.TryParse(userIdStr, out int callerId)) return Unauthorized();

            if (!studentId.HasValue || studentId.Value <= 0)
                return BadRequest("Vui lòng chỉ định mã thí sinh (studentId) cần đặt lại phiên thi.");

            var exam = await _context.Exams
                .Include(e => e.CourseClass)
                .FirstOrDefaultAsync(e => e.Id == examId);
            if (exam == null) return NotFound("Đề thi không tồn tại.");

            if (callerRole != "Admin" && exam.CreatedById != callerId && exam.CourseClass?.TeacherId != callerId)
                return Forbid();

            var session = await _context.ExamSessions
                .Include(s => s.StudentAnswers)
                .Include(s => s.CheatingLogs)
                .FirstOrDefaultAsync(s => s.ExamId == examId && s.UserId == studentId.Value);

            if (session == null)
                return NotFound("Không tìm thấy phiên thi của thí sinh này.");

            if (session.StudentAnswers != null && session.StudentAnswers.Any())
            {
                _context.StudentAnswers.RemoveRange(session.StudentAnswers);
            }
            if (session.CheatingLogs != null && session.CheatingLogs.Any())
            {
                _context.CheatingLogs.RemoveRange(session.CheatingLogs);
            }
            ProctorWarnings.TryRemove(session.Id, out _);
            _context.ExamSessions.Remove(session);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Giảng viên đã đặt lại phiên làm bài cho thí sinh thành công." });
        }

        public class WarnDto
        {
            public string Message { get; set; } = string.Empty;
        }

        // Giám thị gửi tin nhắn cảnh cáo trực tiếp tới thí sinh
        [HttpPost("{sessionId}/warn")]
        [Authorize(Roles = "Teacher,Admin")]
        public async Task<IActionResult> WarnStudent(int sessionId, [FromBody] WarnDto dto)
        {
            var callerIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(callerIdStr, out int callerId)) return Unauthorized();
            var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;

            var session = await _context.ExamSessions
                .Include(s => s.User)
                .Include(s => s.Exam)
                    .ThenInclude(e => e!.CourseClass)
                .FirstOrDefaultAsync(s => s.Id == sessionId);
            if (session == null) return NotFound("Phiên thi không tồn tại.");
            if (role != "Admin" && session.Exam?.CreatedById != callerId && session.Exam?.CourseClass?.TeacherId != callerId) return Forbid();

            var cleanMsg = string.IsNullOrWhiteSpace(dto.Message) ? "Vui lòng tập trung nhìn thẳng camera và tuân thủ quy chế thi!" : dto.Message.Trim();
            ProctorWarnings[sessionId] = cleanMsg;

            return Ok(new { Message = $"Đã gửi cảnh cáo tới thí sinh {session.User?.FullName ?? "ẩn danh"}.", Warning = cleanMsg });
        }

        public class ExtendTimeDto
        {
            public int AdditionalMinutes { get; set; }
            public string? Reason { get; set; }
        }

        // Giám thị gia hạn thêm thời gian làm bài cho thí sinh gặp sự cố (rớt mạng, mất điện, lỗi thiết bị)
        [HttpPost("{sessionId}/extend-time")]
        [Authorize(Roles = "Teacher,Admin")]
        public async Task<IActionResult> ExtendTime(int sessionId, [FromBody] ExtendTimeDto dto)
        {
            if (dto.AdditionalMinutes < 1 || dto.AdditionalMinutes > 120)
                return BadRequest(new { Message = "Số phút gia hạn phải từ 1 đến 120 phút." });

            var callerIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(callerIdStr, out int callerId)) return Unauthorized();
            var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;

            var session = await _context.ExamSessions
                .Include(s => s.User)
                .Include(s => s.Exam)
                    .ThenInclude(e => e!.CourseClass)
                .FirstOrDefaultAsync(s => s.Id == sessionId);
            if (session == null) return NotFound(new { Message = "Phiên thi không tồn tại." });
            if (role != "Admin" && session.Exam?.CreatedById != callerId && session.Exam?.CourseClass?.TeacherId != callerId) return Forbid();
            if (session.Status != "InProgress")
                return BadRequest(new { Message = "Chỉ có thể gia hạn thời gian cho thí sinh đang làm bài." });

            session.ExtraMinutes += dto.AdditionalMinutes;
            await _context.SaveChangesAsync();

            var notice = $"Giám thị đã gia hạn thêm {dto.AdditionalMinutes} phút cho bài thi của bạn.";
            ProctorWarnings[sessionId] = notice;

            return Ok(new
            {
                Message = $"Đã gia hạn thêm {dto.AdditionalMinutes} phút cho {session.User?.FullName ?? "thí sinh"} (Tổng cộng: +{session.ExtraMinutes} phút).",
                ExtraMinutes = session.ExtraMinutes,
                RemainingSeconds = ComputeRemainingSeconds(session)
            });
        }

        // Giám thị đình chỉ thi (Khai trừ khỏi phòng thi)
        [HttpPost("{sessionId}/disqualify")]
        [Authorize(Roles = "Teacher,Admin")]
        public async Task<IActionResult> DisqualifyStudent(int sessionId)
        {
            var callerIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(callerIdStr, out int callerId)) return Unauthorized();
            var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;

            var session = await _context.ExamSessions
                .Include(s => s.User)
                .Include(s => s.Exam)
                    .ThenInclude(e => e!.CourseClass)
                .FirstOrDefaultAsync(s => s.Id == sessionId);
            if (session == null) return NotFound("Phiên thi không tồn tại.");
            if (role != "Admin" && session.Exam?.CreatedById != callerId && session.Exam?.CourseClass?.TeacherId != callerId) return Forbid();

            session.Status = "Banned";
            session.TotalScore = 0;
            session.SubmitTime = DateTime.UtcNow;
            ProctorWarnings.TryRemove(session.Id, out _);
            LiveSnapshots.TryRemove(session.Id, out _);
            await _context.SaveChangesAsync();

            return Ok(new { Message = $"Đã đình chỉ bài thi của thí sinh {session.User?.FullName ?? "ẩn danh"}." });
        }

        // Lấy dữ liệu lập Biên bản Sự vụ Vi phạm Thi cử (Chuẩn khảo thí Bộ GD&ĐT)
        [HttpGet("{sessionId}/incident-report")]
        [Authorize(Roles = "Teacher,Admin")]
        public async Task<IActionResult> GetIncidentReport(int sessionId)
        {
            var callerIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(callerIdStr, out int callerId)) return Unauthorized();
            var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;

            var session = await _context.ExamSessions
                .Include(s => s.Exam)
                    .ThenInclude(e => e!.CreatedBy)
                .Include(s => s.Exam)
                    .ThenInclude(e => e!.Questions)
                .Include(s => s.Exam)
                    .ThenInclude(e => e!.CourseClass)
                .Include(s => s.User)
                .Include(s => s.CheatingLogs)
                .FirstOrDefaultAsync(s => s.Id == sessionId);

            if (session == null) return NotFound("Phiên thi không tồn tại.");
            if (role != "Admin" && session.Exam?.CreatedById != callerId && session.Exam?.CourseClass?.TeacherId != callerId) return Forbid();

            var result = new
            {
                SessionId = session.Id,
                ExamId = session.ExamId,
                ExamTitle = session.Exam?.Title,
                ExamDuration = session.Exam?.DurationMinutes,
                AccessCode = session.Exam?.AccessCode,
                TeacherName = session.Exam?.CreatedBy?.FullName ?? "Giám thị Hội đồng thi",
                Student = new
                {
                    Id = session.UserId,
                    FullName = session.User?.FullName,
                    Username = session.User?.Username,
                    AvatarUrl = session.User?.AvatarUrl
                },
                Session = new
                {
                    StartTime = session.StartTime,
                    SubmitTime = session.SubmitTime,
                    Status = session.Status,
                    TotalScore = session.TotalScore,
                    TotalQuestions = session.Exam?.Questions.Count ?? 0,
                    CheckinSnapshotUrl = session.CheckinSnapshotUrl,
                    IsReviewed = session.IsReviewed,
                    PenaltyPercent = session.PenaltyPercent
                },
                Violations = session.CheatingLogs.OrderBy(cl => cl.CreatedAt).Select(cl => new
                {
                    cl.Id,
                    cl.CheatingType,
                    cl.SnapshotUrl,
                    cl.AudioUrl,
                    cl.EvidenceSource,
                    cl.Severity,
                    cl.CreatedAt
                }).ToList()
            };

            return Ok(result);
        }

        public class LiveSnapshotDto
        {
            public string? WebcamBase64 { get; set; }
            public string? ScreenBase64 { get; set; }
        }

        // Thí sinh gửi ảnh thu nhỏ Webcam + Màn hình định kỳ (15s/lần) để Giám thị theo dõi trực tiếp
        [HttpPost("{sessionId}/live-snapshot")]
        public async Task<IActionResult> UploadLiveSnapshot(int sessionId, [FromBody] LiveSnapshotDto dto)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out int userId)) return Unauthorized();

            var session = await _context.ExamSessions
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == sessionId && s.UserId == userId);

            if (session == null) return NotFound("Phiên thi không tồn tại.");
            if (session.Status != "InProgress") return BadRequest("Phiên thi không còn ở trạng thái đang làm bài.");

            static string? SanitizeImageDataUrl(string? raw)
            {
                if (string.IsNullOrWhiteSpace(raw)) return null;
                var trimmed = raw.Trim();
                if (!trimmed.StartsWith("data:image/", StringComparison.OrdinalIgnoreCase)) return null;
                if (trimmed.Length > 250_000) return null;
                return trimmed;
            }

            var webcam = SanitizeImageDataUrl(dto.WebcamBase64);
            var screen = SanitizeImageDataUrl(dto.ScreenBase64);

            LiveSnapshots.AddOrUpdate(
                sessionId,
                _ => new LiveSnapshotState(webcam, screen, DateTime.UtcNow),
                (_, prev) => new LiveSnapshotState(webcam ?? prev.WebcamDataUrl, screen ?? prev.ScreenDataUrl, DateTime.UtcNow)
            );

            return Ok(new { UpdatedAt = DateTime.UtcNow });
        }

        public class BulkSessionActionDto
        {
            public List<int> SessionIds { get; set; } = new();
            public string? Message { get; set; }
        }

        // Gửi nhắc nhở đồng loạt tới nhiều thí sinh đang thi
        [HttpPost("bulk-warn")]
        [Authorize(Roles = "Teacher,Admin")]
        public async Task<IActionResult> BulkWarnStudents([FromBody] BulkSessionActionDto dto)
        {
            if (dto.SessionIds == null || dto.SessionIds.Count == 0)
                return BadRequest(new { Message = "Vui lòng chọn ít nhất một ca thi." });

            var callerIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(callerIdStr, out int callerId)) return Unauthorized();
            var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;

            var query = _context.ExamSessions
                .Include(s => s.Exam)
                .Where(s => dto.SessionIds.Contains(s.Id) && s.Status == "InProgress");

            if (role != "Admin")
            {
                query = query.Where(s =>
                    s.Exam != null &&
                    (s.Exam.CreatedById == callerId ||
                     (s.Exam.CourseClass != null && s.Exam.CourseClass.TeacherId == callerId)));
            }

            var sessions = await query.ToListAsync();
            var cleanMsg = string.IsNullOrWhiteSpace(dto.Message)
                ? "Vui lòng tập trung nhìn thẳng camera và tuân thủ quy chế thi!"
                : dto.Message.Trim();

            foreach (var s in sessions)
            {
                ProctorWarnings[s.Id] = cleanMsg;
            }

            return Ok(new
            {
                AffectedCount = sessions.Count,
                Message = $"Đã gửi nhắc nhở tới {sessions.Count} thí sinh đang thi."
            });
        }

        // Đình chỉ thi đồng loạt nhiều thí sinh đang làm bài
        [HttpPost("bulk-disqualify")]
        [Authorize(Roles = "Teacher,Admin")]
        public async Task<IActionResult> BulkDisqualifyStudents([FromBody] BulkSessionActionDto dto)
        {
            if (dto.SessionIds == null || dto.SessionIds.Count == 0)
                return BadRequest(new { Message = "Vui lòng chọn ít nhất một ca thi." });

            var callerIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(callerIdStr, out int callerId)) return Unauthorized();
            var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;

            var query = _context.ExamSessions
                .Include(s => s.Exam)
                .Where(s => dto.SessionIds.Contains(s.Id) && s.Status == "InProgress");

            if (role != "Admin")
            {
                query = query.Where(s =>
                    s.Exam != null &&
                    (s.Exam.CreatedById == callerId ||
                     (s.Exam.CourseClass != null && s.Exam.CourseClass.TeacherId == callerId)));
            }

            var sessions = await query.ToListAsync();
            foreach (var s in sessions)
            {
                s.Status = "Banned";
                s.TotalScore = 0;
                s.SubmitTime = DateTime.UtcNow;
                ProctorWarnings.TryRemove(s.Id, out _);
                LiveSnapshots.TryRemove(s.Id, out _);
            }

            if (sessions.Count > 0)
            {
                await _context.SaveChangesAsync();
            }

            return Ok(new
            {
                AffectedCount = sessions.Count,
                Message = $"Đã đình chỉ {sessions.Count} thí sinh đang thi."
            });
        }

        // Đánh dấu đã rà soát / bỏ đánh dấu cho một ca thi
        [HttpPost("{sessionId}/toggle-review")]
        [Authorize(Roles = "Teacher,Admin")]
        public async Task<IActionResult> ToggleReviewStatus(int sessionId)
        {
            var callerIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(callerIdStr, out int callerId)) return Unauthorized();
            var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;

            var session = await _context.ExamSessions
                .Include(s => s.Exam)
                    .ThenInclude(e => e!.CourseClass)
                .FirstOrDefaultAsync(s => s.Id == sessionId);
            if (session == null) return NotFound("Phiên thi không tồn tại.");
            if (role != "Admin" && session.Exam?.CreatedById != callerId && session.Exam?.CourseClass?.TeacherId != callerId) return Forbid();

            session.IsReviewed = !session.IsReviewed;
            await _context.SaveChangesAsync();

            return Ok(new
            {
                SessionId = session.Id,
                IsReviewed = session.IsReviewed,
                Message = session.IsReviewed ? "Đã đánh dấu ca thi là đã rà soát." : "Đã bỏ đánh dấu rà soát."
            });
        }

        public class ApplyPenaltyDto
        {
            public int PenaltyPercent { get; set; } // 0, 25, 50
        }

        // Áp dụng trừ % điểm theo quy chế (0%, 25%, 50%) dựa trên điểm gốc bài làm
        [HttpPost("{sessionId}/apply-penalty")]
        [Authorize(Roles = "Teacher,Admin")]
        public async Task<IActionResult> ApplyPenalty(int sessionId, [FromBody] ApplyPenaltyDto dto)
        {
            if (dto.PenaltyPercent != 0 && dto.PenaltyPercent != 25 && dto.PenaltyPercent != 50)
            {
                return BadRequest(new { Message = "Mức trừ điểm hợp lệ là 0%, 25% hoặc 50%." });
            }

            var callerIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(callerIdStr, out int callerId)) return Unauthorized();
            var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;

            var session = await _context.ExamSessions
                .Include(s => s.Exam)
                    .ThenInclude(e => e!.CourseClass)
                .Include(s => s.StudentAnswers)
                    .ThenInclude(sa => sa.Question)
                .FirstOrDefaultAsync(s => s.Id == sessionId);
            if (session == null) return NotFound("Phiên thi không tồn tại.");
            if (role != "Admin" && session.Exam?.CreatedById != callerId && session.Exam?.CourseClass?.TeacherId != callerId) return Forbid();
            if (session.Status != "Submitted")
            {
                return BadRequest(new { Message = "Chỉ có thể áp dụng trừ % điểm sau khi thí sinh đã nộp bài." });
            }

            var rawScore = session.StudentAnswers
                .Where(sa => sa.IsCorrect && sa.Question != null)
                .Sum(sa => sa.Question!.Points);

            session.PenaltyPercent = dto.PenaltyPercent;
            session.TotalScore = (float)Math.Round(rawScore * (100 - dto.PenaltyPercent) / 100.0, 2);
            session.IsReviewed = true;
            await _context.SaveChangesAsync();

            return Ok(new
            {
                SessionId = session.Id,
                PenaltyPercent = session.PenaltyPercent,
                RawScore = rawScore,
                TotalScore = session.TotalScore,
                Message = dto.PenaltyPercent > 0
                    ? $"Đã trừ {dto.PenaltyPercent}% điểm (Điểm sau kỷ luật: {session.TotalScore}đ)."
                    : $"Đã khôi phục điểm gốc ({session.TotalScore}đ)."
            });
        }
    }
}
