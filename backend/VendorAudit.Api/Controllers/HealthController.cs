using Microsoft.AspNetCore.Mvc;

namespace VendorAudit.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult GetHealth()
    {
        return Ok(new { status = "ok", utc = DateTime.UtcNow });
    }
}
