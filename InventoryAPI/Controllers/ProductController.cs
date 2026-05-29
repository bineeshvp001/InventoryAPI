using InventoryAPI.Services.ProductService;
using InventoryShared.Models.DTOs.Product;
using Microsoft.AspNetCore.Mvc;

namespace InventoryAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;
        public ProductController(IProductService productService)
        {
            _productService = productService;
        }
        [HttpPost]
        public async Task<ActionResult> CreateProduct(CreateProductDto createProductDto, CancellationToken cancellationToken)
        {
            var result = await _productService.CreateProductAsync(createProductDto, cancellationToken);
            return Ok(result);
        }
        [HttpGet]
        public async Task<ActionResult<List<ProductDto>>> GetAllProducts(int pageNumber, int pageSize)
        {
            var result = await _productService.GetAllProductsAsync(pageNumber, pageSize);
            return Ok(result);
        }
        [HttpDelete]
        public async Task<ActionResult> DeleteProduct(int id, CancellationToken cancellationToken)
        {
            var result = await _productService.DeleteProductAsync(id, cancellationToken);
            return Ok(result);
        }
        [HttpPatch]
        public async Task<ActionResult> UpdateProduct(int id, UpdateProductDto updateProductDto, CancellationToken cancellationToken)
        {
            var result = await _productService.UpdateProductAsync(id, updateProductDto, cancellationToken);
            return Ok(result);
        }

    }
}
