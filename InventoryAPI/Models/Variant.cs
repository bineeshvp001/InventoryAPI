namespace InventoryAPI.Models
{
    public class Variant
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public int VariantMasterId { get; set; }

        public Product Product { get; set; }
        public VariantMaster VariantMaster { get; set; }
        public ICollection<VariantOption> VariantOptions { get; set; }
    }
}
