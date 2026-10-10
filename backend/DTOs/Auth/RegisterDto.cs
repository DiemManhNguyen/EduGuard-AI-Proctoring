using System.ComponentModel.DataAnnotations;

namespace ProctoringApp.API.DTOs.Auth
{
    public class RegisterDto
    {
        [Required, MaxLength(50)]
        public string Username { get; set; } = string.Empty;
        
        [Required, MinLength(6)]
        public string Password { get; set; } = string.Empty;
        
        [Required, MaxLength(100)]
        public string FullName { get; set; } = string.Empty;
        
        // Mặc định là Student. Nếu là Teacher thì cần Admin cấp quyền sau (hoặc sửa ở Frontend)
        public string Role { get; set; } = "Student"; 
    }
}
