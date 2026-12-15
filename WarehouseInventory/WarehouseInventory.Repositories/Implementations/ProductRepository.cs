using Microsoft.EntityFrameworkCore;
using Serilog;
using WarehouseInventory.Models.Entities;
using WarehouseInventory.Repositories.Data;
using WarehouseInventory.Repositories.Interfaces;

namespace WarehouseInventory.Repositories.Implementations
{
	public class ProductRepository : IProductRepository
	{
		private readonly WarehouseContext _context;
		public ProductRepository(WarehouseContext context) => _context = context;

		public IReadOnlyList<Product> GetAll() => _context.Products.ToList();
		public Product? GetById(int id) => _context.Products.Find(id);

		public void Add(Product product)
		{
			Log.Information("Добавление продукции: {Name}", product.Name);
			_context.Products.Add(product); _context.SaveChanges();
		}

		public void Update(Product product)
		{
			Log.Information("Обновление продукции: {Name}", product.Name);
			_context.Products.Update(product); _context.SaveChanges();
		}

		public void Delete(int id)
		{
			var p = _context.Products.Find(id);
			if (p != null)
			{
				Log.Information("Удаление продукции: {Name}", p.Name);
				_context.Products.Remove(p); _context.SaveChanges();
			}
		}
	}
}