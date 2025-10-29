using Microsoft.AspNetCore.Mvc;

namespace ASP_HW17.Controllers
{
    [ApiController]
    [Route("api/shops/{shopId:int}/users/{userId:int}/orders/{orderId:int}")]
    public class OrdersController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get(
            [FromRoute] int shopId,
            [FromRoute] int userId,
            [FromRoute] int orderId,
            [FromQuery] bool includeDetails = false)
        {
            var response = new
            {
                fromRoute = new { shopId, userId, orderId },
                fromQuery = new { includeDetails },
                order = new
                {
                    id = orderId,
                    shopId,
                    userId,
                    total = 1234.56m,
                    items = includeDetails ? new[] {
                        new { productId = 1, name = "Keyboard", qty = 1, price = 799.00m },
                        new { productId = 2, name = "Mouse",    qty = 2, price = 399.00m }
                    } : null
                }
            };

            return Ok(response);
        }
    }
}
