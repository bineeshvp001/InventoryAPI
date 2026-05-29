namespace InventoryAPI.Models
{
    public class VariantMaster
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public ICollection<Variant> Variants { get; set; } = new List<Variant>();
    }
}
