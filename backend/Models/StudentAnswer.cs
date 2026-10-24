using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProctoringApp.API.Models
{
    public class StudentAnswer
    {
        [Key]
        public int Id { get; set; }

        public int ExamSessionId { get; set; }
        public ExamSession? ExamSession { get; set; }

        public int QuestionId { get; set; }
        public Question? Question { get; set; }

        [MaxLength(10)]
        public string SelectedOption { get; set; } = string.Empty;

        public bool IsCorrect { get; set; }
    }
}
