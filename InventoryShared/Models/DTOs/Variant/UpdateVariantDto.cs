namespace InventoryShared.Models.DTOs.Variant
{
    public class UpdateVariantDto
    {
        public string? VariantName { get; set; }
        public List<string>? VariantOption { get; set; }
    }
}
