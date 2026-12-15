using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Shapes.Charts;
using MigraDoc.DocumentObjectModel.Tables;
using MigraDoc.Rendering;
using System.Collections.Generic;
using System.Linq;

namespace WarehouseInventory.Reports.Builders
{
    /// <summary>Пошаговый строитель PDF-документа с круговой диаграммой.</summary>
    public class PdfBuilder
    {
        private readonly Document _document = new();
        private readonly Section _section;

        public PdfBuilder()
        {
            _document.Info.Title = "Отчёт";
            _section = _document.AddSection();
            _section.PageSetup.TopMargin = Unit.FromCentimeter(2);
            _section.PageSetup.BottomMargin = Unit.FromCentimeter(2);
        }

        public PdfBuilder AddTitle(string text)
        {
            var paragraph = _section.AddParagraph(text);
            paragraph.Format.Font.Size = 18;
            paragraph.Format.Font.Bold = true;
            paragraph.Format.Alignment = ParagraphAlignment.Center;
            paragraph.Format.SpaceAfter = Unit.FromCentimeter(0.5);
            return this;
        }

        public PdfBuilder AddText(string text)
        {
            var paragraph = _section.AddParagraph(text);
            paragraph.Format.Font.Size = 11;
            paragraph.Format.SpaceAfter = Unit.FromCentimeter(0.3);
            return this;
        }

        /// <summary>Круговая диаграмма: значения по категориям.</summary>
        public PdfBuilder AddPieChart(string title,
                                      IReadOnlyList<string> categories,
                                      IReadOnlyList<double> values)
        {
            var chart = _section.AddChart(ChartType.Pie);
            chart.Title = title;
            chart.Width = Unit.FromCentimeter(15);
            chart.Height = Unit.FromCentimeter(10);

            var series = chart.SeriesCollection.AddSeries();
            series.Add(values.Select(v => v).ToArray());

            var xSeries = chart.XValues.AddXSeries();
            xSeries.Add(categories.Select(c => c).ToArray());

            return this;
        }

        public void Save(string filePath)
        {
            var renderer = new PdfDocumentRenderer
            {
                Document = _document
            };
            renderer.RenderDocument();
            renderer.PdfDocument.Save(filePath);
        }
    }
}