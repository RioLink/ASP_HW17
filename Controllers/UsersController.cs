using ASP_HW17.Models;
using Microsoft.AspNetCore.Mvc;

namespace ASP_HW17.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private static readonly List<User> _users = new()
        {
            new User { Id = 1, Name = "Alice", IsActive = false },
            new User { Id = 2, Name = "Bob",   IsActive = true  },
            new User { Id = 3, Name = "Carol", IsActive = false },
        };

        [HttpPost("{id:int}/activate")]
        public IActionResult Activate([FromRoute] int id)
        {
            var user = _users.FirstOrDefault(u => u.Id == id);
            if (user is null) return NotFound(new { message = $"User {id} not found" });

            user.IsActive = true;
            return Ok(new
            {
                fromRoute = new { id },
                result = new { user.Id, user.Name, user.IsActive }
            });
        }

        [HttpPost("{id:int}/reset-password")]
        public IActionResult ResetPassword([FromRoute] int id)
        {
            var user = _users.FirstOrDefault(u => u.Id == id);
            if (user is null) return NotFound(new { message = $"User {id} not found" });

            var tempPassword = $"tmp-{Guid.NewGuid():N}"[..10];
            return Ok(new
            {
                fromRoute = new { id },
                result = new { message = "Password reset", tempPassword }
            });
        }

        [HttpGet("search")]
        public IActionResult Search([FromQuery] string? term)
        {
            var matched = string.IsNullOrWhiteSpace(term)
                ? Array.Empty<User>().ToList()
                : _users.Where(u => u.Name.Contains(term, StringComparison.OrdinalIgnoreCase)).ToList();


            return Ok(new
            {
                fromQuery = new { term },
                total = matched.Count,
                items = matched
            });
        }
    }
}
