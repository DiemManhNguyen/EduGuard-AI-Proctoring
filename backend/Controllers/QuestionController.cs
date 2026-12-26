using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProctoringApp.API.Data;
using ProctoringApp.API.DTOs.Question;
using ProctoringApp.API.Models;
using ProctoringApp.API.Services;
using System.Security.Claims;

namespace ProctoringApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Teacher,Admin")] // Phân quyền: Chỉ Giáo viên mới thao tác được câu hỏi
    public class QuestionController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IMediaStorageService _storage;

        public QuestionController(ApplicationDbContext context, IMediaStorageService storage)
        {
            _context = context;
            _storage = storage;
        }

        [HttpPost]
        public async Task<IActionResult> AddQuestion(CreateQuestionDto dto)
        {
            var callerIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(callerIdStr, out int callerId)) return Unauthorized();
            var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;

            var exam = await _context.Exams
                .Include(e => e.CourseClass)
                .FirstOrDefaultAsync(e => e.Id == dto.ExamId);
            if (exam == null) return NotFound(new { Message = "Không tìm thấy kỳ thi." });
            if (role != "Admin" && exam.CreatedById != callerId && exam.CourseClass?.TeacherId != callerId) return Forbid();

            if (await _context.ExamSessions.AnyAsync(s => s.ExamId == dto.ExamId))
            {
                return BadRequest(new { Message = "Đề thi đã phát sinh lượt làm bài nên không thể thêm câu hỏi mới." });
            }

            var question = new Question
            {
                ExamId = dto.ExamId,
                Content = dto.Content,
                OptionsJSON = dto.OptionsJSON, // Cần truyền dạng chuỗi JSON: "[\"A. 1\",\"B. 2\"]"
                CorrectAnswer = dto.CorrectAnswer,
                Points = dto.Points,
                ImageUrl = string.IsNullOrWhiteSpace(dto.ImageUrl) ? null : dto.ImageUrl.Trim()
            };

            _context.Questions.Add(question);
            await _context.SaveChangesAsync();
            return Ok(question);
        }

        [HttpPost("bulk")]
        public async Task<IActionResult> AddQuestionsBulk(BulkCreateQuestionsDto dto)
        {
            if (dto.Questions == null || dto.Questions.Count == 0)
                return BadRequest(new { Message = "Danh sách câu hỏi không được trống." });
            if (dto.Questions.Count > 500)
                return BadRequest(new { Message = "Tối đa 500 câu hỏi mỗi lần lưu hàng loạt." });

            var callerIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(callerIdStr, out int callerId)) return Unauthorized();
            var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;

            var exam = await _context.Exams
                .Include(e => e.CourseClass)
                .FirstOrDefaultAsync(e => e.Id == dto.ExamId);
            if (exam == null) return NotFound(new { Message = "Không tìm thấy kỳ thi." });
            if (role != "Admin" && exam.CreatedById != callerId && exam.CourseClass?.TeacherId != callerId) return Forbid();

            if (await _context.ExamSessions.AnyAsync(s => s.ExamId == dto.ExamId))
            {
                return BadRequest(new { Message = "Đề thi đã phát sinh lượt làm bài nên không thể thêm câu hỏi mới." });
            }

            var entities = dto.Questions.Select(item => new Question
            {
                ExamId = dto.ExamId,
                Content = item.Content.Trim(),
                OptionsJSON = item.OptionsJSON,
                CorrectAnswer = item.CorrectAnswer.Trim().ToUpperInvariant(),
                Points = item.Points > 0 ? item.Points : 1,
                ImageUrl = string.IsNullOrWhiteSpace(item.ImageUrl) ? null : item.ImageUrl.Trim()
            }).ToList();

            _context.Questions.AddRange(entities);
            await _context.SaveChangesAsync();
            return Ok(new { Count = entities.Count });
        }

        [HttpPost("upload-image")]
        public async Task<IActionResult> UploadQuestionImage(IFormFile? file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest(new { Message = "Vui lòng chọn tệp hình ảnh hợp lệ." });
            }

            const long maxBytes = 5 * 1024 * 1024;
            if (file.Length > maxBytes)
            {
                return BadRequest(new { Message = "Dung lượng ảnh tối đa là 5MB." });
            }

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            var allowedExts = new HashSet<string> { ".jpg", ".jpeg", ".png", ".webp", ".gif" };
            if (!allowedExts.Contains(ext))
            {
                return BadRequest(new { Message = "Chỉ hỗ trợ định dạng ảnh .jpg, .jpeg, .png, .webp hoặc .gif." });
            }

            var fileName = $"q_{Guid.NewGuid():N}{ext}";
            await using var ms = new MemoryStream();
            await file.CopyToAsync(ms);
            var contentType = string.IsNullOrWhiteSpace(file.ContentType) ? "image/jpeg" : file.ContentType;
            var imageUrl = await _storage.SaveBytesAsync("uploads/questions", fileName, ms.ToArray(), contentType);

            return Ok(new { ImageUrl = imageUrl });
        }
    }
}
