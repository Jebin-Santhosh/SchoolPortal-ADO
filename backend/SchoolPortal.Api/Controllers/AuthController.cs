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
        try
        {
            var id = _auth.Register(req);
            var msg = req.Designation == "Teacher"
                ? "Registered. An admin must approve your teacher account before you can sign in."
                : "Registered successfully";
            return Ok(new { userId = id, message = msg });
        }
        catch (ArgumentException e) { return BadRequest(e.Message); }
        catch (InvalidOperationException e) { return Conflict(e.Message); }
    }

    [HttpPost("login")]
    public IActionResult Login(LoginRequest req)
    {
        try
        {
            var res = _auth.Login(req);
            return res == null ? Unauthorized("Invalid email or password") : Ok(res);
        }
        catch (UnauthorizedAccessException e) { return StatusCode(StatusCodes.Status403Forbidden, e.Message); }
    }
}