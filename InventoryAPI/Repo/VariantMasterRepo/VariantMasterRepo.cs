using InventoryAPI.Data;
using InventoryShared.Models.DTOs;
using InventoryShared.Models.DTOs.Product;
using InventoryShared.Models.DTOs.VariantMaster;
using Microsoft.EntityFrameworkCore;

namespace InventoryAPI.Repo.VariantMasterRepo
{
    public class VariantMasterRepo : IVariantMasterRepo
    {
        private readonly ApiDbContext _context;
        public VariantMasterRepo(ApiDbContext context)
        {
            _context = context;
        }

        public async Task<bool> CreateVariantMasterAsync(CreateVariantMasterDto dto, CancellationToken cancellationToken)
        {
            var exists = await _context.VariantMasters.AnyAsync(v => v.Name == dto.Name, cancellationToken);
            if (exists) { return false; }

            var variantMaster = new Models.VariantMaster
            {
                Name = dto.Name
            };
            _context.VariantMasters.Add(variantMaster);
            return await _context.SaveChangesAsync(cancellationToken) > 0;

        }
        public async Task<PaginatedResponseDto<VariantMasterDto>> GetAllVariantMastersAsync(int pageNumber, int pageSize, CancellationToken cancellationToken)
        {
            var query = _context.VariantMasters;
            var totalCount = await query.CountAsync(cancellationToken);

            var variants = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize)
                .Select(v => new VariantMasterDto { Id = v.Id, Name = v.Name })
                .ToListAsync(cancellationToken);
            return new PaginatedResponseDto<VariantMasterDto>
            {
                Data = variants,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<bool> UpdateVariantMasterAsync(int id, UpdateVariantMasterDto dto, CancellationToken cancellationToken)
        {
            return await _context.VariantMasters.Where(x => x.Id == id).ExecuteUpdateAsync(v => v.SetProperty(v => v.Name, v => dto.Name ?? dto.Name), cancellationToken) > 0;
        }
        public async Task<bool> DeleteVariantMasterAsync(int id, CancellationToken cancellationToken)
        {
            return await _context.VariantMasters.Where(v => v.Id == id).ExecuteDeleteAsync(cancellationToken) > 0;
        }
    }
}
