using Microsoft.AspNetCore.Mvc;
using SchoolPortal.Api.Models;
using SchoolPortal.Api.Services;

namespace SchoolPortal.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _auth;

    public AuthController(IAuthService auth) => _auth = auth;

    [HttpPost("register")]
    public IActionResult Register(RegisterRequest req)
    {
        try { return Ok(new { userId = _auth.Register(req), message = "Registered successfully" }); }
        catch (ArgumentException e) { return BadRequest(e.Message); }
        catch (InvalidOperationException e) { return Conflict(e.Message); }
    }

    [HttpPost("login")]
    public IActionResult Login(LoginRequest req)
    {
        var res = _auth.Login(req);
        return res == null ? Unauthorized("Invalid email or password") : Ok(res);
    }
}