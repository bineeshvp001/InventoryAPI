using System.ComponentModel.DataAnnotations;

namespace InventoryShared.Models.DTOs.Product
{
    public class CreateProductDto
    {
        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;
        [MaxLength(100)]
        public string Description { get; set; } = string.Empty;
    }
}
