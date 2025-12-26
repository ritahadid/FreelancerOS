using Microsoft.AspNetCore.Mvc;

namespace FreelancerOS.Api.Controllers;

[ApiController]
[Route("api/health")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get() => Ok(new { status = "ok", service = "FreelancerOS.Api" });
}
