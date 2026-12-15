using Microsoft.EntityFrameworkCore;
using Serilog;
using WarehouseInventory.Models.Entities;
using WarehouseInventory.Repositories.Data;
using WarehouseInventory.Repositories.Interfaces;

namespace WarehouseInventory.Repositories.Implementations
{
	public class ProductMaterialRepository : IProductMaterialRepository
	{
		private readonly WarehouseContext _context;
		public ProductMaterialRepository(WarehouseContext context) => _context = context;

		public IReadOnlyList<ProductMaterial> GetAll() => _context.ProductMaterials.ToList();
		public IReadOnlyList<ProductMaterial> GetByProduct(int productId) => _context.ProductMaterials.Where(pm => pm.ProductId == productId).ToList();

		public void Add(ProductMaterial link)
		{
			using var transaction = _context.Database.BeginTransaction();
			try
			{
				Log.Information("Добавление связи M:M (Продукт {P}, Материал {M})", link.ProductId, link.MaterialId);
				_context.ProductMaterials.Add(link);
				_context.SaveChanges();
				transaction.Commit();
			}
			catch (Exception ex)
			{
				transaction.Rollback();
				Log.Error(ex, "Ошибка при добавлении связи M:M");
				throw;
			}
		}

		public void Delete(int productId, int materialId)
		{
			var link = _context.ProductMaterials.FirstOrDefault(pm => pm.ProductId == productId && pm.MaterialId == materialId);
			if (link != null) { _context.ProductMaterials.Remove(link); _context.SaveChanges(); }
		}
	}
}