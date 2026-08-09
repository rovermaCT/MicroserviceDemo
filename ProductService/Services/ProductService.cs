using Grpc.Core;
using ProductService.Protos;

namespace ProductService.Services
{
    public class ProductService : ProductRpc.ProductRpcBase
    {
        public ProductService() { }

        private static readonly List<Product> Products = new()
        {
            new Product { Id = 101, Name = "Laptop", Price = 999.99m, IsAvailable = true },
            new Product { Id = 102, Name = "Smartphone", Price = 499.99m, IsAvailable = false }
        };

        public override Task<ProductReply> GetProductById(ProductRequest request, ServerCallContext context)
        {
            var product = Products.FirstOrDefault(p => p.Id == request.Id);
            if (product == null)
            {
                throw new RpcException(new Status(StatusCode.NotFound, $"Product with ID {request.Id} not found."));
            }
            var response = new ProductReply
            {
                Id = product.Id,
                Name = product.Name,
                Price = (double)product.Price,
                IsAvailable = product.IsAvailable
            };
            return Task.FromResult(response);
        }
    }
}
