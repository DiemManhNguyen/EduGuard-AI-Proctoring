using System.ComponentModel.DataAnnotations;

namespace ProctoringApp.API.Models
{
    public class CourseClassMember
    {
        [Key]
        public int Id { get; set; }

        public int CourseClassId { get; set; }
        public CourseClass? CourseClass { get; set; }

        public int? UserId { get; set; }
        public User? User { get; set; }

        [Required, MaxLength(50)]
        public string StudentCode { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        public DateTime AddedAt { get; set; } = DateTime.UtcNow;
    }
}
