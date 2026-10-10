using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProctoringApp.API.Data;
using ProctoringApp.API.Models;

namespace ProctoringApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CheatingLogController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public CheatingLogController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public class CheatingDto
        {
            public int ExamSessionId { get; set; }
            public string CheatingType { get; set; } = string.Empty;
            public string Base64Image { get; set; } = string.Empty; // Nhận ảnh Base64 từ Vue
        }

        [HttpPost]
        public async Task<IActionResult> LogCheating([FromBody] CheatingDto dto)
        {
            var log = new CheatingLog
            {
                ExamSessionId = dto.ExamSessionId,
                CheatingType = dto.CheatingType,
                CreatedAt = DateTime.UtcNow
            };

            // Lưu ảnh Base64 xuống ổ cứng local
            if (!string.IsNullOrEmpty(dto.Base64Image))
            {
                var base64Data = dto.Base64Image.Split(',').Last();
                var bytes = Convert.FromBase64String(base64Data);
                
                var folderPath = Path.Combine(_env.ContentRootPath, "wwwroot", "snapshots");
                if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);

                var fileName = $"cheat_{dto.ExamSessionId}_{DateTime.Now.Ticks}.jpg";
                var filePath = Path.Combine(folderPath, fileName);
                
                await System.IO.File.WriteAllBytesAsync(filePath, bytes);
                log.SnapshotUrl = $"/snapshots/{fileName}"; // Lưu đường dẫn tương đối vào DB
            }

            _context.CheatingLogs.Add(log);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Đã lưu bằng chứng gian lận", LogId = log.Id });
        }

        // Lấy danh sách bằng chứng gian lận cho Dashboard Giáo viên
        [HttpGet]
        public async Task<IActionResult> GetAllLogs()
        {
            var logs = await _context.CheatingLogs
                .OrderByDescending(l => l.CreatedAt)
                .ToListAsync();
            return Ok(logs);
        }
    }
}
