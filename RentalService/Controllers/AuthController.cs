
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using RentalService.Security;

namespace RentalService.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly JwtService _jwtService;

        public AuthController(JwtService jwtService)
        {
            _jwtService = jwtService;
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            string role;

            if (request.Username == "admin" &&
                request.Password == "admin123")
            {
                role = "Admin";
            }
            else if (request.Username == "user" &&
                     request.Password == "user123")
            {
                role = "User";
            }
            else
            {
                return Unauthorized("Invalid username or password.");
            }

            string token = _jwtService.GenerateToken(
                request.Username,
                role);

            return Ok(new
            {
                Username = request.Username,
                Role = role,
                AccessToken = token,
                TokenType = "Bearer",
                ExpiresInMinutes = 60
            });
        }
    }

    public class LoginRequest
    {
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
    }
}
