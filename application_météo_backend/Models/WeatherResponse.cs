using System.Text.Json.Serialization;

namespace WeatherApp.API.Models
{

    public class WeatherResponse
    {
        [JsonPropertyName("name")]
        public string CityName { get; set; } = string.Empty;

        [JsonPropertyName("main")]
        public MainDetails Main { get; set; } = new MainDetails();

        [JsonPropertyName("weather")]
        public List<WeatherDescription> Weather { get; set; } = new List<WeatherDescription>();

        [JsonPropertyName("wind")]
        public WindDetails Wind { get; set; } = new WindDetails();
    }

    public class MainDetails
    {
        [JsonPropertyName("temp")]
        public float Temperature { get; set; }

        [JsonPropertyName("feels_like")]
        public float FeelsLike { get; set; }

        [JsonPropertyName("humidity")]
        public int Humidity { get; set; }
    }

    public class WeatherDescription
    {
        [JsonPropertyName("main")]
        public string Main { get; set; } = string.Empty;

        [JsonPropertyName("description")]
        public string Description { get; set; } = string.Empty;

        [JsonPropertyName("icon")]
        public string Icon { get; set; } = string.Empty;
    }

    public class WindDetails
    {
        [JsonPropertyName("speed")]
        public float Speed { get; set; }
    }
}