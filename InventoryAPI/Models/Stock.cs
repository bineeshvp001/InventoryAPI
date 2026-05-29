namespace InventoryAPI.Models
{
    public class Stock
    {
        public int Id { get; set; }
        public int SubVariantId { get; set; }
        public int Quantity { get; set; }

        public SubVariant SubVariant { get; set; }
    }
}
