using System.ComponentModel.DataAnnotations;

namespace InventoryShared.Models.DTOs.VariantMaster
{
    public class CreateVariantMasterDto
    {
        [Required(ErrorMessage = "Variant name is required")]
        [MaxLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
        public string Name { get; set; } = string.Empty;
    }

    public class VariantMasterDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
    public class UpdateVariantMasterDto
    {
        [MaxLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
        public string? Name { get; set; }
    }
}
