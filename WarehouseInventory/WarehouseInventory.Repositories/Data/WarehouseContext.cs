using Microsoft.EntityFrameworkCore;
using WarehouseInventory.Models.Entities;

namespace WarehouseInventory.Repositories.Data
{
	public class WarehouseContext : DbContext
	{
		public DbSet<Material> Materials { get; set; }
		public DbSet<Product> Products { get; set; }
		public DbSet<Movement> Movements { get; set; }
		public DbSet<PurchaseRequest> PurchaseRequests { get; set; }
		public DbSet<ProductMaterial> ProductMaterials { get; set; }

		protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
		{
			optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=WarehouseDb;Username=postgres;Password=postgres");
		}

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			modelBuilder.Entity<ProductMaterial>()
				.HasKey(pm => new { pm.ProductId, pm.MaterialId });

			modelBuilder.Entity<ProductMaterial>()
				.HasOne<Product>().WithMany().HasForeignKey(pm => pm.ProductId);

			modelBuilder.Entity<ProductMaterial>()
				.HasOne<Material>().WithMany().HasForeignKey(pm => pm.MaterialId);
		}
	}
}