using System.ComponentModel.DataAnnotations;

namespace ProctoringApp.API.DTOs.Auth
{
    public class RegisterDto
    {
        [Required, MaxLength(50)]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập mật khẩu.")]
        public string Password { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        // Chỉ chấp nhận "Student" hoặc "Teacher" (khi có mã mời hợp lệ). Không cho phép tự đăng ký "Admin".
        public string Role { get; set; } = "Student";

        // Mã mời bắt buộc khi đăng ký vai trò Giảng viên / Giám thị
        public string? TeacherInviteCode { get; set; }
    }
}
