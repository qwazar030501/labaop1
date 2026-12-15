using Microsoft.EntityFrameworkCore;
using Serilog;
using WarehouseInventory.Models.Entities;
using WarehouseInventory.Repositories.Data;
using WarehouseInventory.Repositories.Interfaces;

namespace WarehouseInventory.Repositories.Implementations
{
	public class MovementRepository : IMovementRepository
	{
		private readonly WarehouseContext _context;
		public MovementRepository(WarehouseContext context) => _context = context;

		public IReadOnlyList<Movement> GetAll() => _context.Movements.ToList();
		public IReadOnlyList<Movement> GetByMaterial(int materialId) => _context.Movements.Where(m => m.MaterialId == materialId).ToList();

		public void Add(Movement movement)
		{
			Log.Information("Новое движение: Материал {MatId}, Кол-во {Qty}", movement.MaterialId, movement.Quantity);
			_context.Movements.Add(movement);
			_context.SaveChanges();
		}
	}
}