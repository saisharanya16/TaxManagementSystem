using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace TaxManagementSystem.Forms
{
    public class MainForm : Form
    {
        private TextBox txtName;
        private TextBox txtIncome;
        private ComboBox cmbCategory;
        private Button btnCalc;
        private Button btnSave;
        private Button btnLoad;
        private Button btnExport;
        private Label lblTax;
        private DataGridView grid;
        private decimal lastComputedTax = 0;

        public MainForm()
        {
            Text = "Tax Management System";
            Size = new Size(800, 600);
            StartPosition = FormStartPosition.CenterScreen;

            var lblName = new Label { Text = "Taxpayer Name:", Left = 10, Top = 15 };
            txtName = new TextBox { Left = 110, Top = 10, Width = 200 };

            var lblIncome = new Label { Text = "Income/Amount:", Left = 330, Top = 15 };
            txtIncome = new TextBox { Left = 430, Top = 10, Width = 120 };

            var lblCat = new Label { Text = "Category:", Left = 560, Top = 15 };
            cmbCategory = new ComboBox { Left = 630, Top = 10, Width = 140, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbCategory.Items.AddRange(new[] { "Salary", "Business", "GST" });
            cmbCategory.SelectedIndex = 0;

            btnCalc = new Button { Text = "Calculate", Left = 110, Top = 45, Width = 100 };
            btnCalc.Click += BtnCalc_Click;

            btnSave = new Button { Text = "Save Record", Left = 220, Top = 45, Width = 100 };
            btnSave.Click += BtnSave_Click;

            btnLoad = new Button { Text = "Load Records", Left = 330, Top = 45, Width = 100 };
            btnLoad.Click += BtnLoad_Click;

            btnExport = new Button { Text = "Export CSV", Left = 440, Top = 45, Width = 100 };
            btnExport.Click += BtnExport_Click;

            lblTax = new Label { Text = "Tax: 0.00", Left = 560, Top = 50, Width = 220, Font = new Font(FontFamily.GenericSansSerif, 10, FontStyle.Bold) };

            grid = new DataGridView { Left = 10, Top = 90, Width = 760, Height = 460, ReadOnly = true, AllowUserToAddRows = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect };

            Controls.AddRange(new Control[] { lblName, txtName, lblIncome, txtIncome, lblCat, cmbCategory, btnCalc, btnSave, btnLoad, btnExport, lblTax, grid });
        }

        private void BtnCalc_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtIncome.Text.Trim(), out var income))
            {
                MessageBox.Show("Invalid income amount.");
                return;
            }
            var category = cmbCategory.SelectedItem.ToString();
            var tax = ComputeTax(income, category);
            lastComputedTax = tax;
            lblTax.Text = $"Tax: {tax:C2}";
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            var name = txtName.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Enter taxpayer name.");
                return;
            }
            if (!decimal.TryParse(txtIncome.Text.Trim(), out var income))
            {
                MessageBox.Show("Invalid income amount.");
                return;
            }
            var category = cmbCategory.SelectedItem.ToString();
            var tax = lastComputedTax;
            try
            {
                DataAccess.SaveTaxRecord(name, income, category, tax);
                MessageBox.Show("Record saved.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Save failed: " + ex.Message);
            }
        }

        private void BtnLoad_Click(object sender, EventArgs e)
        {
            try
            {
                var dt = DataAccess.GetTaxRecords();
                grid.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Load failed: " + ex.Message);
            }
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            if (grid.DataSource == null)
            {
                MessageBox.Show("Load records first.");
                return;
            }
            var sfd = new SaveFileDialog { Filter = "CSV files|*.csv", FileName = "tax_records.csv" };
            if (sfd.ShowDialog() != DialogResult.OK) return;
            try
            {
                var dt = (DataTable)grid.DataSource;
                ExportToCsv(dt, sfd.FileName);
                MessageBox.Show("Exported to " + sfd.FileName);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Export failed: " + ex.Message);
            }
        }

        private void ExportToCsv(DataTable dt, string path)
        {
            var sb = new StringBuilder();
            for (int i = 0; i < dt.Columns.Count; i++)
            {
                if (i > 0) sb.Append(",");
                sb.Append(Escape(dt.Columns[i].ColumnName));
            }
            sb.AppendLine();
            foreach (DataRow row in dt.Rows)
            {
                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    if (i > 0) sb.Append(",");
                    sb.Append(Escape(row[i].ToString()));
                }
                sb.AppendLine();
            }
            File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
        }

        private string Escape(string s)
        {
            if (s.Contains(",") || s.Contains("\"") || s.Contains("\n"))
            {
                return "\"" + s.Replace("\"", "\"\"") + "\"";
            }
            return s;
        }

        private decimal ComputeTax(decimal income, string category)
        {
            switch (category)
            {
                case "Salary":
                    return ComputeSalaryTax(income);
                case "Business":
                    return Math.Round(income * 0.15m, 2);
                case "GST":
                    return Math.Round(income * 0.18m, 2);
                default:
                    return 0;
            }
        }

        private decimal ComputeSalaryTax(decimal income)
        {
            // Simple progressive slabs (example)
            decimal tax = 0;
            var remaining = income;
            if (remaining <= 250000) return 0;
            // 250001-500000 -> 5%
            if (remaining > 250000)
            {
                var slab = Math.Min(remaining - 250000, 250000);
                tax += slab * 0.05m;
            }
            // 500001-1000000 -> 10%
            if (remaining > 500000)
            {
                var slab = Math.Min(remaining - 500000, 500000);
                tax += slab * 0.10m;
            }
            // above 1,000,000 -> 20%
            if (remaining > 1000000)
            {
                var slab = remaining - 1000000;
                tax += slab * 0.20m;
            }
            return Math.Round(tax, 2);
        }
    }
}
