using System.Data;
using Tyuiu.MedvedevaPI.Sprint7.Project.V5.Lib;

namespace Tyuiu.MedvedevaPI.Sprint7.Project.V5
{
    public partial class FormRecord_MPI : Form
    {
        public string[] Values { get; private set; }

        public FormRecord_MPI(DataRow? existing = null)
        {
            InitializeComponent();
            Values = new string[DataService.DefaultHeaders.Length];

            if (existing != null)
            {
                Text = "Редактирование товара — Оптовая база";
                textBoxCode_MPI.Text = existing[0]?.ToString() ?? "";
                textBoxName_MPI.Text = existing[1]?.ToString() ?? "";
                textBoxStock_MPI.Text = existing[2]?.ToString() ?? "";
                textBoxPrice_MPI.Text = existing[3]?.ToString() ?? "";
                textBoxNotes_MPI.Text = existing[4]?.ToString() ?? "";
                textBoxSupplierId_MPI.Text = existing[5]?.ToString() ?? "";
                textBoxSupplierName_MPI.Text = existing[6]?.ToString() ?? "";
                textBoxDeliveryDate_MPI.Text = existing[7]?.ToString() ?? "";
                textBoxDeliveryQty_MPI.Text = existing[8]?.ToString() ?? "";
            }
            else
            {
                Text = "Добавление товара — Оптовая база";
                textBoxDeliveryDate_MPI.Text = DateTime.Now.AddDays(5).ToString("yyyy-MM-dd");
            }
        }

        private void buttonSave_MPI_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxCode_MPI.Text) || string.IsNullOrWhiteSpace(textBoxName_MPI.Text))
            {
                MessageBox.Show("Заполните код и название товара.", "Проверка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Values = new[]
            {
                textBoxCode_MPI.Text.Trim(),
                textBoxName_MPI.Text.Trim(),
                textBoxStock_MPI.Text.Trim(),
                textBoxPrice_MPI.Text.Trim().Replace(',', '.'),
                textBoxNotes_MPI.Text.Trim(),
                textBoxSupplierId_MPI.Text.Trim(),
                textBoxSupplierName_MPI.Text.Trim(),
                textBoxDeliveryDate_MPI.Text.Trim(),
                textBoxDeliveryQty_MPI.Text.Trim()
            };
            DialogResult = DialogResult.OK;
            Close();
        }

        private void buttonCancel_MPI_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
