using System.ComponentModel.DataAnnotations;

namespace ProctoringApp.API.Models
{
    public class ExamEnrollment
    {
        [Key]
        public int Id { get; set; }
        
        public int UserId { get; set; }
        public User? User { get; set; }
        
        public int ExamId { get; set; }
        public Exam? Exam { get; set; }
        
        public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;
    }
}
