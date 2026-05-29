using InventoryShared.Models.DTOs.Product;
using InventoryShared.Models.DTOs;
using InventoryShared.Models.DTOs.Stock;
using System.Net.Http.Json;

namespace InventoryUI.Services
{
    public class StockServices(HttpClient http)
    {
        public async Task<PaginatedResponseDto<StockViewDto>?> GetStockAsync(int pageNumber, int pageSize)
        {
            return await http.GetFromJsonAsync<PaginatedResponseDto<StockViewDto>>($"/api/Stock/GetStock?pageNumber={pageNumber}&pageSize={pageSize}");
        }
        public async Task<HttpResponseMessage> AddStockAsync(AddStockDto dto)
        {
            return await http.PostAsJsonAsync("/api/Stock/AddStock", dto);
        }

        public async Task<HttpResponseMessage> RemoveStockAsync(RemoveStockDto dto)
        {
            return await http.PatchAsJsonAsync("/api/Stock/UpdateStock", dto);
        }
    }
}
