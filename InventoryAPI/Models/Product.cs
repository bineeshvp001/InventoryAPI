namespace InventoryAPI.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }=string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime Created { get; set; } = DateTime.UtcNow;

        public ICollection<Variant> Variants { get; set; }
        public ICollection<SubVariant> SubVariants { get; set; }
    }
}
