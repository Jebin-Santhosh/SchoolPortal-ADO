using SchoolPortal.Api.Models;

namespace SchoolPortal.Api.Services;

public interface IAuthService
{
    int Register(RegisterRequest r);
    AuthResponse? Login(LoginRequest r);
    bool EnsureAdmin(string? email, string? password);
}