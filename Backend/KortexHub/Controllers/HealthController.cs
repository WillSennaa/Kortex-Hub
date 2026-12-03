using KortexHub.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KortexHub.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    private readonly KortexDbContext _context;

    public HealthController(KortexDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        var podeConectarBanco = await _context.Database.CanConnectAsync(cancellationToken);

        if (!podeConectarBanco)
        {
            return StatusCode(StatusCodes.Status503ServiceUnavailable, new
            {
                status = "degraded",
                database = "unreachable"
            });
        }

        return Ok(new
        {
            status = "healthy",
            database = "connected"
        });
    }
}