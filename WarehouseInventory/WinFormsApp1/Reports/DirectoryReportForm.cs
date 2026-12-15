using System;
using System.Windows.Forms;
using WarehouseInventory.Repositories.Interfaces;
using WarehouseInventory.Reports.Reports;

namespace WinFormsApp1.Reports
{
    public class DirectoryReportForm : Form
    {
        private readonly IMaterialRepository _materialRepo;
        private readonly IProductRepository _productRepo;

        private readonly CheckBox _cbMaterials = new() { Text = "Материалы", Checked = true };
        private readonly CheckBox _cbProducts = new() { Text = "Продукция", Checked = true };
        private readonly Button _btnSave = new() { Text = "Сформировать Word" };

        public DirectoryReportForm(IMaterialRepository materialRepo, IProductRepository productRepo)
        {
            _materialRepo = materialRepo;
            _productRepo = productRepo;

            Text = "Отчёт 1: Справочники (Word)";
            Width = 400; Height = 200;
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            var panel = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(10) };
            panel.Controls.Add(_cbMaterials);
            panel.Controls.Add(_cbProducts);
            panel.Controls.Add(_btnSave);
            Controls.Add(panel);

            _btnSave.Click += OnSave;
        }

        private void OnSave(object? sender, EventArgs e)
        {
            using var sfd = new SaveFileDialog
            {
                Filter = "Word документ (*.docx)|*.docx",
                FileName = "Справочники.docx"
            };
            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                var report = new DirectoryWordReport(_materialRepo, _productRepo);
                report.Build(sfd.FileName, _cbMaterials.Checked, _cbProducts.Checked);
                MessageBox.Show("Отчёт сохранён: " + sfd.FileName, "Готово");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}