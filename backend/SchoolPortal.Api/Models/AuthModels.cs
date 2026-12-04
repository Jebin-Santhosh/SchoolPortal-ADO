namespace SchoolPortal.Api.Models;

public class RegisterRequest
{
    public string FullName { get; set; } = "";
    public DateTime DateOfBirth { get; set; }
    public string Designation { get; set; } = "";
    public string Email { get; set; } = "";
    public string Password { get; set; } = "";
}

public class LoginRequest
{
    public string Email { get; set; } = "";
    public string Password { get; set; } = "";
}

public class AuthResponse
{
    public int UserId { get; set; }
    public string FullName { get; set; } = "";
    public string Designation { get; set; } = "";
}

public class AuthTokens
{
    public AuthResponse User { get; set; } = new();
    public string AccessToken { get; set; } = "";
    public DateTime AccessExpiresAt { get; set; }
    public string RefreshToken { get; set; } = "";
    public DateTime RefreshExpiresAt { get; set; }
}

public class RefreshToken
{
    public int UserId { get; set; }
    public string TokenHash { get; set; } = "";
    public DateTime ExpiresAt { get; set; }
    public DateTime? RevokedAt { get; set; }
}