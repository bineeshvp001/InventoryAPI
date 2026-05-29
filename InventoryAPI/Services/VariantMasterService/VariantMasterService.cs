using InventoryAPI.Repo.VariantMasterRepo;
using InventoryShared.Models.DTOs;
using InventoryShared.Models.DTOs.VariantMaster;

namespace InventoryAPI.Services.VariantMasterService
{
    public class VariantMasterService : IVariantMasterService
    {
        private readonly IVariantMasterRepo _variantMasterRepo;
        public VariantMasterService(IVariantMasterRepo variantMasterRepo)
        {
            _variantMasterRepo = variantMasterRepo;
        }

        public async Task<bool> CreateVariantMasterAsync(CreateVariantMasterDto dto, CancellationToken cancellationToken)
        {
            return await _variantMasterRepo.CreateVariantMasterAsync(dto, cancellationToken);
        }

        public async Task<PaginatedResponseDto<VariantMasterDto>> GetAllVariantMastersAsync(int pageNumber, int pageSize, CancellationToken cancellationToken)
        {
            return await _variantMasterRepo.GetAllVariantMastersAsync(pageNumber, pageSize, cancellationToken);
        }

        public async Task<bool> UpdateVariantMasterAsync(int id, UpdateVariantMasterDto dto, CancellationToken cancellationToken)
        {
            return await _variantMasterRepo.UpdateVariantMasterAsync(id, dto, cancellationToken);
        }
        public async Task<bool> DeleteVariantMasterAsync(int id, CancellationToken cancellationToken)
        {
            return await _variantMasterRepo.DeleteVariantMasterAsync(id, cancellationToken);
        }
    }
}
