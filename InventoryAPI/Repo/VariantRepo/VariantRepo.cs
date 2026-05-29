using InventoryAPI.Data;
using InventoryAPI.Models;
using InventoryShared.Models.DTOs;
using InventoryShared.Models.DTOs.Variant;
using Microsoft.EntityFrameworkCore;

namespace InventoryAPI.Repo.VariantRepo
{
    public class VariantRepo : IVariantRepo
    {
        private readonly ApiDbContext _context;
        private readonly ILogger<VariantRepo> _logger;
        public VariantRepo(ApiDbContext context, ILogger<VariantRepo> logger)
        {
            _context = context;
            _logger = logger;
        }
        public async Task<bool> CreateVariantAsync(CreateVariantDto dto, CancellationToken cancellationToken)
        {
            //  Find or create VariantMaster by name
            var variantMaster = await _context.VariantMasters
                .FirstOrDefaultAsync(v => v.Name == dto.VariantName, cancellationToken);

            if (variantMaster == null)
            {
                variantMaster = new VariantMaster { Name = dto.VariantName };
                _context.VariantMasters.Add(variantMaster);
                await _context.SaveChangesAsync(cancellationToken);
            }

            // Save the variant with VariantMasterId and its options
            // Check if variant already exists for this product
            var existingVariant = await _context.Variants
                .FirstOrDefaultAsync(v => v.ProductId == dto.ProductId && v.VariantMasterId == variantMaster.Id, cancellationToken);

            if (existingVariant != null)
            {
                _logger.LogWarning("Variant already exists for ProductId: {ProductId}, VariantMasterId: {VariantMasterId}", dto.ProductId, variantMaster.Id);
                return false;
            }

            var variant = new Variant
            {
                ProductId = dto.ProductId,
                VariantMasterId = variantMaster.Id,
                VariantOptions = dto.VariantOption.Select(o => new VariantOption { Value = o }).ToList()
            };
            _context.Variants.Add(variant);
            await _context.SaveChangesAsync(cancellationToken);

            // Regenerate subvariants
            await RegenerateSubVariantsAsync(dto.ProductId, cancellationToken);
            return true;
        }
        public async Task<bool> UpdateVariantAsync(int id, UpdateVariantDto dto, CancellationToken cancellationToken)
        {
            var variant = await _context.Variants
                .Include(v => v.VariantOptions)
                .FirstOrDefaultAsync(v => v.Id == id, cancellationToken);

            if (variant == null)
            {
                _logger.LogWarning("Variant not found for Id: {VariantId}", id);
                return false;
            }

            // Update VariantMasterId if VariantName provided
            if (!string.IsNullOrEmpty(dto.VariantName))
            {
                var variantMaster = await _context.VariantMasters
                    .FirstOrDefaultAsync(v => v.Name == dto.VariantName, cancellationToken);
                if (variantMaster != null)
                    variant.VariantMasterId = variantMaster.Id;
            }

            //  Update options if provided
            if (dto.VariantOption != null && dto.VariantOption.Any())
            {
                _context.VariantOptions.RemoveRange(variant.VariantOptions);
                variant.VariantOptions = dto.VariantOption
                    .Select(o => new VariantOption { VariantId = id, Value = o })
                    .ToList();
            }

            await _context.SaveChangesAsync(cancellationToken);

            // Regenerate subvariants
            await RegenerateSubVariantsAsync(variant.ProductId, cancellationToken);
            return true;
        }
        public async Task<bool> DeleteVariantAsync(int id, CancellationToken cancellationToken)
        {
            var variant = await _context.Variants
                .FirstOrDefaultAsync(v => v.Id == id, cancellationToken);

            if (variant == null)
            {
                _logger.LogWarning("Variant not found for Id: {VariantId}", id);
                return false;
            }

            int productId = variant.ProductId;

            //  Delete variant (cascade deletes VariantOptions too)
            await _context.Variants
                .Where(v => v.Id == id)
                .ExecuteDeleteAsync(cancellationToken);

            // Regenerate subvariants with remaining variants
            await RegenerateSubVariantsAsync(productId, cancellationToken);
            return true;
        }
        private async Task RegenerateSubVariantsAsync(int productId, CancellationToken cancellationToken)
        {
            var product = await _context.Products
                .Include(p => p.Variants)
                .ThenInclude(v => v.VariantOptions)
                .FirstOrDefaultAsync(p => p.Id == productId, cancellationToken);

            if (product == null || !product.Variants.Any()) return;

            var allOptions = product.Variants
                .Where(v => v.VariantOptions != null && v.VariantOptions.Any())
                .GroupBy(v => v.VariantMasterId)
                .Select(g => g.SelectMany(v => v.VariantOptions.Select(o => o.Value)).Distinct().ToList())
                .ToList();

            if (!allOptions.Any()) return;

            var combinations = allOptions
                .Aggregate((acc, next) =>
                    acc.SelectMany(a => next.Select(b => $"{a} / {b}")).ToList());

            await _context.SubVariants.Where(s => s.ProductId == productId).ExecuteDeleteAsync(cancellationToken);

            var newSubVariants = combinations
                .Select(c => new SubVariant
                {
                    ProductId = productId,
                    SubVariantName = $"{product.Name} / {c}"
                }).ToList();

            _context.SubVariants.AddRange(newSubVariants);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<PaginatedResponseDto<VariantDto>> GetAllVariantsAsync(int pageNumber, int pageSize, CancellationToken cancellationToken)
        {
            var query = _context.Variants;
            var totalCount = await query.CountAsync(cancellationToken);
            var variants = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize)
                .Include(v => v.VariantMaster)
                .Include(v => v.Product)
                .Select(v => new VariantDto
                {
                    Id = v.Id,
                    Name = v.VariantMaster.Name,
                    ProductName = v.Product.Name,
                    VariantOptions = v.VariantOptions.Select(o => new VariantOptionDto
                    {
                        Id = o.Id,
                        Value = o.Value
                    }).ToList()
                })
                .ToListAsync(cancellationToken);
            return new PaginatedResponseDto<VariantDto>
            {
                Data = variants,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<PaginatedResponseDto<SubVariantDto>> GetSubVariantsAsync(int pageNumber, int pageSize, CancellationToken cancellationToken)
        {
            var query = _context.SubVariants;
            var totalCount = await query.CountAsync(cancellationToken);
            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(s => new SubVariantDto
                {
                    Id = s.Id,
                    SubVariantName = s.SubVariantName
                })
                .ToListAsync(cancellationToken);
            return new PaginatedResponseDto<SubVariantDto>
            {
                Data = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }
    }
}
