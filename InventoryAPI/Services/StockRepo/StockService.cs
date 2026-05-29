using InventoryAPI.Repo.StockRepo;
using InventoryShared.Models.DTOs;
using InventoryShared.Models.DTOs.Stock;

namespace InventoryAPI.Services.StockRepo
{
    public class StockService : IStockService
    {
        private readonly IStockRepo _stockRepository;
        public StockService(IStockRepo stockRepository)
        {
            _stockRepository = stockRepository;
        }
        public async Task<bool> AddStockAsync(AddStockDto stockDto, CancellationToken cancellationToken)
        {
            return await _stockRepository.AddStockAsync(stockDto, cancellationToken);
        }

        public async Task<PaginatedResponseDto<StockViewDto>> GetStockAsync(int pageNumber, int pageSize, CancellationToken cancellationToken)
        {
            return await _stockRepository.GetStockAsync(pageNumber, pageSize, cancellationToken);
        }

        public async Task<bool> RemoveStockAsync(RemoveStockDto dto, CancellationToken cancellationToken)
        {
            return await _stockRepository.RemoveStockAsync(dto, cancellationToken);
        }
    }
}
