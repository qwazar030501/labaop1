using Microsoft.EntityFrameworkCore;
using Serilog;
using WarehouseInventory.Models.Entities;
using WarehouseInventory.Repositories.Data;
using WarehouseInventory.Repositories.Interfaces;

namespace WarehouseInventory.Repositories.Implementations
{
	public class PurchaseRequestRepository : IPurchaseRequestRepository
	{
		private readonly WarehouseContext _context;
		public PurchaseRequestRepository(WarehouseContext context) => _context = context;

		public IReadOnlyList<PurchaseRequest> GetAll() => _context.PurchaseRequests.ToList();

		public void Add(PurchaseRequest request)
		{
			Log.Information("Создана заявка на пополнение для материала {MatId}", request.MaterialId);
			_context.PurchaseRequests.Add(request); _context.SaveChanges();
		}

		public void MarkProcessed(int id)
		{
			var r = _context.PurchaseRequests.Find(id);
			if (r != null)
			{
				r.IsProcessed = true;
				r.ProcessedAt = DateTime.Now;
				_context.SaveChanges();
				Log.Information("Заявка {Id} обработана", id);
			}
		}
	}
}