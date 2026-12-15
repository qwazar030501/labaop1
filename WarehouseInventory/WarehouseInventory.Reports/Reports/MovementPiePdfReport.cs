using Serilog;
using WarehouseInventory.Models.Enums;
using WarehouseInventory.Repositories.Interfaces;
using WarehouseInventory.Reports.Builders;
using System;
using System.Collections.Generic;
using System.Linq;

namespace WarehouseInventory.Reports.Reports
{
    /// <summary>Отчёт 3: круговая диаграмма движений на дату в PDF.</summary>
    public class MovementPiePdfReport
    {
        private readonly IMaterialRepository _materialRepo;
        private readonly IMovementRepository _movementRepo;

        public MovementPiePdfReport(IMaterialRepository materialRepo, IMovementRepository movementRepo)
        {
            _materialRepo = materialRepo;
            _movementRepo = movementRepo;
        }

        public void Build(string filePath, DateTime date)
        {
            Log.Information("Формирование PDF-диаграммы на дату {Date:dd.MM.yyyy}", date);

            var movements = _movementRepo.GetAll()
                .Where(m => m.Date.Date == date.Date)
                .ToList();

            var materials = _materialRepo.GetAll().ToDictionary(m => m.Id, m => m.Name);

            // LINQ: группировка по типу движения
            var grouped = movements
                .GroupBy(m => m.Type)
                .Select(g => new
                {
                    TypeName = g.Key switch
                    {
                        MovementType.Income => "Приход",
                        MovementType.Expense => "Расход",
                        MovementType.ScrapReturn => "Возврат брака",
                        _ => g.Key.ToString()
                    },
                    Total = g.Sum(x => x.Quantity)
                })
                .ToList();

            var categories = grouped.Select(g => g.TypeName).ToList();
            var values = grouped.Select(g => (double)g.Total).ToList();

            var builder = new PdfBuilder();
            builder.AddTitle("Движение материалов на дату");
            builder.AddText($"Дата: {date:dd.MM.yyyy}");
            builder.AddText($"Всего операций: {movements.Count}");

            if (categories.Count > 0)
                builder.AddPieChart("Распределение по типам движения", categories, values);
            else
                builder.AddText("За выбранную дату движений нет.");

            builder.Save(filePath);
            Log.Information("PDF-отчёт сохранён: {Path}", filePath);
        }
    }
}