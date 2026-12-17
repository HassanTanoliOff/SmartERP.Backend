using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SmartERP.API.Controllers;

[AllowAnonymous]
public class HealthCheckController(IUnitOfWork unitOfWork) : BaseController
{
    [HttpGet]
    public async Task<IActionResult> GetHealth()
    {
        var connection = await unitOfWork.CanConnectAsync();

        if (!connection)
            return StatusCode(503, new { status = "Unhealthy", database = "Down" });

        return Ok(new { status = "Healthy", database = "Up" });
    }
}
