using System.ComponentModel.DataAnnotations;

namespace ProctoringApp.API.Models
{
    public class ExamSession
    {
        [Key]
        public int Id { get; set; }
        
        public int ExamId { get; set; }
        public Exam? Exam { get; set; }
        
        public int UserId { get; set; }
        public User? User { get; set; }
        
        public DateTime StartTime { get; set; }
        
        public DateTime? SubmitTime { get; set; }
        
        public float TotalScore { get; set; } = 0;
        
        [MaxLength(20)]
        public string Status { get; set; } = "InProgress"; // InProgress, Submitted, Banned
        
        [MaxLength(255)]
        public string? CheckinSnapshotUrl { get; set; }

        public bool IsReviewed { get; set; } = false;

        public int PenaltyPercent { get; set; } = 0;

        public int ExtraMinutes { get; set; } = 0;

        public DateTime? PrivacyConsentAtUtc { get; set; }
        
        public ICollection<CheatingLog> CheatingLogs { get; set; } = new List<CheatingLog>();
        
        public ICollection<StudentAnswer> StudentAnswers { get; set; } = new List<StudentAnswer>();
    }
}
