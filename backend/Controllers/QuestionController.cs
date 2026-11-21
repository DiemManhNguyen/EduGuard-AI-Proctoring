using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProctoringApp.API.Data;
using ProctoringApp.API.DTOs.Question;
using ProctoringApp.API.Models;
using System.Security.Claims;

namespace ProctoringApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Teacher,Admin")] // Phân quyền: Chỉ Giáo viên mới thao tác được câu hỏi
    public class QuestionController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public QuestionController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> AddQuestion(CreateQuestionDto dto)
        {
            var callerIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(callerIdStr, out int callerId)) return Unauthorized();
            var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;

            var exam = await _context.Exams.FindAsync(dto.ExamId);
            if (exam == null) return NotFound(new { Message = "Không tìm thấy kỳ thi." });
            if (role != "Admin" && exam.CreatedById != callerId) return Forbid();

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
                Points = dto.Points
            };

            _context.Questions.Add(question);
            await _context.SaveChangesAsync();
            return Ok(question);
        }
    }
}
