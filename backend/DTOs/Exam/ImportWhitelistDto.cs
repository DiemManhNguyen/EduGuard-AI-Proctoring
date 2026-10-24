using System.ComponentModel.DataAnnotations;

namespace ProctoringApp.API.DTOs.Exam
{
    public class ImportWhitelistDto
    {
        public List<WhitelistStudentDto> Students { get; set; } = new();
    }

    public class WhitelistStudentDto
    {
        [Required, MaxLength(50)]
        public string StudentCode { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? ClassRoom { get; set; }

        [MaxLength(255)]
        public string? Notes { get; set; }
    }
}
