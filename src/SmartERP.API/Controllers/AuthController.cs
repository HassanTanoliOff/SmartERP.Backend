using Application.DTOs;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SmartERP.API.Controllers;

[AllowAnonymous]
[Route("api/v1/auth")]
public class AuthController : BaseController
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    public async Task<ActionResult<TokenResponse>> Login([FromBody] LoginRequest request)
    {
        var tokens = await _authService.LoginAsync(request);
        return Ok(tokens);
    }

    [HttpPost("refresh")]
    public async Task<ActionResult<TokenResponse>> Refresh([FromBody] RefreshRequest request)
    {
        // A successful action returns data. Any expected failure is handled globally
        // by GlobalExceptionHandler, so this action does not need a try/catch block.
        var tokens = await _authService.RefreshAsync(request);
        return Ok(tokens);
    }
}
