using System.Data;
using Tyuiu.MedvedevaPI.Sprint7.Project.V5.Lib;

namespace Tyuiu.MedvedevaPI.Sprint7.Project.V5
{
    public partial class FormMain_MPI : Form
    {
        private readonly DataService ds = new DataService();
        private DataTable allTable = new DataTable();
        private DataTable viewTable = new DataTable();
        private string currentPath = "";
        private bool isLoading = true;

        public FormMain_MPI()
        {
            InitializeComponent();
            LoadIcons();
            comboBoxSort_MPI.SelectedIndex = 0;
            comboBoxSupplier_MPI.SelectedIndex = 0;
            isLoading = false;

            string defaultCsv = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Wholesale.csv");
            if (File.Exists(defaultCsv))
            {
                LoadCsv(defaultCsv);
            }
            else
            {
                allTable = ds.CreateEmptyTable();
                RefreshSuppliers();
                ApplyView();
            }
        }

        private Image? LoadIcon(string fileName)
        {
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Icons", fileName);
            if (!File.Exists(path)) return null;
            using Image raw = Image.FromFile(path);
            return new Bitmap(raw, new Size(16, 16));
        }

        private void LoadIcons()
        {
            toolBtnOpen_MPI.Image = LoadIcon("folder_table.png");
            toolBtnSave_MPI.Image = LoadIcon("disk.png");
            toolBtnAdd_MPI.Image = LoadIcon("add.png");
            toolBtnEdit_MPI.Image = LoadIcon("pencil.png");
            toolBtnDelete_MPI.Image = LoadIcon("delete.png");
            toolBtnChart_MPI.Image = LoadIcon("chart_bar.png");
            toolBtnGuide_MPI.Image = LoadIcon("page_white_text.png");
            toolBtnAbout_MPI.Image = LoadIcon("information.png");
            buttonSearch_MPI.Image = LoadIcon("magnifier.png");
            buttonReset_MPI.Image = LoadIcon("arrow_refresh.png");
            menuOpen_MPI.Image = LoadIcon("folder_table.png");
            menuSave_MPI.Image = LoadIcon("disk.png");
            menuExit_MPI.Image = LoadIcon("door_out.png");
            menuAdd_MPI.Image = LoadIcon("add.png");
            menuEdit_MPI.Image = LoadIcon("pencil.png");
            menuDelete_MPI.Image = LoadIcon("delete.png");
            menuChart_MPI.Image = LoadIcon("chart_bar.png");
            menuReset_MPI.Image = LoadIcon("arrow_refresh.png");
            menuGuide_MPI.Image = LoadIcon("help.png");
            menuAbout_MPI.Image = LoadIcon("information.png");
        }

        private void LoadCsv(string path)
        {
            try
            {
                allTable = ds.LoadCsv(path);
                currentPath = path;
                RefreshSuppliers();
                ApplyView();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки файла:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshSuppliers()
        {
            string prev = comboBoxSupplier_MPI.SelectedItem?.ToString() ?? "Все";
            isLoading = true;
            comboBoxSupplier_MPI.Items.Clear();
            comboBoxSupplier_MPI.Items.Add("Все");
            if (allTable.Columns.Contains("ФИО поставщика"))
            {
                foreach (string sup in allTable.AsEnumerable()
                    .Select(r => r["ФИО поставщика"]?.ToString() ?? "")
                    .Where(s => !string.IsNullOrWhiteSpace(s))
                    .Distinct()
                    .OrderBy(s => s))
                {
                    comboBoxSupplier_MPI.Items.Add(sup);
                }
            }
            comboBoxSupplier_MPI.SelectedItem = comboBoxSupplier_MPI.Items.Contains(prev) ? prev : "Все";
            isLoading = false;
        }

        private void ApplyView()
        {
            if (isLoading) return;
            string search = textBoxSearch_MPI.Text;
            string supplier = comboBoxSupplier_MPI.SelectedItem?.ToString() ?? "Все";
            string sortOpt = comboBoxSort_MPI.SelectedItem?.ToString() ?? "Без сортировки";

            viewTable = ds.ApplyFilterAndSort(allTable, search, supplier, sortOpt);
            dataGridViewGoods_MPI.DataSource = viewTable;

            WholesaleStats st = ds.CalculateStats(viewTable);
            labelStatsSummary_MPI.Text =
                $"Записей: {st.Count}     Остаток: {st.TotalStock} шт.     " +
                $"Стоимость склада: {st.TotalValue:#,0.##} руб.     " +
                $"Средняя цена: {st.AveragePrice:#,0.##} руб.     " +
                $"Мин.: {st.MinPrice:#,0.##} руб.     Макс.: {st.MaxPrice:#,0.##} руб.";
        }

        private void OpenCsvAction(object sender, EventArgs e)
        {
            if (openFileDialogCsv_MPI.ShowDialog() == DialogResult.OK)
            {
                LoadCsv(openFileDialogCsv_MPI.FileName);
            }
        }

        private void SaveCsvAction(object sender, EventArgs e)
        {
            saveFileDialogCsv_MPI.FileName = string.IsNullOrEmpty(currentPath) ? "Wholesale.csv" : Path.GetFileName(currentPath);
            if (saveFileDialogCsv_MPI.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    ds.SaveCsv(saveFileDialogCsv_MPI.FileName, allTable);
                    currentPath = saveFileDialogCsv_MPI.FileName;
                    MessageBox.Show("Данные успешно сохранены.", "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка сохранения:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void AddAction(object sender, EventArgs e)
        {
            using FormRecord_MPI dlg = new FormRecord_MPI();
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                DataRow row = allTable.NewRow();
                for (int i = 0; i < Math.Min(allTable.Columns.Count, dlg.Values.Length); i++)
                    row[i] = dlg.Values[i];
                allTable.Rows.Add(row);
                RefreshSuppliers();
                ApplyView();
            }
        }

        private DataRow? FindSelectedSourceRow()
        {
            if (dataGridViewGoods_MPI.CurrentRow?.DataBoundItem is not DataRowView drv) return null;
            string code = drv.Row[0]?.ToString() ?? "";
            string name = drv.Row[1]?.ToString() ?? "";
            return allTable.AsEnumerable().FirstOrDefault(r =>
                r[0]?.ToString() == code && r[1]?.ToString() == name);
        }

        private void EditAction(object sender, EventArgs e)
        {
            DataRow? target = FindSelectedSourceRow();
            if (target == null)
            {
                MessageBox.Show("Выберите запись для редактирования.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using FormRecord_MPI dlg = new FormRecord_MPI(target);
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                for (int i = 0; i < Math.Min(allTable.Columns.Count, dlg.Values.Length); i++)
                    target[i] = dlg.Values[i];
                RefreshSuppliers();
                ApplyView();
            }
        }

        private void DeleteAction(object sender, EventArgs e)
        {
            DataRow? target = FindSelectedSourceRow();
            if (target == null)
            {
                MessageBox.Show("Выберите запись для удаления.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Удалить товар «{target[1]}» ({target[0]})?",
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                allTable.Rows.Remove(target);
                RefreshSuppliers();
                ApplyView();
            }
        }

        private void SearchAction(object sender, EventArgs e) => ApplyView();

        private void ResetAction(object sender, EventArgs e)
        {
            isLoading = true;
            textBoxSearch_MPI.Text = "";
            comboBoxSupplier_MPI.SelectedIndex = 0;
            comboBoxSort_MPI.SelectedIndex = 0;
            isLoading = false;
            ApplyView();
        }

        private void ChartAction(object sender, EventArgs e)
        {
            using FormChart_MPI dlg = new FormChart_MPI(viewTable);
            dlg.ShowDialog(this);
        }

        private void GuideAction(object sender, EventArgs e)
        {
            using FormGuide_MPI dlg = new FormGuide_MPI();
            dlg.ShowDialog(this);
        }

        private void AboutAction(object sender, EventArgs e)
        {
            using FormAbout_MPI dlg = new FormAbout_MPI();
            dlg.ShowDialog(this);
        }

        private void ExitAction(object sender, EventArgs e) => Close();
        private void FilterChanged(object sender, EventArgs e) => ApplyView();
    }
}
