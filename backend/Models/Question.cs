using System.ComponentModel.DataAnnotations;

namespace ProctoringApp.API.Models
{
    public class Question
    {
        [Key]
        public int Id { get; set; }
        
        public int ExamId { get; set; }
        public Exam? Exam { get; set; }
        
        [Required]
        public string Content { get; set; } = string.Empty;
        
        // Lưu dạng mảng JSON ví dụ: ["A. Đáp án 1", "B. Đáp án 2"]
        public string OptionsJSON { get; set; } = "[]"; 
        
        [Required, MaxLength(10)]
        public string CorrectAnswer { get; set; } = string.Empty;
        
        public int Points { get; set; } = 1;

        [MaxLength(500)]
        public string? ImageUrl { get; set; }
    }
}
