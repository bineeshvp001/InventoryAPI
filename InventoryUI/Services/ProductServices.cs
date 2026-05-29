using InventoryShared.Models.DTOs;
using InventoryShared.Models.DTOs.Product;
using InventoryShared.Models.DTOs.Variant;
using System.Net.Http.Json;

namespace InventoryUI.Services
{
    public class ProductServices(HttpClient http)
    {
        public async Task<HttpResponseMessage> CreateProductAsync(CreateProductDto dto)
        {
            return await http.PostAsJsonAsync("/api/Product/CreateProduct", dto);
        }

        public async Task<PaginatedResponseDto<ProductDto>?> GetAllProductsAsync(int pageNumber, int pageSize)
        {
            return await http.GetFromJsonAsync<PaginatedResponseDto<ProductDto>>($"/api/Product/GetAllProducts?pageNumber={pageNumber}&pageSize={pageSize}");
        }

        public async Task<HttpResponseMessage> UpdateProductAsync(int id, UpdateProductDto dto)
        {
            return await http.PatchAsJsonAsync($"/api/Product/UpdateProduct?id={id}", dto);
        }

        public async Task<HttpResponseMessage> DeleteProductAsync(int id)
        {
            return await http.DeleteAsync($"/api/Product/DeleteProduct?id={id}");
        }
    }
}
