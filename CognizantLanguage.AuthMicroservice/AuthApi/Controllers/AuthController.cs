using Application.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace AuthApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController()
    {
    }

    [HttpPost("connect")]
    public IActionResult LogIn()
    {
        return Ok();
    }
}