using System.Collections.Concurrent;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace AuthenticationApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AccountController(IConfiguration config) : ControllerBase
    {
        
        private static ConcurrentDictionary<string, string> UserData { get; set; } 
            = new ConcurrentDictionary<string, string>();

        // api/accpint/login/{email}/{password} -route
        [HttpPost("login/{email}/{password}")]
        public async Task<IActionResult> Login(string email, string password)
        {
            await Task.Delay(500);
            var getEmail = UserData!.Keys.Where(e=>e.Equals(email)).FirstOrDefault();
            if(!string.IsNullOrEmpty(getEmail))
            {
                UserData.TryGetValue(getEmail, out var storedPassword);
                if(!Equals(storedPassword,password))
                {
                    return BadRequest("Invalid Credentials");
                }

                string jwtToken = GenerateJwtToken(email);
                return Ok(jwtToken);
            }
            return NotFound("Email not found");

        }

        private string GenerateJwtToken(string email)
        {
            var key = Encoding.UTF8.GetBytes(config["Authentication:Key"]);
            var securityKey = new SymmetricSecurityKey(key);
            var credential = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
            var claims = new[]
            {
                new Claim(ClaimTypes.Email, email!)
            };
            var token = new JwtSecurityToken(
                issuer: config["Authentication:Issuer"],
                audience: config["Authentication:Audience"],
                claims: claims,
                signingCredentials: credential
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        [HttpPost("register/{email}/{password}")]
        public async Task<IActionResult> Register(string email, string password)
        {
            await Task.Delay(500);
            var getEmail = UserData!.Keys.Where(e=>e.Equals(email)).FirstOrDefault();
            if(!string.IsNullOrEmpty(getEmail))
            {
                return BadRequest("Email already exists");
            }
            UserData.TryAdd(email,password);
            return Ok("Registration Successful");
        }
    }
}
