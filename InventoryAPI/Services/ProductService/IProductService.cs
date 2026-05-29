using InventoryShared.Models.DTOs;
using InventoryShared.Models.DTOs.Product;

namespace InventoryAPI.Services.ProductService
{
    public interface IProductService
    {
        Task<bool> CreateProductAsync(CreateProductDto product,CancellationToken cancellationToken);
        Task<PaginatedResponseDto<ProductDto>> GetAllProductsAsync(int pageNumber, int pageSize);
        Task<bool> DeleteProductAsync(int id, CancellationToken cancellationToken);
        Task<bool> UpdateProductAsync(int id, UpdateProductDto updateProductDto, CancellationToken cancellationToken);

    }
}
