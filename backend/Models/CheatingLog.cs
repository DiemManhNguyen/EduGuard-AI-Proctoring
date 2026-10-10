using System.ComponentModel.DataAnnotations;

namespace ProctoringApp.API.Models
{
    public class CheatingLog
    {
        [Key]
        public int Id { get; set; }
        
        public int ExamSessionId { get; set; }
        public ExamSession? ExamSession { get; set; }
        
        [Required, MaxLength(50)]
        public string CheatingType { get; set; } = string.Empty; 
        
        public string? SnapshotUrl { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
