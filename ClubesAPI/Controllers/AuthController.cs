using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;


namespace ClubesAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _config;

        public AuthController(IConfiguration config)
        {
            _config = config;
        }

        // DTO simple para login
        public class LoginDto
        {
            public string Username { get; set; }
            public string Password { get; set; }
        }

        // POST: api/auth/login
        [HttpPost("login")]
        [AllowAnonymous]
        public IActionResult Login([FromBody] LoginDto dto)
        {
            // 🔹 Validar credenciales en memoria
            if (IsValidUser(dto.Username, dto.Password))
            {
                var token = GenerateJwtToken(dto.Username);
                return Ok(new
                {
                    token,
                    expiration = DateTime.UtcNow.AddMinutes(int.Parse(_config["Jwt:Minutes"] ?? "60"))
                });
            }

            return Unauthorized(new { message = "Credenciales inválidas" });
        }

        // Método para validar usuario (puede ir contra DB si querés)
        private bool IsValidUser(string username, string password)
        {
            return username == "admin" && password == "Admin123!";
        }

        // Generar token JWT
        private string GenerateJwtToken(string username)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, username),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(int.Parse(_config["Jwt:Minutes"] ?? "60")),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
