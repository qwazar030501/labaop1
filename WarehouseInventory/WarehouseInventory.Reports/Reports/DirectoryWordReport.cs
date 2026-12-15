using Serilog;
using WarehouseInventory.Models.Entities;
using WarehouseInventory.Repositories.Interfaces;
using WarehouseInventory.Reports.Builders;

namespace WarehouseInventory.Reports.Reports
{
    /// <summary>Отчёт 1: выгрузка справочников в Word.</summary>
    public class DirectoryWordReport
    {
        private readonly IMaterialRepository _materialRepo;
        private readonly IProductRepository _productRepo;

        public DirectoryWordReport(IMaterialRepository materialRepo, IProductRepository productRepo)
        {
            _materialRepo = materialRepo;
            _productRepo = productRepo;
        }

        public void Build(string filePath, bool includeMaterials, bool includeProducts)
        {
            Log.Information("Формирование Word-отчёта. Материалы: {M}, Продукция: {P}",
                includeMaterials, includeProducts);

            var builder = new WordBuilder();
            builder.AddTitle("Выгрузка справочников");

            if (includeMaterials)
            {
                var materials = _materialRepo.GetAll();
                builder.AddText($"Материалы (всего: {materials.Count})");

                var headers = new[] { "Название", "Категория", "Ед. изм.", "Мин. остаток", "Остаток" };
                var rows = materials
                    .Select(m => (IReadOnlyList<string>)new List<string>
                    {
                        m.Name,
                        m.Category.ToString(),
                        m.Unit,
                        m.MinStock.ToString(),
                        m.CurrentStock.ToString()
                    })
                    .ToList();

                builder.AddTable(headers, rows, new[] { 3000, 2000, 1500, 2000, 2000 });
            }

            if (includeProducts)
            {
                var products = _productRepo.GetAll();
                builder.AddText($"Продукция (всего: {products.Count})");

                var headers = new[] { "Название", "Выпуск за цикл" };
                var rows = products
                    .Select(p => (IReadOnlyList<string>)new List<string>
                    {
                        p.Name,
                        p.OutputPerCycle.ToString()
                    })
                    .ToList();

                builder.AddTable(headers, rows, new[] { 4000, 3000 });
            }

            builder.Save(filePath);
            Log.Information("Word-отчёт сохранён: {Path}", filePath);
        }
    }
}