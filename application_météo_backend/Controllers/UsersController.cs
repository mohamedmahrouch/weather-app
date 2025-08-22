using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WeatherApp.API.Models;
using WeatherApp.API.Services;

namespace WeatherApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] 
    public class UsersController : ControllerBase
    {
        private readonly UsersService _usersService;

        public UsersController(UsersService usersService)
        {
            _usersService = usersService;
        }

    
        [HttpPut("me")]
        public async Task<IActionResult> UpdateMe([FromBody] UpdateUserDto updateUserDto)
        {
           
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                return Unauthorized(); 
            }

            var user = await _usersService.GetAsync(userId);
            if (user == null)
            {
                return NotFound("Utilisateur non trouvé.");
            }

         
            user.FavoriteCities = updateUserDto.FavoriteCities;
            user.SearchHistory = updateUserDto.SearchHistory;

           
            await _usersService.UpdateAsync(userId, user);

            return NoContent(); 
        }

        [HttpPost("favorites")]
        public async Task<IActionResult> AddFavorite([FromBody] FavoriteCityDto favoriteDto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var user = await _usersService.GetAsync(userId);
            if (user == null) return NotFound("Utilisateur non trouvé.");

            if (!user.FavoriteCities.Contains(favoriteDto.CityName))
            {
                user.FavoriteCities.Add(favoriteDto.CityName);
                await _usersService.UpdateAsync(userId, user);
            }

            return Ok(user.FavoriteCities);
        }


        [HttpDelete("favorites/{cityName}")]
        public async Task<IActionResult> RemoveFavorite(string cityName)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var user = await _usersService.GetAsync(userId);
            if (user == null) return NotFound("Utilisateur non trouvé.");

            if (user.FavoriteCities.Contains(cityName))
            {
                user.FavoriteCities.Remove(cityName);
                await _usersService.UpdateAsync(userId, user);
            }

            return Ok(user.FavoriteCities);
        }

        [HttpGet("history")]
        public async Task<IActionResult> GetSearchHistory()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var user = await _usersService.GetAsync(userId);
            if (user == null) return NotFound("Utilisateur non trouvé.");

            return Ok(user.SearchHistory);
        }

        [HttpPost("history")]
        public async Task<IActionResult> AddSearchToHistory([FromBody] SearchHistoryDto searchDto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var user = await _usersService.GetAsync(userId);
            if (user == null) return NotFound("Utilisateur non trouvé.");


            var city = searchDto.CityName;

            user.SearchHistory.Remove(city);

            user.SearchHistory.Insert(0, city);

            const int maxHistorySize = 10;
            if (user.SearchHistory.Count > maxHistorySize)
            {
                user.SearchHistory = user.SearchHistory.Take(maxHistorySize).ToList();
            }

            await _usersService.UpdateAsync(userId, user);

            return Ok(user.SearchHistory);
        }
        [HttpPut("{id:length(24)}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(string id, User updatedUser)
        {
            var user = await _usersService.GetAsync(id);

            if (user is null)
            {
                return NotFound();
            }

            updatedUser.Id = user.Id;
            await _usersService.UpdateAsync(id, updatedUser);

            return NoContent();

        }
    }
}