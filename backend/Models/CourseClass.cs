using System.ComponentModel.DataAnnotations;

namespace ProctoringApp.API.Models
{
    public class CourseClass
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string Code { get; set; } = string.Empty;

        [Required, MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? Semester { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }

        [Required, MaxLength(20)]
        public string JoinCode { get; set; } = string.Empty;

        public int TeacherId { get; set; }
        public User? Teacher { get; set; }

        public bool IsArchived { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<CourseClassMember> Members { get; set; } = new List<CourseClassMember>();
        public ICollection<Exam> Exams { get; set; } = new List<Exam>();
    }
}
