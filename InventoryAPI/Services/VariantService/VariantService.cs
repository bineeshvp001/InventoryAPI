using InventoryAPI.Repo.VariantRepo;
using InventoryShared.Models.DTOs;
using InventoryShared.Models.DTOs.Variant;

namespace InventoryAPI.Services.VariantService
{
    public class VariantService : IVariantService
    {
        private readonly IVariantRepo _variantRepo;
        public VariantService(IVariantRepo variantRepo)
        {
            _variantRepo = variantRepo;
        }
        public Task<bool> CreateVariantAsync(CreateVariantDto dto, CancellationToken cancellationToken)
        {
            return _variantRepo.CreateVariantAsync(dto, cancellationToken);
        }

        public async Task<bool> UpdateVariantAsync(int variantId, UpdateVariantDto dto, CancellationToken cancellationToken)
        {
            return await _variantRepo.UpdateVariantAsync(variantId, dto, cancellationToken);
        }

        public async Task<bool> DeleteVariantAsync(int variantId, CancellationToken cancellationToken)
        {
            return await _variantRepo.DeleteVariantAsync(variantId, cancellationToken);
        }

        public async Task<PaginatedResponseDto<VariantDto>> GetAllVariantsAsync(int pageNumber, int pageSize, CancellationToken cancellationToken)
        {
            return await _variantRepo.GetAllVariantsAsync(pageNumber, pageSize, cancellationToken);
        }

        public async Task<PaginatedResponseDto<SubVariantDto>> GetSubVariantsAsync(int pageNumber, int pageSize, CancellationToken cancellationToken)
        {
            return await _variantRepo.GetSubVariantsAsync(pageNumber, pageSize, cancellationToken);
        }
    }
}
