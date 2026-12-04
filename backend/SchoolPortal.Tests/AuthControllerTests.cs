using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using SchoolPortal.Api.Controllers;
using SchoolPortal.Api.Models;
using SchoolPortal.Api.Services;

namespace SchoolPortal.Tests;

public class AuthControllerTests
{
    private readonly Mock<IAuthService> _svc = new();

    private AuthController Make(string? cookie = null)
    {
        var ctx = new DefaultHttpContext();
        if (cookie != null) ctx.Request.Headers["Cookie"] = cookie;
        return new AuthController(_svc.Object) { ControllerContext = new ControllerContext { HttpContext = ctx } };
    }

    private static AuthTokens Tokens() => new()
    {
        User = new AuthResponse { UserId = 1, FullName = "Anitha", Designation = "Teacher" },
        AccessToken = "acc",
        AccessExpiresAt = DateTime.UtcNow.AddMinutes(15),
        RefreshToken = "ref",
        RefreshExpiresAt = DateTime.UtcNow.AddDays(7)
    };

    [Fact]
    public void Login_SetsHttpOnlySecureStrictCookies_AndNoTokenInBody()
    {
        _svc.Setup(x => x.Login(It.IsAny<LoginRequest>())).Returns(Tokens());
        var c = Make();

        var res = c.Login(new LoginRequest { Email = "a@b.com", Password = "x" });

        var ok = Assert.IsType<OkObjectResult>(res);
        Assert.IsType<AuthResponse>(ok.Value);
        var sc = c.Response.Headers["Set-Cookie"].ToArray();
        var access = sc.Single(s => s!.StartsWith("access_token=acc"))!;
        var refresh = sc.Single(s => s!.StartsWith("refresh_token=ref"))!;
        foreach (var s in new[] { access, refresh })
        {
            Assert.Contains("httponly", s, StringComparison.OrdinalIgnoreCase);
            Assert.Contains("secure", s, StringComparison.OrdinalIgnoreCase);
            Assert.Contains("samesite=strict", s, StringComparison.OrdinalIgnoreCase);
        }
        Assert.Contains("path=/api", access, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("path=/api/auth", refresh, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Login_PendingTeacher_Returns403()
    {
        _svc.Setup(x => x.Login(It.IsAny<LoginRequest>())).Throws(new UnauthorizedAccessException("awaiting admin approval"));

        var res = Assert.IsType<ObjectResult>(Make().Login(new LoginRequest()));

        Assert.Equal(403, res.StatusCode);
    }

    [Fact]
    public void Refresh_InvalidToken_Returns401_AndClearsCookies()
    {
        _svc.Setup(x => x.Refresh(It.IsAny<string?>())).Returns((AuthTokens?)null);
        var c = Make("refresh_token=bad");

        Assert.IsType<UnauthorizedObjectResult>(c.Refresh());
        var sc = c.Response.Headers["Set-Cookie"].ToArray();
        Assert.Contains(sc, s => s!.StartsWith("access_token=;"));
        Assert.Contains(sc, s => s!.StartsWith("refresh_token=;"));
    }

    [Fact]
    public void Logout_RevokesTheCookieToken_AndReturns204()
    {
        var c = Make("refresh_token=abc");

        Assert.IsType<NoContentResult>(c.Logout());
        _svc.Verify(x => x.Logout("abc"), Times.Once);
    }
}