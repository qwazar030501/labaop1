using System;
using System.Collections.Generic;
using System.Linq;
using WarehouseInventory.Models.Entities;
using WarehouseInventory.Models.Enums;
using WarehouseInventory.Repositories.Interfaces;

namespace WarehouseInventory.Repositories.Stubs
{
    public class MovementRepositoryStub : IMovementRepository
    {
        private readonly List<Movement> _items = new();
        private int _nextId = 4;

        public IReadOnlyList<Movement> GetAll() => _items.ToList();
        public IReadOnlyList<Movement> GetByMaterial(int materialId) => _items.Where(m => m.MaterialId == materialId).ToList();

        public void Add(Movement movement)
        {
        }
    }
}