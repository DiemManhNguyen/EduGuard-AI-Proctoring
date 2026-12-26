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
    [Authorize]
    public class CheatingLogController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IMediaStorageService _storage;

        public CheatingLogController(ApplicationDbContext context, IMediaStorageService storage)
        {
            _context = context;
            _storage = storage;
        }

        public class CheatingDto
        {
            public int ExamSessionId { get; set; }
            public string CheatingType { get; set; } = string.Empty;
            public string? Base64Image { get; set; }
            public string? Base64Audio { get; set; }
            public string? EvidenceSource { get; set; } // "Screen" or "Webcam"
            public string? Severity { get; set; } // "Hard" or "Soft"
        }

        [HttpPost]
        public async Task<IActionResult> LogCheating([FromBody] CheatingDto dto)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out int callerId)) return Unauthorized();
            var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;

            var session = await _context.ExamSessions
                .AsNoTracking()
                .Include(s => s.Exam)
                .FirstOrDefaultAsync(s => s.Id == dto.ExamSessionId);

            if (session == null) return NotFound("Phiên thi không tồn tại.");
            if (session.UserId != callerId && role != "Teacher" && role != "Admin") return Forbid();
            if (session.Status != "InProgress")
                return BadRequest(new { Message = "Phiên thi không còn ở trạng thái đang làm bài." });

            var normalizedSeverity = string.Equals(dto.Severity, "Soft", StringComparison.OrdinalIgnoreCase)
                ? "Soft"
                : "Hard";

            var log = new CheatingLog
            {
                ExamSessionId = dto.ExamSessionId,
                CheatingType = dto.CheatingType,
                EvidenceSource = dto.EvidenceSource ?? (dto.CheatingType.Contains("Tab") || dto.CheatingType.Contains("màn hình") ? "Screen" : "Webcam"),
                Severity = normalizedSeverity,
                CreatedAt = DateTime.UtcNow
            };

            // 1. Lưu ảnh chụp bằng chứng (Màn hình hoặc Webcam)
            if (!string.IsNullOrEmpty(dto.Base64Image))
            {
                try
                {
                    var base64Data = dto.Base64Image.Split(',').Last();
                    var bytes = Convert.FromBase64String(base64Data);
                    var fileName = $"cheat_{dto.ExamSessionId}_{DateTime.UtcNow.Ticks}.jpg";
                    log.SnapshotUrl = await _storage.SaveBytesAsync("snapshots", fileName, bytes, "image/jpeg");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[CheatingLog] Lỗi lưu ảnh snapshot: {ex.Message}");
                }
            }

            // 2. Lưu đoạn ghi âm bằng chứng vi phạm âm thanh (ưu tiên chuẩn .wav từ PCM Ring Buffer)
            if (!string.IsNullOrEmpty(dto.Base64Audio))
            {
                try
                {
                    var isWav = dto.Base64Audio.StartsWith("data:audio/wav", StringComparison.OrdinalIgnoreCase);
                    var base64AudioData = dto.Base64Audio.Split(',').Last();
                    var audioBytes = Convert.FromBase64String(base64AudioData);

                    if (audioBytes.Length >= 44)
                    {
                        var ext = isWav ? ".wav" : ".webm";
                        var audioFileName = $"audio_{dto.ExamSessionId}_{DateTime.UtcNow.Ticks}{ext}";
                        var contentType = isWav ? "audio/wav" : "audio/webm";
                        log.AudioUrl = await _storage.SaveBytesAsync("audio_evidence", audioFileName, audioBytes, contentType);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[CheatingLog] Lỗi lưu file âm thanh: {ex.Message}");
                }
            }

            _context.CheatingLogs.Add(log);
            await _context.SaveChangesAsync();

            var totalViolations = await _context.CheatingLogs.CountAsync(cl => cl.ExamSessionId == dto.ExamSessionId);
            var maxViolations = session.Exam?.MaxViolations ?? 3;

            return Ok(new { 
                Message = "Đã lưu bằng chứng gian lận", 
                LogId = log.Id,
                SnapshotUrl = log.SnapshotUrl,
                AudioUrl = log.AudioUrl,
                EvidenceSource = log.EvidenceSource,
                Severity = log.Severity,
                ViolationsCount = totalViolations,
                MaxViolations = maxViolations,
                ThresholdReached = maxViolations > 0 && totalViolations >= maxViolations
            });
        }

        private static bool IsSoftBehavior(string? severity, string? cheatingType)
        {
            if (string.Equals(severity, "Soft", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
            var t = (cheatingType ?? string.Empty).ToLowerInvariant();
            return t.Contains("âm thanh") || t.Contains("tiếng") || t.Contains("quay đầu") || t.Contains("liếc mắt");
        }

        [HttpGet]
        [Authorize(Roles = "Teacher,Admin")]
        public async Task<IActionResult> GetAllLogs()
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out int callerId)) return Unauthorized();
            var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;

            var query = _context.CheatingLogs
                .Include(l => l.ExamSession)
                    .ThenInclude(es => es!.User)
                .Include(l => l.ExamSession)
                    .ThenInclude(es => es!.Exam)
                .AsQueryable();

            if (role != "Admin")
            {
                query = query.Where(l =>
                    l.ExamSession != null &&
                    l.ExamSession.Exam != null &&
                    (l.ExamSession.Exam.CreatedById == callerId ||
                     (l.ExamSession.Exam.CourseClass != null && l.ExamSession.Exam.CourseClass.TeacherId == callerId)));
            }

            // Includes ExamSession -> User and Exam to give frontend rich context
            var rawLogs = await query
                .OrderByDescending(l => l.CreatedAt)
                .Select(l => new {
                    l.Id,
                    l.ExamSessionId,
                    l.CheatingType,
                    l.SnapshotUrl,
                    l.AudioUrl,
                    l.EvidenceSource,
                    l.Severity,
                    l.CreatedAt,
                    StudentName = l.ExamSession != null && l.ExamSession.User != null ? l.ExamSession.User.FullName : "Thí sinh ẩn danh",
                    StudentUsername = l.ExamSession != null && l.ExamSession.User != null ? l.ExamSession.User.Username : "",
                    StudentAvatar = l.ExamSession != null && l.ExamSession.User != null ? l.ExamSession.User.AvatarUrl : null,
                    CheckinSnapshotUrl = l.ExamSession != null ? l.ExamSession.CheckinSnapshotUrl : null,
                    ExamId = l.ExamSession != null ? l.ExamSession.ExamId : 0,
                    ExamTitle = l.ExamSession != null && l.ExamSession.Exam != null ? l.ExamSession.Exam.Title : "Chưa xác định",
                    ExamDurationMinutes = l.ExamSession != null && l.ExamSession.Exam != null ? l.ExamSession.Exam.DurationMinutes : 45,
                    SessionStartTime = l.ExamSession != null ? (DateTime?)l.ExamSession.StartTime : null,
                    SessionSubmitTime = l.ExamSession != null ? l.ExamSession.SubmitTime : null,
                    SessionStatus = l.ExamSession != null ? l.ExamSession.Status : "InProgress",
                    TotalScore = l.ExamSession != null ? l.ExamSession.TotalScore : 0,
                    SessionIsReviewed = l.ExamSession != null && l.ExamSession.IsReviewed,
                    SessionPenaltyPercent = l.ExamSession != null ? l.ExamSession.PenaltyPercent : 0
                })
                .ToListAsync();

            var logs = rawLogs.Select(l => new
            {
                l.Id,
                l.ExamSessionId,
                l.CheatingType,
                l.SnapshotUrl,
                l.AudioUrl,
                l.EvidenceSource,
                Severity = IsSoftBehavior(l.Severity, l.CheatingType) ? "Soft" : "Hard",
                l.CreatedAt,
                l.StudentName,
                l.StudentUsername,
                l.StudentAvatar,
                l.CheckinSnapshotUrl,
                l.ExamId,
                l.ExamTitle,
                l.ExamDurationMinutes,
                l.SessionStartTime,
                l.SessionSubmitTime,
                l.SessionStatus,
                l.TotalScore,
                l.SessionIsReviewed,
                l.SessionPenaltyPercent
            }).ToList();

            return Ok(logs);
        }

        [HttpGet("count")]
        [Authorize(Roles = "Teacher,Admin")]
        public async Task<IActionResult> GetTotalCount()
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out int callerId)) return Unauthorized();
            var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;

            var query = _context.CheatingLogs.AsQueryable();
            if (role != "Admin")
            {
                query = query.Where(l =>
                    l.ExamSession != null &&
                    l.ExamSession.Exam != null &&
                    (l.ExamSession.Exam.CreatedById == callerId ||
                     (l.ExamSession.Exam.CourseClass != null && l.ExamSession.Exam.CourseClass.TeacherId == callerId)));
            }

            var totalCheating = await query.CountAsync();
            return Ok(new { TotalCheating = totalCheating });
        }

        // Endpoint phân tích dòng thời gian và chỉ số rủi ro CRI (Cheating Risk Index) cho từng ca thi
        [HttpGet("session/{sessionId}/timeline")]
        [Authorize(Roles = "Teacher,Admin")]
        public async Task<IActionResult> GetSessionTimeline(int sessionId)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out int callerId)) return Unauthorized();
            var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;

            var session = await _context.ExamSessions
                .Include(s => s.User)
                .Include(s => s.Exam)
                    .ThenInclude(e => e!.CourseClass)
                .Include(s => s.CheatingLogs)
                .FirstOrDefaultAsync(s => s.Id == sessionId);

            if (session == null) return NotFound("Không tìm thấy ca thi yêu cầu.");
            if (role != "Admin" && session.Exam?.CreatedById != callerId && session.Exam?.CourseClass?.TeacherId != callerId) return Forbid();

            var durationMinutes = session.Exam?.DurationMinutes ?? 45;
            var startTime = session.StartTime;
            var submitTime = session.SubmitTime;
            var logs = session.CheatingLogs.OrderBy(l => l.CreatedAt).ToList();

            // Tính điểm rủi ro gian lận (Cheating Risk Index - CRI: 0 - 100%)
            int rawScore = 0;
            int faceCount = 0;
            int tabCount = 0;
            int audioCount = 0;
            int otherHardCount = 0;

            foreach (var log in logs)
            {
                var type = (log.CheatingType ?? "").ToLower();
                var isSoft = IsSoftBehavior(log.Severity, log.CheatingType);

                if (isSoft)
                {
                    rawScore += 5; // Cảnh báo mềm (âm thanh, quay đầu, liếc mắt)
                    audioCount++;
                    continue;
                }

                if (type.Contains("mặt") || type.Contains("face") || type.Contains("người"))
                {
                    rawScore += 25; // Vi phạm khuôn mặt (nguy hiểm cao)
                    faceCount++;
                }
                else if (type.Contains("tab") || type.Contains("màn hình") || type.Contains("cửa sổ"))
                {
                    rawScore += 15; // Rời màn hình / chuyển tab
                    tabCount++;
                }
                else
                {
                    rawScore += 10; // Vi phạm cứng khác (DevTools, Clipboard...)
                    otherHardCount++;
                }
            }

            // Bonus điểm nếu có nhiều vi phạm cứng dồn dập (>= 3 vi phạm trong vòng 5 phút)
            bool hasClusteredViolations = false;
            var hardLogs = logs.Where(l => !IsSoftBehavior(l.Severity, l.CheatingType)).ToList();
            for (int i = 0; i < hardLogs.Count - 2; i++)
            {
                if ((hardLogs[i + 2].CreatedAt - hardLogs[i].CreatedAt).TotalMinutes <= 5.0)
                {
                    hasClusteredViolations = true;
                    rawScore += 15;
                    break;
                }
            }

            int cri = Math.Clamp(rawScore, 0, 100);
            string riskLevel = cri >= 55 ? "High" : (cri >= 25 ? "Medium" : "Low");
            string recommendation = cri >= 55 
                ? "Nguy cơ gian lận rất cao: Phát hiện nhiều vi phạm sinh trắc / chuyển tab dồn dập. Khuyến nghị giám thị kiểm tra ảnh đối soát và lập biên bản kỷ luật."
                : (cri >= 25 
                    ? "Cần lưu ý: Thí sinh có dấu hiệu bất thường gián đoạn trong ca thi. Nên theo dõi và nhắc nhở."
                    : "An toàn: Ca thi diễn ra bình thường, mức độ tuân thủ quy chế tốt.");

            // Xác định khung thời gian của ca thi (Tự động thích ứng thông minh nếu phiên thi bị treo qua nhiều ngày)
            var durationSeconds = durationMinutes * 60.0;
            var timelineStart = startTime;
            var timelineEnd = (submitTime != null && submitTime > startTime) ? submitTime.Value : startTime.AddMinutes(durationMinutes);

            if (logs.Count > 0)
            {
                var logsSpan = (logs.Last().CreatedAt - logs.First().CreatedAt).TotalSeconds;
                var startDiff = (logs.First().CreatedAt - startTime).TotalSeconds;
                
                // Nếu khoảng cách giữa StartTime và log quá lớn (do ca thi thử nghiệm bị treo nhiều ngày)
                if (startDiff > durationSeconds * 2 || startDiff < -60)
                {
                    timelineStart = logs.First().CreatedAt.AddMinutes(-1);
                    timelineEnd = timelineStart.AddSeconds(Math.Max(durationSeconds, logsSpan + 120));
                }
            }
            
            var totalSpanSeconds = Math.Max(60.0, (timelineEnd - timelineStart).TotalSeconds);
            var totalSpanMinutes = Math.Round(totalSpanSeconds / 60.0, 1);

            // Chuẩn hóa danh sách sự kiện theo dòng thời gian (timeline events)
            var timelineEvents = logs.Select(l =>
            {
                var relSeconds = Math.Max(0, (l.CreatedAt - timelineStart).TotalSeconds);
                var relMinutes = Math.Round(relSeconds / 60.0, 1);
                var progressPercent = Math.Clamp(Math.Round((relSeconds / totalSpanSeconds) * 100, 1), 0, 100);
                
                var type = (l.CheatingType ?? "").ToLower();
                var isSoft = IsSoftBehavior(l.Severity, l.CheatingType);
                string severity = isSoft
                    ? "info"
                    : ((type.Contains("mặt") || type.Contains("face") || type.Contains("người"))
                        ? "critical"
                        : ((type.Contains("tab") || type.Contains("màn hình") || type.Contains("cửa sổ")) ? "warning" : "critical"));

                return new
                {
                    l.Id,
                    l.CheatingType,
                    l.SnapshotUrl,
                    l.AudioUrl,
                    l.EvidenceSource,
                    LogSeverity = isSoft ? "Soft" : "Hard",
                    l.CreatedAt,
                    RelativeSeconds = (int)relSeconds,
                    RelativeMinutes = relMinutes,
                    ProgressPercent = progressPercent,
                    Severity = severity
                };
            }).ToList();

            // Tạo các khối nhiệt Heatmap (chia ca thi thành 12 phân đoạn thời gian)
            int binCount = 12;
            var heatmapBins = new List<object>();
            double binDurationSeconds = totalSpanSeconds / binCount;

            for (int i = 0; i < binCount; i++)
            {
                double binStartSec = i * binDurationSeconds;
                double binEndSec = (i + 1) * binDurationSeconds;
                var count = timelineEvents.Count(e => e.RelativeSeconds >= binStartSec && e.RelativeSeconds < binEndSec);
                
                string intensity = "none";
                if (count >= 3) intensity = "high";
                else if (count >= 1) intensity = "medium";

                heatmapBins.Add(new
                {
                    BinIndex = i,
                    StartMinute = Math.Round(binStartSec / 60.0, 1),
                    EndMinute = Math.Round(binEndSec / 60.0, 1),
                    Count = count,
                    Intensity = intensity
                });
            }

            return Ok(new
            {
                SessionId = session.Id,
                Student = new
                {
                    FullName = session.User?.FullName ?? "Thí sinh ẩn danh",
                    Username = session.User?.Username ?? "",
                    AvatarUrl = session.User?.AvatarUrl,
                    CheckinSnapshotUrl = session.CheckinSnapshotUrl
                },
                Exam = new
                {
                    Id = session.ExamId,
                    Title = session.Exam?.Title ?? "Bài thi",
                    DurationMinutes = durationMinutes
                },
                Session = new
                {
                    StartTime = startTime,
                    SubmitTime = submitTime,
                    Status = session.Status,
                    TotalScore = session.TotalScore
                },
                CRI = cri,
                RiskLevel = riskLevel,
                Recommendation = recommendation,
                HasClusteredViolations = hasClusteredViolations,
                Stats = new
                {
                    Total = logs.Count,
                    FaceViolations = faceCount,
                    TabViolations = tabCount,
                    OtherHardViolations = otherHardCount,
                    AudioViolations = audioCount,
                    SoftWarnings = audioCount
                },
                TimelineEvents = timelineEvents,
                HeatmapBins = heatmapBins
            });
        }

        // Xóa / Bỏ qua một sự vụ (dành cho giám thị khi xác định đây là cảnh báo nhầm / false positive)
        [HttpDelete("{id}")]
        [Authorize(Roles = "Teacher,Admin")]
        public async Task<IActionResult> DeleteLog(int id)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out int callerId)) return Unauthorized();
            var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;

            var log = await _context.CheatingLogs
                .Include(l => l.ExamSession)
                    .ThenInclude(es => es!.Exam)
                        .ThenInclude(e => e!.CourseClass)
                .FirstOrDefaultAsync(l => l.Id == id);
            if (log == null) return NotFound("Sự vụ vi phạm không tồn tại.");
            if (role != "Admin" && log.ExamSession?.Exam?.CreatedById != callerId && log.ExamSession?.Exam?.CourseClass?.TeacherId != callerId) return Forbid();

            _context.CheatingLogs.Remove(log);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Đã xóa sự vụ vi phạm thành công." });
        }

        public class BulkDismissDto
        {
            public List<int> SessionIds { get; set; } = new();
            public bool OnlySoft { get; set; } = true;
        }

        // Xử lý đồng loạt: Bỏ qua toàn bộ cảnh báo mềm (hoặc toàn bộ log) của nhiều ca thi cùng lúc
        [HttpPost("bulk-dismiss")]
        [Authorize(Roles = "Teacher,Admin")]
        public async Task<IActionResult> BulkDismissLogs([FromBody] BulkDismissDto dto)
        {
            if (dto.SessionIds == null || dto.SessionIds.Count == 0)
                return BadRequest(new { Message = "Vui lòng chọn ít nhất một ca thi." });

            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out int callerId)) return Unauthorized();
            var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;

            var query = _context.CheatingLogs
                .Include(l => l.ExamSession)
                    .ThenInclude(es => es!.Exam)
                .Where(l => dto.SessionIds.Contains(l.ExamSessionId));

            if (role != "Admin")
            {
                query = query.Where(l =>
                    l.ExamSession != null &&
                    l.ExamSession.Exam != null &&
                    (l.ExamSession.Exam.CreatedById == callerId ||
                     (l.ExamSession.Exam.CourseClass != null && l.ExamSession.Exam.CourseClass.TeacherId == callerId)));
            }

            var candidateLogs = await query.ToListAsync();
            var toDelete = dto.OnlySoft
                ? candidateLogs.Where(l => IsSoftBehavior(l.Severity, l.CheatingType)).ToList()
                : candidateLogs;

            if (toDelete.Count == 0)
            {
                return Ok(new { DeletedCount = 0, Message = "Không có bản ghi phù hợp để bỏ qua." });
            }

            _context.CheatingLogs.RemoveRange(toDelete);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                DeletedCount = toDelete.Count,
                Message = $"Đã bỏ qua {toDelete.Count} bản ghi cho {dto.SessionIds.Count} ca thi."
            });
        }
    }
}


