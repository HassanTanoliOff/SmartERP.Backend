using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using LoginRequest = Application.DTOs.LoginRequest;

namespace SmartERP.API.Controllers;

[AllowAnonymous]
public class AuthController : BaseController
{
    private readonly ITokenGenerator _tokenGenerator;

    public AuthController(ITokenGenerator tokenGenerator)
    {
        _tokenGenerator = tokenGenerator;
    }

    public ActionResult Loging([FromBody] LoginRequest request)
    {
        return Ok();
    }
}
