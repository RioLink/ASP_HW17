using ASP_HW17.Models;
using Microsoft.AspNetCore.Mvc;

namespace ASP_HW17.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginDto dto)
        {
            if (dto is null || string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Password))
                return BadRequest(new { message = "Email and password are required" });

            var isValid = dto.Email.Equals("admin@example.com", StringComparison.OrdinalIgnoreCase)
                          && dto.Password == "password123";

            if (!isValid)
                return Unauthorized(new { message = "Invalid credentials" });

            return Ok(new
            {
                message = "Login successful",
                user = new { email = dto.Email },
                token = "fake-jwt-123"
            });
        }

        [HttpPost("logout")]
        public IActionResult Logout()
        {
            return Ok(new { message = "Logged out" });
        }
    }
}
