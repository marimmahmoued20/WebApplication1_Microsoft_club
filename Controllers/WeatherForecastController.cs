using Microsoft.AspNetCore.Mvc;

namespace WebApplication1_Microsoft_club.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public WeatherForecastController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpGet("club")]
        public string GetClubName()
        {
            return _configuration["ClubName"] ?? "Unknown Club";
        }

        private static readonly string[] Summaries =
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild",
            "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        [HttpGet]
        public IEnumerable<WeatherForecast> Get()
        {
            return Enumerable.Range(1, 5).Select(index =>
                new WeatherForecast
                (
                    DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                    Random.Shared.Next(-20, 55),
                    Summaries[Random.Shared.Next(Summaries.Length)]
                ))
                .ToArray();
        }
    }

    public record WeatherForecast(
        DateOnly Date,
        int TemperatureC,
        string? Summary)
    {
        public int TemperatureF =>
            32 + (int)(TemperatureC / 0.5556);
    }
}