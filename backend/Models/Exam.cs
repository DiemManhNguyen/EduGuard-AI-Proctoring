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
        
        public bool ShuffleQuestions { get; set; } = true;
        public bool ShuffleOptions { get; set; } = true;
        public int LateToleranceMinutes { get; set; } = 15;
        public bool RequireWhitelist { get; set; } = false;
        public bool IsArchived { get; set; } = false;
        public int MaxViolations { get; set; } = 3; // 0 = không tự động thu bài (chỉ ghi nhận), 1..20 = ngưỡng thu bài
        public bool RequireAiProctoring { get; set; } = true;

        public int? CourseClassId { get; set; }
        public CourseClass? CourseClass { get; set; }
        
        public ICollection<Question> Questions { get; set; } = new List<Question>();
        public ICollection<ExamEnrollment> Enrollments { get; set; } = new List<ExamEnrollment>();
        public ICollection<ExamWhitelist> Whitelists { get; set; } = new List<ExamWhitelist>();
    }
}
