using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProctoringApp.API.Data;
using ProctoringApp.API.Models;
using System.Security.Claims;

namespace ProctoringApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Student")] // Chỉ Thí sinh mới được làm bài
    public class ExamSessionController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ExamSessionController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Bắt đầu làm bài
        [HttpPost("start/{examId}")]
        public async Task<IActionResult> StartExam(int examId)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out int userId)) return Unauthorized();

            var exam = await _context.Exams.FindAsync(examId);
            if (exam == null) return NotFound("Kỳ thi không tồn tại.");

            // Kiểm tra xem đã tạo phiên thi chưa
            var existingSession = await _context.ExamSessions
                .FirstOrDefaultAsync(s => s.ExamId == examId && s.UserId == userId);
            
            if (existingSession != null) return Ok(existingSession);

            var session = new ExamSession
            {
                ExamId = examId,
                UserId = userId,
                StartTime = DateTime.UtcNow,
                Status = "InProgress"
            };

            _context.ExamSessions.Add(session);
            await _context.SaveChangesAsync();
            
            return Ok(session);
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
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var session = await _context.ExamSessions
                .FirstOrDefaultAsync(s => s.ExamId == dto.ExamId && s.UserId == userId && s.Status == "InProgress");
            
            if (session == null) return BadRequest("Phiên thi không hợp lệ hoặc đã nộp trước đó.");

            var questions = await _context.Questions.Where(q => q.ExamId == dto.ExamId).ToListAsync();
            float score = 0;

            foreach (var q in questions)
            {
                // So sánh đáp án thí sinh gửi lên với đáp án đúng trong DB
                if (dto.Answers.TryGetValue(q.Id, out var studentAnswer) && studentAnswer == q.CorrectAnswer)
                {
                    score += q.Points;
                }
            }

            session.TotalScore = score;
            session.SubmitTime = DateTime.UtcNow;
            session.Status = "Submitted";
            
            await _context.SaveChangesAsync();

            return Ok(new { Score = score, Message = "Nộp bài thành công!" });
        }
    }
}
