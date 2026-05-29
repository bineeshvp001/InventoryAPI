using InventoryAPI.Repo.ProductRepo;
using InventoryShared.Models.DTOs;
using InventoryShared.Models.DTOs.Product;

namespace InventoryAPI.Services.ProductService
{
    public class ProductService : IProductService
    {
        private readonly IProductRepo _productRepo;
        public ProductService(IProductRepo productRepo)
        {
            _productRepo = productRepo;
        }
        public async Task<bool> CreateProductAsync(CreateProductDto product, CancellationToken cancellationToken)
        {
            return await _productRepo.CreateProductAsync(product, cancellationToken);
        }

        public async Task<PaginatedResponseDto<ProductDto>> GetAllProductsAsync(int pageNumber, int pageSize)
        {
            return await _productRepo.GetAllProductsAsync(pageNumber, pageSize);
        }
        public async Task<bool> DeleteProductAsync(int id, CancellationToken cancellationToken)
        {
            return await _productRepo.DeleteProductAsync(id, cancellationToken);
        }

        public async Task<bool> UpdateProductAsync(int id, UpdateProductDto updateProductDto, CancellationToken cancellationToken)
        {
            return await _productRepo.UpdateProductAsync(id, updateProductDto, cancellationToken);
        }

    }
}
