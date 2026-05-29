using InventoryShared.Models.DTOs;
using InventoryShared.Models.DTOs.Stock;

namespace InventoryAPI.Repo.StockRepo
{
    public interface IStockRepo
    {
        Task<bool> AddStockAsync(AddStockDto stockDto, CancellationToken cancellationToken);
        Task<PaginatedResponseDto<StockViewDto>> GetStockAsync(int pageNumber, int pageSize, CancellationToken cancellationToken);
        Task<bool> RemoveStockAsync(RemoveStockDto dto, CancellationToken cancellationToken);
    }
}
