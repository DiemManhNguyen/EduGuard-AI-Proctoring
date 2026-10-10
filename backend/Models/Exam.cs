using System.ComponentModel.DataAnnotations;

namespace ProctoringApp.API.Models
{
    public class Exam
    {
        [Key]
        public int Id { get; set; }
        
        [Required, MaxLength(255)]
        public string Title { get; set; } = string.Empty;
        
        public string? Description { get; set; }
        
        public DateTime StartTime { get; set; }
        
        public DateTime EndTime { get; set; }
        
        [Required]
        public int DurationMinutes { get; set; }
        
        public int CreatedById { get; set; }
        public User? CreatedBy { get; set; }
        
        [MaxLength(20)]
        public string AccessCode { get; set; } = string.Empty;
        
        public ICollection<Question> Questions { get; set; } = new List<Question>();
        public ICollection<ExamEnrollment> Enrollments { get; set; } = new List<ExamEnrollment>();
    }
}
