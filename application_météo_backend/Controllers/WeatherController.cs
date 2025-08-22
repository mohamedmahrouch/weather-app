using Microsoft.AspNetCore.Mvc;
using WeatherApp.API.Services;

namespace WeatherApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")] 
    public class WeatherController : ControllerBase
    {
        private readonly WeatherService _weatherService;

        public WeatherController(WeatherService weatherService)
        {
            _weatherService = weatherService;
        }


        [HttpGet("{city}")]
        public async Task<IActionResult> GetWeather(string city)
        {
            var weatherData = await _weatherService.GetWeatherForCityAsync(city);
            Console.WriteLine($"[WeatherController] Endpoint GetWeather a été appelé.");
            if (weatherData == null)
            {
                return NotFound($"Weather data for city '{city}' not foundmed.");
            }

            return Ok(weatherData);
        }
    }
}