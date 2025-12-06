
using Caching.Response;
using DistributedCache.Request;

namespace Caching.Services
{
    public interface IProductService
    {
        Task<List<ProductResponse>> GetAllProductsAsync();
        Task<ProductResponse?> GetProductByIdAsync(int id);
        Task<ProductResponse?> AddProductAsync(CreateProduct productRequest);
        Task<ProductResponse?> UpdateProductAsync(int id, CreateProduct productRequest);
        Task DeleteProductAsync(int id);
    }
}