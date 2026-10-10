using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProctoringApp.API.Data;
using ProctoringApp.API.DTOs.Question;
using ProctoringApp.API.Models;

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
            var exam = await _context.Exams.FindAsync(dto.ExamId);
            if (exam == null) return NotFound(new { Message = "Không tìm thấy kỳ thi." });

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
