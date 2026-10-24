using System.ComponentModel.DataAnnotations;

namespace ProctoringApp.API.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        
        [Required, MaxLength(50)]
        public string Username { get; set; } = string.Empty;
        
        [Required]
        public string PasswordHash { get; set; } = string.Empty;
        
        [Required, MaxLength(100)]
        public string FullName { get; set; } = string.Empty;
        
        [Required, MaxLength(20)]
        public string Role { get; set; } = "Student"; // Admin, Teacher, Student
        
        public bool IsActive { get; set; } = true;

        [MaxLength(255)]
        public string? AvatarUrl { get; set; }
    }
}
