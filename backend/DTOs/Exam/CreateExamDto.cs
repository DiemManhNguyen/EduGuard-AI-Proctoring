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
    }
}
