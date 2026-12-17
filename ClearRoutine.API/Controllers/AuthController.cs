using ClearRoutine.BAL.DTOs;
using ClearRoutine.BAL.Interfaces;
using ClearRoutine.DAL.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ClearRoutine.API.Controllers;
[ApiController]
[Route("[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    
    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> RegisterAsnc(RegisterRequestDto request)
    {
        await _authService.RegisterAsnc(request);
        return Ok();
    }


    [HttpPost("login")]
    public async Task<ActionResult<LoginResponseDto>> LoginAsnc(LoginRequestDto request)
    {
        var response = await _authService.LoginAsync(request);
        return Ok(response);
    }
}