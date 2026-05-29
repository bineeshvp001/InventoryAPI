using InventoryAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryAPI.Data
{
    public class ApiDbContext : DbContext
    {
        public ApiDbContext(DbContextOptions<ApiDbContext> options) : base(options)
        {

        }
        public DbSet<Product> Products { get; set; }
        public DbSet<Variant> Variants { get; set; }
        public DbSet<VariantOption> VariantOptions { get; set; }
        public DbSet<SubVariant> SubVariants { get; set; }
        public DbSet<Stock> Stocks { get; set; }
        public DbSet<VariantMaster> VariantMasters { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>()
            .HasMany(p => p.Variants)
            .WithOne(v => v.Product)
            .HasForeignKey(v => v.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Variant>()
                .HasMany(v => v.VariantOptions)
                .WithOne(o => o.Variant)
                .HasForeignKey(o => o.VariantId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Product>()
                .HasMany(p => p.SubVariants)
                .WithOne(s => s.Product)
                .HasForeignKey(s => s.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<SubVariant>()
                .HasOne(s => s.Stock)
                .WithOne(st => st.SubVariant)
                .HasForeignKey<Stock>(st => st.SubVariantId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
