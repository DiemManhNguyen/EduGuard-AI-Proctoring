using System.ComponentModel.DataAnnotations;

namespace ProctoringApp.API.Models
{
    public class CheatingLog
    {
        [Key]
        public int Id { get; set; }
        
        public int ExamSessionId { get; set; }
        public ExamSession? ExamSession { get; set; }
        
        [Required, MaxLength(100)]
        public string CheatingType { get; set; } = string.Empty; 
        
        public string? SnapshotUrl { get; set; }
        public string? AudioUrl { get; set; }
        
        [MaxLength(20)]
        public string? EvidenceSource { get; set; } // "Screen" or "Webcam"
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
