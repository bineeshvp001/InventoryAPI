using InventoryAPI.Data;
using InventoryAPI.Models;
using InventoryShared.Models.DTOs;
using InventoryShared.Models.DTOs.Product;
using Microsoft.EntityFrameworkCore;

namespace InventoryAPI.Repo.ProductRepo
{
    public class ProductRepo : IProductRepo
    {

        private readonly ApiDbContext _context;

        public ProductRepo(ApiDbContext context)
        {
            _context = context;

        }
        public async Task<bool> CreateProductAsync(CreateProductDto product, CancellationToken cancellationToken)
        {
            var products = new Product
            {
                Name = product.Name,
                Description = product.Description,
            };
            _context.Products.Add(products);
            return await _context.SaveChangesAsync(cancellationToken) > 0 ? true : false;
        }

        public async Task<PaginatedResponseDto<ProductDto>> GetAllProductsAsync(int pageNumber, int pageSize)
        {
            var query = _context.Products;
            var totalCount = await query.CountAsync();
             
            var products= await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                CreatedAt = p.Created
            }).ToListAsync();

            return new PaginatedResponseDto<ProductDto>
            {
                Data=products,
                TotalCount= totalCount,
                PageNumber=pageNumber,
                PageSize=pageSize
            };

        }
        public async Task<bool> DeleteProductAsync(int id, CancellationToken cancellationToken)
        {
            return await _context.Products.Where(e => e.Id == id).ExecuteDeleteAsync(cancellationToken) > 0;

        }

        public async Task<bool> UpdateProductAsync(int id, UpdateProductDto updateProductDto, CancellationToken cancellationToken)
        {
            return await _context.Products.Where(x => x.Id == id).ExecuteUpdateAsync(p => p
           .SetProperty(p => p.Name, p=>updateProductDto.Name?? p.Name)
           .SetProperty(p => p.Description, p=> updateProductDto.Description ??  p.Description), cancellationToken) > 0;
        }




    }
}
