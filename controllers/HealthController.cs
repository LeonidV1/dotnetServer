using Microsoft.AspNetCore.Mvc;

namespace MyExamApp.controllers;

[ApiController]
[Route("health")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Check()
    {
        return Ok(new 
        { 
            status = "Healthy",
            timestamp = DateTime.UtcNow,
            application = "MyExamApp",
            version = "1.0.0"
        });
    }
}