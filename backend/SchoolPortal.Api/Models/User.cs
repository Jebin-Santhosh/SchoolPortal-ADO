namespace SchoolPortal.Api.Models;

public class User
{
    public int UserId { get; set; }
    public string FullName { get; set; } = "";
    public DateTime DateOfBirth { get; set; }
    public string Designation { get; set; } = "";
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string Status { get; set; } = "";
}