using System.ComponentModel.DataAnnotations;

namespace VisionLearn.Server.DTOs;

public class RegisterRequestDto
{
    [Required(ErrorMessage = "חובה להזין שם משתמש")]
    [RegularExpression("^[a-zA-Z0-9_]{3,20}$", ErrorMessage = "שם משתמש: 3-20 תווים, אותיות באנגלית, ספרות או _")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "חובה להזין סיסמה")]
    [MinLength(8, ErrorMessage = "הסיסמה צריכה להכיל לפחות 8 תווים")]
    [RegularExpression("^(?=.*[A-Za-z])(?=.*\\d).+$", ErrorMessage = "הסיסמה צריכה להכיל לפחות אות אחת וספרה אחת")]
    public string Password { get; set; } = string.Empty;
}

public class LoginRequestDto
{
    [Required]
    public string Username { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}

public record AuthResponseDto(int UserId, string Username, string Token, DateTime ExpiresAt);
