
using Caching.Response;
using DistributedCache.Data;
using DistributedCache.Models;
using DistributedCache.Request;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using System.Text.Json;

namespace Caching.Services
{
    public class ProductService(AppDbContext context, IDistributedCache cache) : IProductService
    {
        private const string ProductCacheKey = "product_cache_key";

        public async Task<List<ProductResponse>> GetAllProductsAsync()
        {
            var cachedData = await cache.GetStringAsync(ProductCacheKey);
            if (!string.IsNullOrEmpty(cachedData))
            {
                var cachedProducts = JsonSerializer.Deserialize<List<ProductResponse>>(cachedData);
                if (cachedProducts != null)
                    return cachedProducts;
            }
            var entities = await context.Products.AsNoTracking().ToListAsync();
            var products = entities.Select(ProductResponse.FromModel).ToList();
            var jsonData = JsonSerializer.Serialize(products);
            var options = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30),
            };
            await cache.SetStringAsync(ProductCacheKey, jsonData, options);
            return products;
        }

        public async Task<ProductResponse?> GetProductByIdAsync(int id)
        {
            var product = await context.Products.FirstOrDefaultAsync(p => p.Id == id);
            if (product == null)
                return null;
            return ProductResponse.FromModel(product);
        }

        public async Task<ProductResponse?> AddProductAsync(CreateProduct productRequest)
        {
            var product = new Product
            {
                Name = productRequest.Name,
                Price = productRequest.Price
            };

            context.Products.Add(product);
            await context.SaveChangesAsync();
            await cache.RemoveAsync(ProductCacheKey);
            return ProductResponse.FromModel(product);
        }

        public async Task<ProductResponse?> UpdateProductAsync(int id, CreateProduct productRequest)
        {
            var existingProduct = await context.Products.FirstOrDefaultAsync(p => p.Id == id);

            if (existingProduct == null)
                return null;

            existingProduct.Name = productRequest.Name;
            existingProduct.Price = productRequest.Price;

            await context.SaveChangesAsync();
            await cache.RemoveAsync(ProductCacheKey);

            return ProductResponse.FromModel(existingProduct);
        }

        public async Task DeleteProductAsync(int id)
        {
            var existingProduct = await context.Products.FirstOrDefaultAsync(p => p.Id == id);

            if (existingProduct == null)
                throw new KeyNotFoundException("Product Not Found");



            context.Products.Remove(existingProduct);
            await context.SaveChangesAsync();
             await cache.RemoveAsync(ProductCacheKey);

        }
    }
}
