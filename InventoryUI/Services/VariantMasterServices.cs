using InventoryShared.Models.DTOs;
using InventoryShared.Models.DTOs.Product;
using InventoryShared.Models.DTOs.VariantMaster;
using System.Net.Http.Json;

namespace InventoryUI.Services
{
    public class VariantMasterServices(HttpClient http)
    {
        public async Task<PaginatedResponseDto<VariantMasterDto>?> GetAllAsync(int pageNumber, int pageSize, CancellationToken cancellationToken=default)
        {
            return await http.GetFromJsonAsync<PaginatedResponseDto<VariantMasterDto>>($"/api/VariantMaster/GetAllVariantMasters?pageNumber={pageNumber}&pageSize={pageSize}");
        }
        public async Task<HttpResponseMessage> CreateAsync(CreateVariantMasterDto dto)
        {
            return await http.PostAsJsonAsync("/api/VariantMaster/CreateVariantMaster", dto);
        }

        public async Task<HttpResponseMessage> DeleteAsync(int id)
        {
            return await http.DeleteAsync($"/api/VariantMaster/DeleteVariantMaster/{id}");
        }
        public async Task<HttpResponseMessage> UpdateVariantAsync(int id, UpdateVariantMasterDto dto)
        {
            return await http.PatchAsJsonAsync($"/api/VariantMaster/UpdateVariantMaster?id={id}", dto);
        }
    }
}
