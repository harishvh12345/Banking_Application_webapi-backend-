using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Reflection;
using System.Security.Claims;
using System.Text;
using Insurance_webapi.Data;
using Insurance_webapi.Interface;
using Insurance_webapi.Models;

namespace Insurance_webapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _config;
        private readonly IUserRepository _userRepository;
        private readonly IAuthRepository _authRepository;
        private readonly IMemoryCache _cache;
        public AuthController(IConfiguration config, IMemoryCache cache, IUserRepository userRepository, IAuthRepository authRepository)
        {
            _config = config;
            _cache = cache;
            _userRepository = userRepository;
            _authRepository = authRepository;
        }
        // Register a new user
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] UserRegistrationRequest model)
        {
            if (await _userRepository.HasAnyUserAsync(model.Email))
                return BadRequest("User with this email already exists.");

            await _authRepository.RegisterAsync(model);
            return Ok("Registration successful");
        }
        // User Login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] UserLoginRequest model)
        {
            var user = await _userRepository.GetUser(model.Email);
            if (user == null || !BCrypt.Net.BCrypt.Verify(model.Password, user.Password))
                return Unauthorized("Invalid email or password.");
            var token = GenerateJwtToken(user);

            var twoFactorCode = new Random().Next(100000, 999999).ToString();

            var tokenExpiry = DateTime.UtcNow.AddMinutes(5);

            //var UserId = user.Id;
            //var UserRole = user.Role;



            _cache.Set($"TwoFactorCode_{user.Email}", twoFactorCode, TimeSpan.FromMinutes(5));
            // Return the response
            return Ok(new Models.TwoFactorResponse
            {
                Token = token,
                TokenExpiry = DateTime.UtcNow.AddMinutes(5),
                TwoFactorCode = twoFactorCode,
                Uid = user.Id,
                URole = user.Role

            });
        }
        private string GenerateJwtToken(User user)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["JwtSettings:SecretKey"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var claims = new[]
            {
           new System.Security.Claims.Claim(JwtRegisteredClaimNames.Sub, user.Email),
           new System.Security.Claims.Claim("role", user.Role.ToString()),
           new System.Security.Claims.Claim("UserId",user.Id.ToString())
       };
            var token = new JwtSecurityToken(
                _config["JwtSettings:Issuer"],
                _config["JwtSettings:Audience"],
                claims,
                expires: DateTime.UtcNow.AddMinutes(Convert.ToDouble(_config["JwtSettings:TokenExpiryInMinutes"])),
                signingCredentials: creds
            );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        [HttpPost("validate-two-factor")]
        public IActionResult ValidateTwoFactorCode([FromBody] ValidateTwoFactorModel model)
        {
            if (model == null || string.IsNullOrEmpty(model.Email) || string.IsNullOrEmpty(model.Code))
            {
                return BadRequest("Invalid input.");
            }
            // Retrieve the two-factor code from the cache
            if (!_cache.TryGetValue($"TwoFactorCode_{model.Email}", out string storedCode))
            {
                return BadRequest("No two-factor code found or it has expired.");
            }

            if (storedCode != model.Code)
            {
                return Unauthorized("Invalid two-factor code.");
            }

            var token = GenerateToken(model.Email);
            _cache.Remove($"TwoFactorCode_{model.Email}");
            return Ok(new { Token = token, Message = "Two-factor code validated successfully." });
        }
        private string GenerateToken(string email)
        {

            return "your_jwt_token";

        }
    }
}