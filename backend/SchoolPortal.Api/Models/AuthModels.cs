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
    public string Token { get; set; } = "";
    public int UserId { get; set; }
    public string FullName { get; set; } = "";
    public string Designation { get; set; } = "";
}