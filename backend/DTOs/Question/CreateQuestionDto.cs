using System.ComponentModel.DataAnnotations;

namespace ProctoringApp.API.DTOs.Question
{
    public class CreateQuestionDto
    {
        [Required]
        public int ExamId { get; set; }
        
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

    public class BulkQuestionItemDto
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
    }

    public class BulkCreateQuestionsDto
    {
        [Required]
        public int ExamId { get; set; }

        [Required, MinLength(1)]
        public List<BulkQuestionItemDto> Questions { get; set; } = new();
    }
}
