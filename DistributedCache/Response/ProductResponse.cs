using DistributedCache.Models;

namespace Caching.Response
{
    public class ProductResponse
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public decimal Price { get; set; }

        public static ProductResponse FromModel(Product? product)
        {
            if(product is null)
            {
                throw new ArgumentNullException(nameof(product),"Cant Create Response From Null");
            }
            return new ProductResponse
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price
            };

        }
           
    }
}
