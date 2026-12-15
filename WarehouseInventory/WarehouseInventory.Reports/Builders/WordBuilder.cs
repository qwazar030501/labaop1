using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using System;
using System.Collections.Generic;
using System.Linq;

namespace WarehouseInventory.Reports.Builders
{
    /// <summary>Пошаговый строитель документа Word (.docx).</summary>
    public class WordBuilder
    {
        private readonly Body _body = new();

        public WordBuilder AddTitle(string text)
        {
            var paragraph = new Paragraph(
                new ParagraphProperties(new Justification { Val = JustificationValues.Center }),
                new Run(
                    new RunProperties(new Bold(), new FontSize { Val = "32" }),
                    new Text(text)));
            _body.Append(paragraph);
            return this;
        }

        public WordBuilder AddText(string text)
        {
            var paragraph = new Paragraph(new Run(new Text(text)));
            _body.Append(paragraph);
            return this;
        }

        public WordBuilder AddTable(IReadOnlyList<string> headers,
                                    IReadOnlyList<IReadOnlyList<string>> rows,
                                    int[] widths)
        {
            var table = new Table();
            var tableProperties = new TableProperties(
                new TableBorders(
                    new TopBorder { Val = BorderValues.Single, Size = 4 },
                    new BottomBorder { Val = BorderValues.Single, Size = 4 },
                    new LeftBorder { Val = BorderValues.Single, Size = 4 },
                    new RightBorder { Val = BorderValues.Single, Size = 4 },
                    new InsideHorizontalBorder { Val = BorderValues.Single, Size = 4 },
                    new InsideVerticalBorder { Val = BorderValues.Single, Size = 4 }));
            table.AppendChild(tableProperties);

            // Заголовок таблицы
            var headerRow = new TableRow();
            for (int i = 0; i < headers.Count; i++)
            {
                headerRow.Append(CreateCell(headers[i], widths.ElementAtOrDefault(i) ?? 2000, bold: true));
            }
            table.Append(headerRow);

            // Строки данных — LINQ .Select() для проекции
            foreach (var row in rows.Select(r => r))
            {
                var tableRow = new TableRow();
                for (int i = 0; i < row.Count; i++)
                {
                    tableRow.Append(CreateCell(row[i], widths.ElementAtOrDefault(i) ?? 2000));
                }
                table.Append(tableRow);
            }

            _body.Append(table);
            return this;
        }

        private static TableCell CreateCell(string text, int width, bool bold = false)
        {
            var cell = new TableCell(new TableCellProperties(
                new TableCellWidth { Type = TableWidthUnitValues.Dxa, Width = width.ToString() }));

            var run = new Run(new Text(text));
            if (bold) run.PrependChild(new RunProperties(new Bold()));

            cell.Append(new Paragraph(run));
            return cell;
        }

        public void Save(string filePath)
        {
            using var document = WordprocessingDocument.Create(filePath, WordprocessingDocumentType.Document);
            var mainPart = document.AddMainDocumentPart();
            mainPart.Document = new Document(_body);
            mainPart.Document.Save();
        }
    }
}