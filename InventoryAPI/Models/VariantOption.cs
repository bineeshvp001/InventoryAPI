namespace InventoryAPI.Models
{
    public class VariantOption
    {
        public int Id { get; set; }
        public int VariantId { get; set; }
        public string Value { get; set; } = string.Empty;

        public Variant Variant { get; set; }
    }
}
