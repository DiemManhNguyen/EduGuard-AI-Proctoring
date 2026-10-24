using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProctoringApp.API.Data;

namespace ProctoringApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PublicController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PublicController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("stats")]
        public async Task<IActionResult> GetStats()
        {
            var totalTeachers = await _context.Users.CountAsync(u => u.Role == "Teacher");
            var totalStudents = await _context.Users.CountAsync(u => u.Role == "Student");
            var totalExams = await _context.Exams.CountAsync();
            var totalSessions = await _context.ExamSessions.CountAsync();
            var totalCheating = await _context.CheatingLogs.CountAsync();

            return Ok(new
            {
                TotalTeachers = totalTeachers,
                TotalStudents = totalStudents,
                TotalExams = totalExams,
                TotalSessions = totalSessions,
                TotalCheating = totalCheating
            });
        }
    }
}
