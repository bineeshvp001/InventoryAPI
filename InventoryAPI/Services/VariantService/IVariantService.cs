using InventoryShared.Models.DTOs;
using InventoryShared.Models.DTOs.Variant;

namespace InventoryAPI.Services.VariantService
{
    public interface IVariantService
    {
        Task<bool> CreateVariantAsync(CreateVariantDto dto, CancellationToken cancellationToken);
        Task<bool> UpdateVariantAsync(int variantId, UpdateVariantDto dto, CancellationToken cancellationToken);
        Task<bool> DeleteVariantAsync(int variantId, CancellationToken cancellationToken);
        Task<PaginatedResponseDto<VariantDto>> GetAllVariantsAsync(int pageNumber, int pageSize, CancellationToken cancellationToken);
        Task<PaginatedResponseDto<SubVariantDto>> GetSubVariantsAsync(int pageNumber, int pageSize, CancellationToken cancellationToken);
    }
}
