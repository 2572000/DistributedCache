

using Caching.Response;
using Caching.Services;
using DistributedCache.Request;
using Microsoft.AspNetCore.Mvc;

namespace DistributedCache.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController(IProductService productService) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<ProductResponse>> GetProducts()
        {
            var products=await productService.GetAllProductsAsync();
            return Ok(products);
        }

        [HttpGet("{id:int}", Name = "GetProductById")]
        public async Task<ActionResult<ProductResponse>> GetProductById(int id)
        {
            var product = await productService.GetProductByIdAsync(id);
            if (product == null)
                return NotFound();
            return Ok(product);
        }

        [HttpPost]
        public async Task<IActionResult> AddProduct(CreateProduct request)
        {
           var product=await productService.AddProductAsync(request);

            return CreatedAtRoute(nameof(GetProductById),new {id=product.Id},product);
        }


        [HttpPut("{id:int}")]
        public async Task<ActionResult<ProductResponse>> UpdateProduct(int id,CreateProduct request)
        {
            var existingProduct =await productService.GetProductByIdAsync(id);
            
            if (existingProduct == null)
                return NotFound();

            var updatedProduct =await productService.UpdateProductAsync(id, request);
            return Ok(updatedProduct);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var existingProduct =await productService.GetProductByIdAsync(id);
            
            if (existingProduct == null)
                return NotFound();

            await productService.DeleteProductAsync(id);
            return Ok(new { message = "Product deleted successfully" });
        }



    }
}
