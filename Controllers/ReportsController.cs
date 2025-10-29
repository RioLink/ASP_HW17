using Microsoft.AspNetCore.Mvc;

namespace ASP_HW17.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportsController : ControllerBase
    {
        [HttpGet("{year:int}/{month:int}")]
        [Produces("application/json", "application/xml")]
        public IActionResult GetMonthly([FromRoute] int year, [FromRoute] int month)
        {
            if (month is < 1 or > 12)
                return BadRequest(new { message = "Month must be 1..12" });

            var report = new
            {
                year,
                month,
                ordersCount = 42,
                totalRevenue = 12345.67m,
                topCategory = "Electronics"
            };

            return Ok(report);
        }
    }
}
