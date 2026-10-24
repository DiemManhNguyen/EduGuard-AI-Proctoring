using System.ComponentModel.DataAnnotations;

namespace ProctoringApp.API.Models
{
    public class ExamWhitelist
    {
        [Key]
        public int Id { get; set; }

        public int ExamId { get; set; }
        public Exam? Exam { get; set; }

        [Required, MaxLength(50)]
        public string StudentCode { get; set; } = string.Empty; // MSSV hoặc Username

        [Required, MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? ClassRoom { get; set; } // Lớp sinh hoạt (vd: D21CQCN01-B)

        [MaxLength(255)]
        public string? Notes { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
