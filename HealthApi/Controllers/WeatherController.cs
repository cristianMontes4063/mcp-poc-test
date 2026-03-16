using Microsoft.AspNetCore.Mvc;

namespace HealthApi.Controllers;

[ApiController]
[Route("[controller]")]
public class WeatherController : ControllerBase
{
    private static readonly Dictionary<string, WeatherInfo> WeatherData = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Madrid"] = new("Madrid", 22, "Soleado", 45),
        ["Barcelona"] = new("Barcelona", 20, "Parcialmente nublado", 55),
        ["Sevilla"] = new("Sevilla", 28, "Soleado", 35),
        ["Valencia"] = new("Valencia", 21, "Nublado", 60),
        ["Bilbao"] = new("Bilbao", 16, "Lluvioso", 80),
        ["México City"] = new("México City", 18, "Parcialmente nublado", 50),
        ["Buenos Aires"] = new("Buenos Aires", 25, "Soleado", 40),
        ["Lima"] = new("Lima", 22, "Nublado", 75),
        ["Bogotá"] = new("Bogotá", 14, "Lluvioso", 85),
        ["Santiago"] = new("Santiago", 20, "Soleado", 45)
    };

    /// <summary>
    /// Obtiene el clima de una ciudad por su nombre
    /// </summary>
    /// <param name="city">Nombre de la ciudad</param>
    /// <returns>Información del clima de la ciudad</returns>
    [HttpGet("{city}")]
    public IActionResult GetWeather(string city)
    {
        if (string.IsNullOrWhiteSpace(city))
        {
            return BadRequest(new { error = "El nombre de la ciudad es requerido" });
        }

        if (WeatherData.TryGetValue(city, out var weather))
        {
            return Ok(new
            {
                city = weather.City,
                temperature = weather.Temperature,
                temperatureUnit = "°C",
                condition = weather.Condition,
                humidity = weather.Humidity,
                humidityUnit = "%",
                timestamp = DateTime.UtcNow.ToString("o")
            });
        }

        return NotFound(new { error = $"Ciudad '{city}' no encontrada", availableCities = WeatherData.Keys.ToList() });
    }

    /// <summary>
    /// Obtiene la lista de ciudades disponibles
    /// </summary>
    /// <returns>Lista de ciudades</returns>
    [HttpGet]
    public IActionResult GetCities()
    {
        return Ok(new
        {
            cities = WeatherData.Keys.ToList(),
            count = WeatherData.Count
        });
    }
}

public record WeatherInfo(string City, int Temperature, string Condition, int Humidity);
