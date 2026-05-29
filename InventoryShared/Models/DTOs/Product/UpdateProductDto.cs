using System.ComponentModel.DataAnnotations;

namespace InventoryShared.Models.DTOs.Product
{
    public class UpdateProductDto
    {
        [MaxLength(100)]
        public string? Name { get; set; }
        [MaxLength(100)]
        public string? Description { get; set; }
    }
}
