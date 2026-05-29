using InventoryShared.Models.DTOs;
using InventoryShared.Models.DTOs.Variant;

namespace InventoryUI.Services
{
    public class VariantServices(HttpClient http)
    {
        public async Task<PaginatedResponseDto<VariantDto>?> Variants(int pageNumber, int pageSize)
        {
            return await http.GetFromJsonAsync<PaginatedResponseDto<VariantDto>>($"/api/Variant/Variant?pageNumber={pageNumber}&pageSize={pageSize}");  
        }
        public async Task<HttpResponseMessage> CreateVariantAsync(CreateVariantDto dto, CancellationToken cancellationToken = default)
        {
            return await http.PostAsJsonAsync("/api/Variant/CreateVariant", dto);
        }
        public async Task<HttpResponseMessage> UpdateVariantAsync(int id, UpdateVariantDto dto)
        { 
            return await http.PatchAsJsonAsync($"/api/Variant/UpdateVariant?id={id}",dto);
        }
        public async Task<HttpResponseMessage> DeleteVariantAsync(int id, CancellationToken cancellationToken = default)
        {
            return await http.DeleteAsync($"/api/Variant/DeleteVariant?id={id}", cancellationToken);
        }

        public async Task<PaginatedResponseDto<SubVariantDto>?> GetSubVariantsAsync(int pageNumber, int pageSize)
        {
            return await http.GetFromJsonAsync<PaginatedResponseDto<SubVariantDto>>($"/api/Variant/GetSubVariants?pageNumber={pageNumber}&pageSize={pageSize}");
        }
         
    }
}
