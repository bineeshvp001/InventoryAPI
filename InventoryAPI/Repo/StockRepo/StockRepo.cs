using InventoryAPI.Data;
using InventoryAPI.Models;
using InventoryShared.Models.DTOs;
using InventoryShared.Models.DTOs.Stock;
using Microsoft.EntityFrameworkCore;

namespace InventoryAPI.Repo.StockRepo
{
    public class StockRepo : IStockRepo
    {
        private readonly ApiDbContext _context;
        private readonly ILogger<StockRepo> _logger;
        public StockRepo(ApiDbContext context, ILogger<StockRepo> logger)
        {
            _context = context;
            _logger = logger;
        }
        public async Task<bool> AddStockAsync(AddStockDto stockDto, CancellationToken cancellationToken)
        {
            var subVariant = await _context.SubVariants.FirstOrDefaultAsync(s => s.Id == stockDto.SubVariantId, cancellationToken);
            if (subVariant == null)
            {
                _logger.LogWarning("SubVariant with id {SubVariantId} not found", stockDto.SubVariantId);
                return false;
            }
            var stock = await _context.Stocks.FirstOrDefaultAsync(s => s.SubVariantId == stockDto.SubVariantId, cancellationToken);
            if (stock == null)
            {
                // first time adding stock for this subvariant
                _context.Stocks.Add(new Stock
                {
                    SubVariantId = stockDto.SubVariantId,
                    Quantity = stockDto.Quantity
                });
            }
            else
            {
                // already has stock, just add to existing quantity
                stock.Quantity += stockDto.Quantity;
            }

            return await _context.SaveChangesAsync(cancellationToken) > 0;
        }
        public async Task<PaginatedResponseDto<StockViewDto>> GetStockAsync(int pageNumber, int pageSize, CancellationToken cancellationToken)
        {
            var query = _context.Stocks;

            var stockList = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize)
                .Select(s => new StockViewDto
                {
                    SubVariantId = s.SubVariantId,
                    SubVariantName = s.SubVariant.SubVariantName,
                    Quantity = s.Quantity
                })
                .ToListAsync(cancellationToken);
            return new PaginatedResponseDto<StockViewDto>
            {
                Data = stockList,
                TotalCount = stockList.Count,
                PageNumber = pageNumber,
                PageSize = pageSize

            };
        }
        public async Task<bool> RemoveStockAsync(RemoveStockDto dto, CancellationToken cancellationToken)
        {
            var stock = await _context.Stocks
                .FirstOrDefaultAsync(s => s.SubVariantId == dto.SubVariantId, cancellationToken);

            if (stock == null)
            {
                _logger.LogWarning("Stock with SubVariantId {SubVariantId} not found", dto.SubVariantId);
                return false;
            }

            if (stock.Quantity - dto.Quantity < 0)
                throw new InvalidOperationException("Stock cannot be negative");

            stock.Quantity -= dto.Quantity;

            return await _context.SaveChangesAsync(cancellationToken) > 0;
        }

    }
}
