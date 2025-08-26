using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VersionController : ControllerBase
{
    // GET: api/version
    [HttpGet]
    public IActionResult GetVersion()
    {
        return Ok(new { version = "1.0.0", framework = ".NET 6" });
    }
}

