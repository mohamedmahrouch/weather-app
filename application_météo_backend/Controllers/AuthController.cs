using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using WeatherApp.API.Models;
using WeatherApp.API.Services;
using BCrypt.Net;
using System.Text.Json;
namespace WeatherApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UsersService _usersService;
        private readonly IConfiguration _configuration;
        private readonly IHttpClientFactory _httpClientFactory;
        public AuthController(UsersService usersService, IConfiguration configuration, IHttpClientFactory httpClientFactory)
        {
            _usersService = usersService;
            _configuration = configuration;
            _httpClientFactory = httpClientFactory;
        }


        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto registerDto)
        {
    
            var existingUser = await _usersService.GetByUsernameAsync(registerDto.Username);
            if (existingUser != null)
            {
                return BadRequest("Ce nom d'utilisateur est déjà pris.");
            }

       
            string passwordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password);

    
            var newUser = new User
            {
                Username = registerDto.Username,
                PasswordHash = passwordHash
            
            };

            await _usersService.CreateAsync(newUser);

            return Ok(new { message = "Inscription réussie." });
        }


        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto loginDto)
        {
        
            var user = await _usersService.GetByUsernameAsync(loginDto.Username);
            if (user == null)
            {
                return Unauthorized("Identifiants invalides.");
            }

           
            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash);
            if (!isPasswordValid)
            {
                return Unauthorized("Identifiants invalides.");
            }

     
            var token = GenerateJwtToken(user);

            return Ok(new AuthResponseDto(token, user.Username));
        }

        [HttpPost("google-login")]
        public async Task<IActionResult> GoogleLogin([FromBody] GoogleAuthDto googleAuthDto)
        {
            var googleClientId = _configuration["Authentication:Google:ClientId"];
            var googleClientSecret = _configuration["Authentication:Google:ClientSecret"];

            var client = _httpClientFactory.CreateClient();
            var tokenRequestContent = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("code", googleAuthDto.Code),
                new KeyValuePair<string, string>("client_id", googleClientId!),
                new KeyValuePair<string, string>("client_secret", googleClientSecret!),
                new KeyValuePair<string, string>("redirect_uri", "http://localhost:4200"), 
                new KeyValuePair<string, string>("grant_type", "authorization_code")
            });

            var tokenResponse = await client.PostAsync("https://oauth2.googleapis.com/token", tokenRequestContent);
            if (!tokenResponse.IsSuccessStatusCode)
            {
                return BadRequest("Échec de l'échange du code d'autorisation.");
            }

            var tokenContent = await tokenResponse.Content.ReadFromJsonAsync<JsonElement>();
            var accessToken = tokenContent.GetProperty("access_token").GetString();

            var userInfoRequest = new HttpRequestMessage(HttpMethod.Get, "https://www.googleapis.com/oauth2/v2/userinfo");
            userInfoRequest.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);

            var userInfoResponse = await client.SendAsync(userInfoRequest);
            if (!userInfoResponse.IsSuccessStatusCode)
            {
                return BadRequest("Échec de la récupération des informations de l'utilisateur Google.");
            }

            var userInfoContent = await userInfoResponse.Content.ReadFromJsonAsync<JsonElement>();
            var userEmail = userInfoContent.GetProperty("email").GetString();
            var userName = userInfoContent.GetProperty("name").GetString();

            if (userEmail == null || userName == null)
            {
                return BadRequest("Impossible de récupérer l'email ou le nom depuis Google.");
            }
            

            var user = await _usersService.GetByUsernameAsync(userEmail); 
            if (user == null)
            {

                user = new User
                {
                    Username = userEmail, 
                  
                    PasswordHash = "EXT_AUTH_GOOGLE" 
                };
                await _usersService.CreateAsync(user);
            }

     
            var jwtToken = GenerateJwtToken(user);

            return Ok(new AuthResponseDto(jwtToken, user.Username));
        }

        private string GenerateJwtToken(User user)
        {

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id!),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(ClaimTypes.Name, user.Username) 
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expires = DateTime.Now.AddDays(7);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: expires,
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}