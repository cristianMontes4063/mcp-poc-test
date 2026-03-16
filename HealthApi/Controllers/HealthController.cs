using Microsoft.AspNetCore.Mvc;
using System.Reflection;

namespace HealthApi.Controllers;

[ApiController]
[Route("[controller]")]
public class HealthController : ControllerBase
{
    /// <summary>
    /// Endpoint GET /health que retorna el estado de la API
    /// </summary>
    /// <returns>Estado de la API con status, timestamp y versión</returns>
    [HttpGet]
    public IActionResult Get()
    {
        var version = Assembly.GetExecutingAssembly()
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()
            ?.InformationalVersion ?? "1.0.0";

        var response = new
        {
            status = "healthy",
            timestamp = DateTime.UtcNow.ToString("o"),
            version = version
        };

        return Ok(response);
    }
}
