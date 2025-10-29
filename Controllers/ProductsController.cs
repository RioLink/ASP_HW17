using ASP_HW17.Models;
using Microsoft.AspNetCore.Mvc;

namespace ASP_HW17.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {

        private static readonly List<Product> _products = new()
        {
            new Product { Id = 1, CategoryId = 10, Name = "Keyboard", Price = 799.00m },
            new Product { Id = 2, CategoryId = 10, Name = "Mouse",    Price = 399.00m },
            new Product { Id = 3, CategoryId = 20, Name = "Monitor",  Price = 4999.00m },
        };

        [HttpGet("{categoryId:int}/{productId:int}")]
        public IActionResult GetByRoute(
            [FromRoute] int categoryId,
            [FromRoute] int productId)
        {
            var product = _products.FirstOrDefault(p => p.CategoryId == categoryId && p.Id == productId);
            return Ok(new
            {
                fromRoute = new { categoryId, productId },
                product,
                found = product is not null
            });
        }

        [HttpGet("search")]
        public IActionResult Search(
            [FromQuery] string? name,
            [FromQuery] decimal? minPrice)
        {
            var query = _products.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(p => p.Name.Contains(name, StringComparison.OrdinalIgnoreCase));

            if (minPrice.HasValue)
                query = query.Where(p => p.Price >= minPrice.Value);

            var result = query.ToList();
            return Ok(new
            {
                fromQuery = new { name, minPrice },
                total = result.Count,
                items = result
            });
        }

        [HttpPost]
        public IActionResult Create([FromBody] Product dto)
        {
            if (dto is null || string.IsNullOrWhiteSpace(dto.Name))
                return BadRequest(new { message = "Invalid product payload" });

            dto.Id = _products.Any() ? _products.Max(p => p.Id) + 1 : 1;
            _products.Add(dto);

            return CreatedAtAction(nameof(GetByRoute),
                new { categoryId = dto.CategoryId, productId = dto.Id },
                new
                {
                    received = dto,
                    status = "created"
                });
        }
    }
}
