using System.ComponentModel.DataAnnotations;

namespace InventoryShared.Models.DTOs.Variant
{
    public class CreateVariantDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Please select a product")]
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Please select a variant")]
        public string VariantName { get; set; } = string.Empty;

        public List<string> VariantOption { get; set; } = new();
    }
}
