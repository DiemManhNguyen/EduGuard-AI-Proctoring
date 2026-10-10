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
                // Giáo viên thấy các bài do mình tạo
                var exams = await _context.Exams.Where(e => e.CreatedById == userId).Include(e => e.Questions).ToListAsync();
                return Ok(exams);
            }
            else
            {
                // Học sinh CHỈ thấy những bài đã tham gia (nhập mã PIN)
                var enrolledExamIds = await _context.ExamEnrollments
                    .Where(e => e.UserId == userId)
                    .Select(e => e.ExamId)
                    .ToListAsync();
                    
                var exams = await _context.Exams
                    .Where(e => enrolledExamIds.Contains(e.Id))
                    .Include(e => e.Questions)
                    .ToListAsync();
                return Ok(exams);
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetExam(int id)
        {
            var exam = await _context.Exams.Include(e => e.Questions).FirstOrDefaultAsync(e => e.Id == id);
            if (exam == null) return NotFound();
            return Ok(exam);
        }

        [HttpPost("join")]
        public async Task<IActionResult> JoinExam([FromBody] JoinExamDto dto)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out int userId)) return Unauthorized();

            var exam = await _context.Exams.FirstOrDefaultAsync(e => e.AccessCode == dto.AccessCode);
            if (exam == null) return NotFound(new { Message = "Mã phòng thi không hợp lệ!" });

            var alreadyJoined = await _context.ExamEnrollments.AnyAsync(e => e.ExamId == exam.Id && e.UserId == userId);
            if (!alreadyJoined)
            {
                _context.ExamEnrollments.Add(new ExamEnrollment { ExamId = exam.Id, UserId = userId });
                await _context.SaveChangesAsync();
            }

            return Ok(new { Message = "Đã tham gia phòng thi", ExamId = exam.Id });
        }

        [HttpPost]
        [Authorize(Roles = "Teacher,Admin")]
        public async Task<IActionResult> CreateExam(CreateExamDto dto)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out int userId)) return Unauthorized();

            // Random mã PIN 6 số
            string accessCode = new Random().Next(100000, 999999).ToString();

            var exam = new Exam
            {
                Title = dto.Title,
                Description = dto.Description,
                StartTime = dto.StartTime,
                EndTime = dto.EndTime,
                DurationMinutes = dto.DurationMinutes,
                CreatedById = userId,
                AccessCode = accessCode
            };

            _context.Exams.Add(exam);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetExam), new { id = exam.Id }, exam);
        }
    }
}
