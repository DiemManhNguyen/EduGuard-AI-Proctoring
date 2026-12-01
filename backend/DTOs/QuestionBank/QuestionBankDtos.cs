using System.ComponentModel.DataAnnotations;

namespace ProctoringApp.API.DTOs.QuestionBank
{
    public class CreateQuestionBankItemDto
    {
        [Required, MaxLength(120)]
        public string Subject { get; set; } = string.Empty;

        [MaxLength(150)]
        public string? Topic { get; set; }

        [MaxLength(20)]
        public string Difficulty { get; set; } = "Medium";

        [Required]
        public string Content { get; set; } = string.Empty;

        [Required]
        public string OptionsJSON { get; set; } = "[]";

        [Required, MaxLength(10)]
        public string CorrectAnswer { get; set; } = string.Empty;

        public int Points { get; set; } = 1;

        [MaxLength(500)]
        public string? ImageUrl { get; set; }
    }

    public class BulkQuestionBankItemDto
    {
        [Required]
        public string Content { get; set; } = string.Empty;

        [Required]
        public string OptionsJSON { get; set; } = "[]";

        [Required, MaxLength(10)]
        public string CorrectAnswer { get; set; } = string.Empty;

        public int Points { get; set; } = 1;

        [MaxLength(500)]
        public string? ImageUrl { get; set; }

        [MaxLength(150)]
        public string? Topic { get; set; }

        [MaxLength(20)]
        public string? Difficulty { get; set; }
    }

    public class BulkCreateQuestionBankDto
    {
        [Required, MaxLength(120)]
        public string Subject { get; set; } = string.Empty;

        [MaxLength(150)]
        public string? Topic { get; set; }

        [MaxLength(20)]
        public string Difficulty { get; set; } = "Medium";

        [Required, MinLength(1)]
        public List<BulkQuestionBankItemDto> Questions { get; set; } = new();
    }

    public class GenerateMatrixDto
    {
        public string? Subject { get; set; }
        public string? Topic { get; set; }
        public int EasyCount { get; set; }
        public int MediumCount { get; set; }
        public int HardCount { get; set; }
    }
}
