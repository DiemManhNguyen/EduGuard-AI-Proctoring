using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProctoringApp.API.Data;
using ProctoringApp.API.DTOs.QuestionBank;
using ProctoringApp.API.Models;

namespace ProctoringApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Teacher,Admin")]
    public class QuestionBankController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public QuestionBankController(ApplicationDbContext context)
        {
            _context = context;
        }

        private bool TryGetCaller(out int callerId, out string role)
        {
            role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
            var callerIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(callerIdStr, out callerId);
        }

        private static bool TryNormalizeDifficulty(string? raw, out string normalized)
        {
            switch ((raw ?? string.Empty).Trim().ToLowerInvariant())
            {
                case "easy":
                    normalized = "Easy";
                    return true;
                case "medium":
                    normalized = "Medium";
                    return true;
                case "hard":
                    normalized = "Hard";
                    return true;
                default:
                    normalized = string.Empty;
                    return false;
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] string? subject,
            [FromQuery] string? topic,
            [FromQuery] string? difficulty,
            [FromQuery] string? search)
        {
            if (!TryGetCaller(out var callerId, out var role)) return Unauthorized();

            var baseQuery = _context.QuestionBankItems.AsNoTracking().AsQueryable();
            if (role != "Admin")
            {
                baseQuery = baseQuery.Where(q => q.CreatedById == callerId);
            }

            var subjects = await baseQuery
                .Select(q => q.Subject)
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .Distinct()
                .OrderBy(s => s)
                .ToListAsync();

            var filteredQuery = baseQuery;

            if (!string.IsNullOrWhiteSpace(subject))
            {
                var subLower = subject.Trim().ToLower();
                filteredQuery = filteredQuery.Where(q => q.Subject.ToLower() == subLower);
            }

            if (!string.IsNullOrWhiteSpace(topic))
            {
                var topicLower = topic.Trim().ToLower();
                filteredQuery = filteredQuery.Where(q => q.Topic != null && q.Topic.ToLower().Contains(topicLower));
            }

            if (!string.IsNullOrWhiteSpace(difficulty) &&
                !difficulty.Trim().Equals("All", StringComparison.OrdinalIgnoreCase))
            {
                if (TryNormalizeDifficulty(difficulty, out var normDiff))
                {
                    filteredQuery = filteredQuery.Where(q => q.Difficulty == normDiff);
                }
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var searchLower = search.Trim().ToLower();
                filteredQuery = filteredQuery.Where(q =>
                    q.Content.ToLower().Contains(searchLower) ||
                    q.Subject.ToLower().Contains(searchLower) ||
                    (q.Topic != null && q.Topic.ToLower().Contains(searchLower)));
            }

            var items = await filteredQuery
                .OrderByDescending(q => q.CreatedAt)
                .ThenByDescending(q => q.Id)
                .ToListAsync();

            var stats = new
            {
                total = items.Count,
                easy = items.Count(q => q.Difficulty == "Easy"),
                medium = items.Count(q => q.Difficulty == "Medium"),
                hard = items.Count(q => q.Difficulty == "Hard")
            };

            return Ok(new { items, subjects, stats });
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateQuestionBankItemDto dto)
        {
            if (!TryGetCaller(out var callerId, out _)) return Unauthorized();

            if (string.IsNullOrWhiteSpace(dto.Subject))
                return BadRequest(new { Message = "Môn học không được để trống." });
            if (string.IsNullOrWhiteSpace(dto.Content))
                return BadRequest(new { Message = "Nội dung câu hỏi không được để trống." });
            if (string.IsNullOrWhiteSpace(dto.CorrectAnswer))
                return BadRequest(new { Message = "Đáp án đúng không được để trống." });
            if (!TryNormalizeDifficulty(dto.Difficulty, out var normalizedDifficulty))
                return BadRequest(new { Message = "Mức độ câu hỏi phải là Easy, Medium hoặc Hard." });

            var item = new QuestionBankItem
            {
                CreatedById = callerId,
                Subject = dto.Subject.Trim(),
                Topic = string.IsNullOrWhiteSpace(dto.Topic) ? null : dto.Topic.Trim(),
                Difficulty = normalizedDifficulty,
                Content = dto.Content.Trim(),
                OptionsJSON = string.IsNullOrWhiteSpace(dto.OptionsJSON) ? "[]" : dto.OptionsJSON,
                CorrectAnswer = dto.CorrectAnswer.Trim().ToUpperInvariant(),
                Points = dto.Points > 0 ? dto.Points : 1,
                ImageUrl = string.IsNullOrWhiteSpace(dto.ImageUrl) ? null : dto.ImageUrl.Trim(),
                CreatedAt = DateTime.UtcNow
            };

            _context.QuestionBankItems.Add(item);
            await _context.SaveChangesAsync();
            return Ok(item);
        }

        [HttpPost("bulk")]
        public async Task<IActionResult> BulkCreate([FromBody] BulkCreateQuestionBankDto dto)
        {
            if (!TryGetCaller(out var callerId, out _)) return Unauthorized();

            if (string.IsNullOrWhiteSpace(dto.Subject))
                return BadRequest(new { Message = "Môn học không được để trống." });
            if (dto.Questions == null || dto.Questions.Count == 0)
                return BadRequest(new { Message = "Danh sách câu hỏi không được trống." });
            if (dto.Questions.Count > 500)
                return BadRequest(new { Message = "Tối đa 500 câu hỏi mỗi lần lưu hàng loạt." });
            if (!TryNormalizeDifficulty(dto.Difficulty, out var defaultDifficulty))
                return BadRequest(new { Message = "Mức độ mặc định phải là Easy, Medium hoặc Hard." });

            var defaultSubject = dto.Subject.Trim();
            var defaultTopic = string.IsNullOrWhiteSpace(dto.Topic) ? null : dto.Topic.Trim();
            var now = DateTime.UtcNow;

            var entities = new List<QuestionBankItem>(dto.Questions.Count);
            foreach (var q in dto.Questions)
            {
                if (string.IsNullOrWhiteSpace(q.Content) || string.IsNullOrWhiteSpace(q.CorrectAnswer))
                    return BadRequest(new { Message = "Mỗi câu hỏi phải có nội dung và đáp án đúng." });

                var itemDifficulty = defaultDifficulty;
                if (!string.IsNullOrWhiteSpace(q.Difficulty) &&
                    !TryNormalizeDifficulty(q.Difficulty, out itemDifficulty))
                {
                    return BadRequest(new { Message = "Mức độ câu hỏi phải là Easy, Medium hoặc Hard." });
                }

                entities.Add(new QuestionBankItem
                {
                    CreatedById = callerId,
                    Subject = defaultSubject,
                    Topic = string.IsNullOrWhiteSpace(q.Topic) ? defaultTopic : q.Topic.Trim(),
                    Difficulty = itemDifficulty,
                    Content = q.Content.Trim(),
                    OptionsJSON = string.IsNullOrWhiteSpace(q.OptionsJSON) ? "[]" : q.OptionsJSON,
                    CorrectAnswer = q.CorrectAnswer.Trim().ToUpperInvariant(),
                    Points = q.Points > 0 ? q.Points : 1,
                    ImageUrl = string.IsNullOrWhiteSpace(q.ImageUrl) ? null : q.ImageUrl.Trim(),
                    CreatedAt = now
                });
            }

            _context.QuestionBankItems.AddRange(entities);
            await _context.SaveChangesAsync();
            return Ok(new { Count = entities.Count, Items = entities });
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] CreateQuestionBankItemDto dto)
        {
            if (!TryGetCaller(out var callerId, out var role)) return Unauthorized();

            var item = await _context.QuestionBankItems.FindAsync(id);
            if (item == null)
                return NotFound(new { Message = "Không tìm thấy câu hỏi trong ngân hàng." });
            if (role != "Admin" && item.CreatedById != callerId)
                return Forbid();

            if (string.IsNullOrWhiteSpace(dto.Subject))
                return BadRequest(new { Message = "Môn học không được để trống." });
            if (string.IsNullOrWhiteSpace(dto.Content))
                return BadRequest(new { Message = "Nội dung câu hỏi không được để trống." });
            if (string.IsNullOrWhiteSpace(dto.CorrectAnswer))
                return BadRequest(new { Message = "Đáp án đúng không được để trống." });
            if (!TryNormalizeDifficulty(dto.Difficulty, out var normalizedDifficulty))
                return BadRequest(new { Message = "Mức độ câu hỏi phải là Easy, Medium hoặc Hard." });

            item.Subject = dto.Subject.Trim();
            item.Topic = string.IsNullOrWhiteSpace(dto.Topic) ? null : dto.Topic.Trim();
            item.Difficulty = normalizedDifficulty;
            item.Content = dto.Content.Trim();
            item.OptionsJSON = string.IsNullOrWhiteSpace(dto.OptionsJSON) ? "[]" : dto.OptionsJSON;
            item.CorrectAnswer = dto.CorrectAnswer.Trim().ToUpperInvariant();
            item.Points = dto.Points > 0 ? dto.Points : 1;
            item.ImageUrl = string.IsNullOrWhiteSpace(dto.ImageUrl) ? null : dto.ImageUrl.Trim();

            await _context.SaveChangesAsync();
            return Ok(item);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (!TryGetCaller(out var callerId, out var role)) return Unauthorized();

            var item = await _context.QuestionBankItems.FindAsync(id);
            if (item == null)
                return NotFound(new { Message = "Không tìm thấy câu hỏi trong ngân hàng." });
            if (role != "Admin" && item.CreatedById != callerId)
                return Forbid();

            _context.QuestionBankItems.Remove(item);
            await _context.SaveChangesAsync();
            return Ok(new { Message = "Đã xóa câu hỏi khỏi ngân hàng." });
        }

        [HttpPost("generate-matrix")]
        public async Task<IActionResult> GenerateMatrix([FromBody] GenerateMatrixDto dto)
        {
            if (!TryGetCaller(out var callerId, out var role)) return Unauthorized();

            if (dto.EasyCount < 0 || dto.MediumCount < 0 || dto.HardCount < 0)
                return BadRequest(new { Message = "Số lượng câu hỏi mỗi mức độ không được âm." });

            if (dto.EasyCount + dto.MediumCount + dto.HardCount <= 0)
                return BadRequest(new { Message = "Vui lòng chọn ít nhất 1 câu hỏi để sinh đề." });

            var query = _context.QuestionBankItems.AsNoTracking().AsQueryable();
            if (role != "Admin")
            {
                query = query.Where(q => q.CreatedById == callerId);
            }

            if (!string.IsNullOrWhiteSpace(dto.Subject))
            {
                var subLower = dto.Subject.Trim().ToLower();
                query = query.Where(q => q.Subject.ToLower() == subLower);
            }

            if (!string.IsNullOrWhiteSpace(dto.Topic))
            {
                var topicLower = dto.Topic.Trim().ToLower();
                query = query.Where(q => q.Topic != null && q.Topic.ToLower().Contains(topicLower));
            }

            var pool = await query.ToListAsync();
            var easyPool = pool.Where(q => q.Difficulty == "Easy").ToList();
            var mediumPool = pool.Where(q => q.Difficulty == "Medium").ToList();
            var hardPool = pool.Where(q => q.Difficulty == "Hard").ToList();

            var deficits = new List<string>();
            if (easyPool.Count < dto.EasyCount)
                deficits.Add($"Mức Dễ cần {dto.EasyCount} nhưng chỉ có {easyPool.Count}");
            if (mediumPool.Count < dto.MediumCount)
                deficits.Add($"Mức Trung bình cần {dto.MediumCount} nhưng chỉ có {mediumPool.Count}");
            if (hardPool.Count < dto.HardCount)
                deficits.Add($"Mức Khó cần {dto.HardCount} nhưng chỉ có {hardPool.Count}");

            if (deficits.Count > 0)
            {
                return BadRequest(new
                {
                    Message = "Không đủ câu hỏi trong ngân hàng để sinh đề: " + string.Join("; ", deficits) + "."
                });
            }

            var selected = new List<QuestionBankItem>(dto.EasyCount + dto.MediumCount + dto.HardCount);
            selected.AddRange(SampleWithoutDuplicates(easyPool, dto.EasyCount));
            selected.AddRange(SampleWithoutDuplicates(mediumPool, dto.MediumCount));
            selected.AddRange(SampleWithoutDuplicates(hardPool, dto.HardCount));

            return Ok(new { Questions = selected });
        }

        private static List<QuestionBankItem> SampleWithoutDuplicates(List<QuestionBankItem> source, int count)
        {
            if (count <= 0) return new List<QuestionBankItem>();
            var copy = new List<QuestionBankItem>(source);
            for (int i = 0; i < count; i++)
            {
                int j = Random.Shared.Next(i, copy.Count);
                (copy[i], copy[j]) = (copy[j], copy[i]);
            }
            return copy.GetRange(0, count);
        }
    }
}
