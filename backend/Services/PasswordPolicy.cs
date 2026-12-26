namespace ProctoringApp.API.Services
{
    public static class PasswordPolicy
    {
        public const int MinLength = 8;

        public const string PolicySummary =
            "Mật khẩu phải có tối thiểu 8 ký tự, bao gồm chữ hoa, chữ thường, chữ số, ký tự đặc biệt và không chứa khoảng trắng.";

        public static (bool IsValid, string ErrorMessage) Validate(string? password)
        {
            if (string.IsNullOrEmpty(password))
            {
                return (false, "Vui lòng nhập mật khẩu.");
            }

            if (password.Any(char.IsWhiteSpace))
            {
                return (false, "Mật khẩu không được chứa khoảng trắng.");
            }

            var missing = new List<string>();
            if (password.Length < MinLength)
                missing.Add($"tối thiểu {MinLength} ký tự");
            if (!password.Any(char.IsUpper))
                missing.Add("ít nhất 1 chữ cái viết hoa (A-Z)");
            if (!password.Any(char.IsLower))
                missing.Add("ít nhất 1 chữ cái viết thường (a-z)");
            if (!password.Any(char.IsDigit))
                missing.Add("ít nhất 1 chữ số (0-9)");
            if (!password.Any(c => !char.IsLetterOrDigit(c) && !char.IsWhiteSpace(c)))
                missing.Add("ít nhất 1 ký tự đặc biệt (!@#$%^&*...)");

            if (missing.Count > 0)
            {
                return (false, $"Mật khẩu chưa đạt chuẩn bảo mật: cần {string.Join(", ", missing)}.");
            }

            return (true, string.Empty);
        }
    }
}
