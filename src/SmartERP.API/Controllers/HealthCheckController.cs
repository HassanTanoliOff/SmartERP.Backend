using Application.Responses;
using Infra.DBContext;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SmartERP.API.Controllers;

[AllowAnonymous]
public class HealthCheckController : BaseController
{
    private readonly AppDbContext _context;

    public HealthCheckController(AppDbContext contex)
    {
        _context = contex;
    }

    [HttpGet]
    public async Task<IActionResult> GetHealth()
    {
        var connection = await _context.Database.CanConnectAsync();

        if (!connection)
            return StatusCode(503, new { status = "UnHealthy", database = "Down" });

        return Ok(new { status = "Healthy", database = "Up" });
    }
}
