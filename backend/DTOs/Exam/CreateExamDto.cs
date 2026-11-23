using System.ComponentModel.DataAnnotations;

namespace ProctoringApp.API.DTOs.Exam
{
    public class CreateExamDto
    {
        [Required, MaxLength(255)]
        public string Title { get; set; } = string.Empty;
        
        public string? Description { get; set; }
        
        public DateTime StartTime { get; set; }
        
        public DateTime EndTime { get; set; }
        
        [Required]
        public int DurationMinutes { get; set; }
        
        public bool ShuffleQuestions { get; set; } = true;
        public bool ShuffleOptions { get; set; } = true;
        public int LateToleranceMinutes { get; set; } = 15;
        public bool RequireWhitelist { get; set; } = false;
        public int MaxViolations { get; set; } = 3;
        public bool RequireAiProctoring { get; set; } = true;
        public int? CourseClassId { get; set; }
    }
}
