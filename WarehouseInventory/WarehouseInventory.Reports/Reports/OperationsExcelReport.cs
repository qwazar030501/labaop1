using Serilog;
using WarehouseInventory.Repositories.Interfaces;
using WarehouseInventory.Reports.Builders;
using System;
using System.Collections.Generic;
using System.Linq;

namespace WarehouseInventory.Reports.Reports
{
    /// <summary>Отчёт 2: операции за период в Excel (Материал + Движение).</summary>
    public class OperationsExcelReport
    {
        private readonly IMaterialRepository _materialRepo;
        private readonly IMovementRepository _movementRepo;

        public OperationsExcelReport(IMaterialRepository materialRepo, IMovementRepository movementRepo)
        {
            _materialRepo = materialRepo;
            _movementRepo = movementRepo;
        }

        public void Build(string filePath, DateTime from, DateTime to)
        {
            Log.Information("Формирование Excel-отчёта за период {From:dd.MM.yyyy} - {To:dd.MM.yyyy}", from, to);

            // LINQ: фильтрация по дате, группировка по материалу
            var movements = _movementRepo.GetAll()
                .Where(m => m.Date >= from && m.Date <= to)
                .ToList();

            var materials = _materialRepo.GetAll().ToDictionary(m => m.Id, m => m.Name);

            var grouped = movements
                .GroupBy(m => m.MaterialId)
                .Select(g => new
                {
                    MaterialName = materials.TryGetValue(g.Key, out var name) ? name : $"#{g.Key}",
                    Income = g.Where(x => x.Type == Models.Enums.MovementType.Income).Sum(x => x.Quantity),
                    Expense = g.Where(x => x.Type == Models.Enums.MovementType.Expense).Sum(x => x.Quantity),
                    Scrap = g.Where(x => x.Type == Models.Enums.MovementType.ScrapReturn).Sum(x => x.Quantity),
                    Total = g.Sum(x => x.Quantity)
                })
                .ToList();

            var builder = new ExcelBuilder();
            builder.AddTitle("Отчёт по движению материалов");
            builder.AddText($"Период: {from:dd.MM.yyyy} — {to:dd.MM.yyyy}");
            builder.AddText("");

            var headers = new[] { "Материал", "Приход", "Расход", "Возврат брака", "Итого" };
            var rows = grouped
                .Select(g => (IReadOnlyList<string>)new List<string>
                {
                    g.MaterialName,
                    g.Income.ToString(),
                    g.Expense.ToString(),
                    g.Scrap.ToString(),
                    g.Total.ToString()
                })
                .ToList();

            var totalIncome = grouped.Sum(g => g.Income);
            var totalExpense = grouped.Sum(g => g.Expense);
            var totalScrap = grouped.Sum(g => g.Scrap);
            var totalAll = grouped.Sum(g => g.Total);

            var totals = new[]
            {
                "ИТОГО",
                totalIncome.ToString(),
                totalExpense.ToString(),
                totalScrap.ToString(),
                totalAll.ToString()
            };

            builder.AddTable(headers, rows, addTotalRow: true, totalValues: totals);
            builder.Save(filePath);

            Log.Information("Excel-отчёт сохранён: {Path}", filePath);
        }
    }
}