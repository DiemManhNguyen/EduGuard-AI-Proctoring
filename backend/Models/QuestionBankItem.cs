using System.ComponentModel.DataAnnotations;

namespace ProctoringApp.API.Models
{
    public class QuestionBankItem
    {
        [Key]
        public int Id { get; set; }

        public int CreatedById { get; set; }
        public User? CreatedBy { get; set; }

        [Required, MaxLength(120)]
        public string Subject { get; set; } = string.Empty;

        [MaxLength(150)]
        public string? Topic { get; set; }

        [Required, MaxLength(20)]
        public string Difficulty { get; set; } = "Medium"; // Easy | Medium | Hard

        [Required]
        public string Content { get; set; } = string.Empty;

        [Required]
        public string OptionsJSON { get; set; } = "[]";

        [Required, MaxLength(10)]
        public string CorrectAnswer { get; set; } = string.Empty;

        public int Points { get; set; } = 1;

        [MaxLength(500)]
        public string? ImageUrl { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
