using Microsoft.EntityFrameworkCore;
using Serilog;
using WarehouseInventory.Models.Entities;
using WarehouseInventory.Repositories.Data;
using WarehouseInventory.Repositories.Interfaces;

namespace WarehouseInventory.Repositories.Implementations
{
	public class MaterialRepository : IMaterialRepository
	{
		private readonly WarehouseContext _context;
		public MaterialRepository(WarehouseContext context) => _context = context;

		public IReadOnlyList<Material> GetAll() => _context.Materials.ToList();
		public Material? GetById(int id) => _context.Materials.Find(id);

		public void Add(Material material)
		{
			Log.Information("Добавление материала: {Name}", material.Name);
			_context.Materials.Add(material);
			_context.SaveChanges();
		}

		public void Update(Material material)
		{
			Log.Information("Обновление материала: {Name}", material.Name);
			_context.Materials.Update(material);
			_context.SaveChanges();
		}

		public void Delete(int id)
		{
			var m = _context.Materials.Find(id);
			if (m != null)
			{
				Log.Information("Удаление материала: {Name}", m.Name);
				_context.Materials.Remove(m);
				_context.SaveChanges();
			}
		}
	}
}