using InventoryShared.Models.DTOs;
using InventoryShared.Models.DTOs.VariantMaster;

namespace InventoryAPI.Services.VariantMasterService
{
    public interface IVariantMasterService
    {
        Task<bool> CreateVariantMasterAsync(CreateVariantMasterDto dto, CancellationToken cancellationToken);
        Task<PaginatedResponseDto<VariantMasterDto>> GetAllVariantMastersAsync(int pageNumber, int pageSize, CancellationToken cancellationToken);
        Task<bool> UpdateVariantMasterAsync(int id, UpdateVariantMasterDto dto, CancellationToken cancellationToken);
        Task<bool> DeleteVariantMasterAsync(int id, CancellationToken cancellationToken);
    }
}
