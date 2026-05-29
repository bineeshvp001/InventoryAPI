namespace InventoryAPI.Models
{
    public class SubVariant
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string SubVariantName { get; set; } = string.Empty;
        public Product Product { get; set; }
        public Stock Stock { get; set; }
    }
}
