namespace WeatherApp.API.Models
{

    public record RegisterDto(string Username, string Password);

    public record LoginDto(string Username, string Password);

    public record AuthResponseDto(string Token, string Username);
    public record FavoriteCityDto(string CityName);
    public record SearchHistoryDto(string CityName);
    public record GoogleAuthDto(string Code);
    public record UpdateUserDto(List<string> FavoriteCities, List<string> SearchHistory);

}
