using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using System;
using System.Collections.Generic;
using System.Linq;

namespace WarehouseInventory.Reports.Builders
{
    /// <summary>Пошаговый строитель Excel-документа (.xlsx).</summary>
    public class ExcelBuilder
    {
        private readonly List<Row> _rows = new();
        private uint _rowIndex = 1;

        public ExcelBuilder AddTitle(string text)
        {
            var cell = CreateCell(text, bold: true, fontSize: 14);
            _rows.Add(new Row(cell) { RowIndex = _rowIndex++ });
            return this;
        }

        public ExcelBuilder AddText(string text)
        {
            var cell = CreateCell(text);
            _rows.Add(new Row(cell) { RowIndex = _rowIndex++ });
            return this;
        }

        public ExcelBuilder AddTable(IReadOnlyList<string> headers,
                                     IReadOnlyList<IReadOnlyList<string>> rows,
                                     bool addTotalRow = false,
                                     string[]? totalValues = null)
        {
            if (headers == null || headers.Count == 0)
                throw new ArgumentException("Заголовки таблицы не заданы.", nameof(headers));

            // Валидация колонок: все строки должны иметь одинаковую длину
            foreach (var r in rows)
            {
                if (r.Count != headers.Count)
                    throw new InvalidOperationException("Количество колонок в строке не совпадает с заголовком.");
            }

            // Заголовок
            var headerCells = headers.Select(h => CreateCell(h, bold: true)).ToArray();
            _rows.Add(new Row(headerCells) { RowIndex = _rowIndex++ });

            // Данные — LINQ .Select() + .Skip()
            foreach (var row in rows.Select(r => r))
            {
                var cells = row.Select(v => CreateCell(v)).ToArray();
                _rows.Add(new Row(cells) { RowIndex = _rowIndex++ });
            }

            // Строка «Итого»
            if (addTotalRow && totalValues != null)
            {
                var totalCells = totalValues.Select(v => CreateCell(v, bold: true)).ToArray();
                _rows.Add(new Row(totalCells) { RowIndex = _rowIndex++ });
            }

            return this;
        }

        private static Cell CreateCell(string text, bool bold = false, int fontSize = 11)
        {
            var cell = new Cell(new InlineString(new Text(text)))
            {
                DataType = CellValues.InlineString
            };

            if (bold)
            {
                cell.StyleIndex = 1;
            }
            return cell;
        }

        public void Save(string filePath)
        {
            using var document = SpreadsheetDocument.Create(filePath, SpreadsheetDocumentType.Workbook);
            var workbookPart = document.AddWorkbookPart();
            workbookPart.Workbook = new Workbook();

            var worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
            var sheetData = new SheetData(_rows);
            worksheetPart.Worksheet = new Worksheet(sheetData);

            // Стили (жирный шрифт)
            var stylesPart = workbookPart.AddNewPart<WorkbookStylesPart>();
            stylesPart.Stylesheet = CreateStylesheet();
            stylesPart.Stylesheet.Save();

            var sheets = workbookPart.Workbook.AppendChild(new Sheets());
            sheets.Append(new Sheet
            {
                Id = workbookPart.GetIdOfPart(worksheetPart),
                SheetId = 1,
                Name = "Отчёт"
            });

            workbookPart.Workbook.Save();
        }

        private static Stylesheet CreateStylesheet()
        {
            var fonts = new Fonts(
                new Font(), // 0 — обычный
                new Font(new Bold()) // 1 — жирный
            );

            var fills = new Fills(
                new Fill(new PatternFill { PatternType = PatternValues.None }),
                new Fill(new PatternFill { PatternType = PatternValues.Gray125 })
            );

            var borders = new Borders(new Border());

            var cellStyleFormats = new CellStyleFormats(new CellFormat());
            var cellFormats = new CellFormats(
                new CellFormat { FontId = 0 },
                new CellFormat { FontId = 1 }
            );

            return new Stylesheet(fonts, fills, borders, cellStyleFormats, cellFormats);
        }
    }
}