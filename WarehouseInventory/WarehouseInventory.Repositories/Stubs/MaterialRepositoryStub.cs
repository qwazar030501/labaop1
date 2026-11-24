using System;
using System.Collections.Generic;
using System.Linq;
using WarehouseInventory.Models.Entities;
using WarehouseInventory.Models.Enums;
using WarehouseInventory.Repositories.Interfaces;

namespace WarehouseInventory.Repositories.Stubs
{
    public class MaterialRepositoryStub : IMaterialRepository
    {
        private readonly List<Material> _items = new();
        private int _nextId = 4;

        public IReadOnlyList<Material> GetAll() => _items.ToList();
        public Material? GetById(int id) => _items.FirstOrDefault(m => m.Id == id);

        public void Add(Material material)
        {
        }

        public void Update(Material material)
        {
            if (_items.Any(m => m.Id != material.Id && string.Equals(m.Name, material.Name, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("Материал с таким названием уже существует.");

            var index = _items.FindIndex(m => m.Id == material.Id);
            if (index >= 0) _items[index] = material;
        }

        public void Delete(int id) => _items.RemoveAll(m => m.Id == id);
    }
}