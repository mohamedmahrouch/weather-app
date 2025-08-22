using System.Net.Http.Json; 
using WeatherApp.API.Models;

namespace WeatherApp.API.Services
{
    public class WeatherService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        public WeatherService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
          
            _apiKey = configuration["OpenWeatherMap:ApiKey"] ?? throw new ArgumentNullException("ApiKey not found");
        }

        public async Task<WeatherResponse?> GetWeatherForCityAsync(string city)
        {
            try
            {
            
                var apiUrl = $"https://api.openweathermap.org/data/2.5/weather?q={city}&appid={_apiKey}&units=metric&lang=fr";


                var response = await _httpClient.GetFromJsonAsync<WeatherResponse>(apiUrl);
                return response;
            }
            catch (HttpRequestException ex) 
            {
                Console.WriteLine($"Error fetching weather data: {ex.Message}");
                return null; 
            }
        }

    }
}