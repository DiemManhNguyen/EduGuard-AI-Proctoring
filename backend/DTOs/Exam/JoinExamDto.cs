using System.ComponentModel.DataAnnotations;

namespace ProctoringApp.API.DTOs.Exam
{
    public class JoinExamDto
    {
        [Required]
        public string AccessCode { get; set; } = string.Empty;
    }
}
