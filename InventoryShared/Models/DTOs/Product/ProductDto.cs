namespace InventoryShared.Models.DTOs.Product
{
    public class ProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
        //public List<string> SubVariants { get; set; }  // "Shirt / S / Red"
    }
}
