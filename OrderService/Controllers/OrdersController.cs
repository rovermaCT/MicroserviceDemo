using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProductService.Protos;
using System.Text.Json;

namespace OrderService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly ProductRpc.ProductRpcClient _productRpcClient;

        public OrdersController(ProductRpc.ProductRpcClient productRpcClient)
        {
            _productRpcClient = productRpcClient;
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder(int productId, int quantity)
        {
            try
            {
                var request = new ProductRequest { Id = productId };
                ProductReply response = await _productRpcClient.GetProductByIdAsync(request);

                if (response == null || !response.IsAvailable)
                {
                    return BadRequest("Product is currently out of stock.");
                }

                // 4. Calculate total price and return order summary
                var totalPrice = response.Price * quantity;
                var orderSummary = new
                {
                    OrderId = new Random().Next(1000, 9999),
                    response.Name,
                    Quantity = quantity,
                    TotalCost = totalPrice,
                    Status = "Processed Successfully"
                };

                return Ok(orderSummary);
            }
            catch (HttpRequestException ex)
            {
                return StatusCode(500, $"Internal service error communication failure: {ex.Message}");
            }
        }
    }
}
