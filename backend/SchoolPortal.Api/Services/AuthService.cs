using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using SchoolPortal.Api.Models;
using SchoolPortal.Api.Repositories;

namespace SchoolPortal.Api.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _repo;
    private readonly IConfiguration _cfg;

    public AuthService(IUserRepository repo, IConfiguration cfg)
    {
        _repo = repo;
        _cfg = cfg;
    }

    public int Register(RegisterRequest r)
    {
        Validate(r);
        var em = r.Email.Trim().ToLower();
        if (_repo.GetByEmail(em) != null) throw new InvalidOperationException("Email is already registered");
        return _repo.Add(new User
        {
            FullName = r.FullName.Trim(),
            DateOfBirth = r.DateOfBirth,
            Designation = r.Designation,
            Email = em,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(r.Password),
            Status = r.Designation == "Teacher" ? "Pending" : "Approved"
        });
    }

    public AuthResponse? Login(LoginRequest r)
    {
        if (r == null || string.IsNullOrWhiteSpace(r.Email) || string.IsNullOrWhiteSpace(r.Password)) return null;
        var u = _repo.GetByEmail(r.Email.Trim().ToLower());
        if (u == null || !BCrypt.Net.BCrypt.Verify(r.Password, u.PasswordHash)) return null;
        if (u.Status == "Pending") throw new UnauthorizedAccessException("Your teacher account is awaiting admin approval");
        if (u.Status != "Approved") throw new UnauthorizedAccessException("Your teacher account registration was rejected");
        return new AuthResponse { Token = CreateToken(u), UserId = u.UserId, FullName = u.FullName, Designation = u.Designation };
    }

    public bool EnsureAdmin(string? email, string? password)
    {
        if (_repo.AdminExists()) return false;
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password) || password.Length < 12)
            throw new InvalidOperationException("No admin account exists. Set Admin:Email and Admin:Password (min 12 characters) with 'dotnet user-secrets'.");
        _repo.Add(new User
        {
            FullName = "System Administrator",
            DateOfBirth = new DateTime(1990, 1, 1),
            Designation = "Admin",
            Email = email.Trim().ToLower(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
            Status = "Approved"
        });
        return true;
    }

    private string CreateToken(User u)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_cfg["Jwt:Key"]!));
        var desc = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, u.UserId.ToString()),
                new Claim(ClaimTypes.Name, u.FullName),
                new Claim(ClaimTypes.Email, u.Email),
                new Claim(ClaimTypes.Role, u.Designation)
            }),
            Issuer = _cfg["Jwt:Issuer"],
            Audience = _cfg["Jwt:Audience"],
            Expires = DateTime.UtcNow.AddMinutes(int.Parse(_cfg["Jwt:ExpiryMinutes"]!)),
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        };
        return new JsonWebTokenHandler().CreateToken(desc);
    }

    private static void Validate(RegisterRequest? r)
    {
        if (r == null) throw new ArgumentException("Request body is required");
        if (string.IsNullOrWhiteSpace(r.FullName)) throw new ArgumentException("Name is required");
        if (string.IsNullOrWhiteSpace(r.Email) || !r.Email.Contains('@')) throw new ArgumentException("A valid email is required");
        if (string.IsNullOrEmpty(r.Password) || r.Password.Length < 6) throw new ArgumentException("Password must be at least 6 characters");
        if (r.Designation != "Teacher" && r.Designation != "Student") throw new ArgumentException("Designation must be Teacher or Student");
        if (r.DateOfBirth >= DateTime.Today) throw new ArgumentException("Date of birth must be in the past");
    }
}