using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ProductService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        [HttpGet("{id}")]
        public IActionResult GetProductById(int id)
        {
            var product = new Product { Id = id };
            if (product == null) return NotFound(new { Message = "Product not found" });
            return Ok(product);
        }
    }
}
