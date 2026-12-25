namespace Tyuiu.MedvedevaPI.Sprint7.Project.V5
{
    partial class FormRecord_MPI
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            tableLayoutPanelFields_MPI = new TableLayoutPanel();
            labelCode_MPI = new Label(); textBoxCode_MPI = new TextBox();
            labelName_MPI = new Label(); textBoxName_MPI = new TextBox();
            labelStock_MPI = new Label(); textBoxStock_MPI = new TextBox();
            labelPrice_MPI = new Label(); textBoxPrice_MPI = new TextBox();
            labelNotes_MPI = new Label(); textBoxNotes_MPI = new TextBox();
            labelSupplierId_MPI = new Label(); textBoxSupplierId_MPI = new TextBox();
            labelSupplierName_MPI = new Label(); textBoxSupplierName_MPI = new TextBox();
            labelDeliveryDate_MPI = new Label(); textBoxDeliveryDate_MPI = new TextBox();
            labelDeliveryQty_MPI = new Label(); textBoxDeliveryQty_MPI = new TextBox();
            panelButtons_MPI = new FlowLayoutPanel();
            buttonSave_MPI = new Button();
            buttonCancel_MPI = new Button();
            SuspendLayout();

            tableLayoutPanelFields_MPI.ColumnCount = 2;
            tableLayoutPanelFields_MPI.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
            tableLayoutPanelFields_MPI.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
            tableLayoutPanelFields_MPI.Dock = DockStyle.Fill;
            tableLayoutPanelFields_MPI.Padding = new Padding(14, 12, 14, 6);
            tableLayoutPanelFields_MPI.RowCount = 9;

            Label[] labels = { labelCode_MPI, labelName_MPI, labelStock_MPI, labelPrice_MPI, labelNotes_MPI, labelSupplierId_MPI, labelSupplierName_MPI, labelDeliveryDate_MPI, labelDeliveryQty_MPI };
            string[] texts = { "Код товара:", "Название товара:", "Количество на складе:", "Стоимость ед. (руб.):", "Примечания / описание:", "Номер поставщика:", "ФИО поставщика:", "Срок поставки:", "Кол-во в поставке:" };
            TextBox[] inputs = { textBoxCode_MPI, textBoxName_MPI, textBoxStock_MPI, textBoxPrice_MPI, textBoxNotes_MPI, textBoxSupplierId_MPI, textBoxSupplierName_MPI, textBoxDeliveryDate_MPI, textBoxDeliveryQty_MPI };

            for (int i = 0; i < 9; i++)
            {
                tableLayoutPanelFields_MPI.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
                labels[i].Text = texts[i];
                labels[i].Dock = DockStyle.Fill;
                labels[i].TextAlign = ContentAlignment.MiddleLeft;
                inputs[i].Dock = DockStyle.Fill;
                inputs[i].Margin = new Padding(3, 5, 3, 5);
                tableLayoutPanelFields_MPI.Controls.Add(labels[i], 0, i);
                tableLayoutPanelFields_MPI.Controls.Add(inputs[i], 1, i);
            }

            panelButtons_MPI.Dock = DockStyle.Bottom;
            panelButtons_MPI.FlowDirection = FlowDirection.RightToLeft;
            panelButtons_MPI.Height = 48;
            panelButtons_MPI.Padding = new Padding(12, 8, 12, 8);
            panelButtons_MPI.Controls.Add(buttonCancel_MPI);
            panelButtons_MPI.Controls.Add(buttonSave_MPI);

            buttonSave_MPI.Size = new Size(110, 30);
            buttonSave_MPI.Text = "Сохранить";
            buttonSave_MPI.UseVisualStyleBackColor = true;
            buttonSave_MPI.Click += buttonSave_MPI_Click;

            buttonCancel_MPI.Size = new Size(100, 30);
            buttonCancel_MPI.Text = "Отмена";
            buttonCancel_MPI.UseVisualStyleBackColor = true;
            buttonCancel_MPI.Click += buttonCancel_MPI_Click;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(460, 380);
            Controls.Add(tableLayoutPanelFields_MPI);
            Controls.Add(panelButtons_MPI);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormRecord_MPI";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Товар — Оптовая база";
            ResumeLayout(false);
        }

        private TableLayoutPanel tableLayoutPanelFields_MPI;
        private Label labelCode_MPI, labelName_MPI, labelStock_MPI, labelPrice_MPI, labelNotes_MPI, labelSupplierId_MPI, labelSupplierName_MPI, labelDeliveryDate_MPI, labelDeliveryQty_MPI;
        private TextBox textBoxCode_MPI, textBoxName_MPI, textBoxStock_MPI, textBoxPrice_MPI, textBoxNotes_MPI, textBoxSupplierId_MPI, textBoxSupplierName_MPI, textBoxDeliveryDate_MPI, textBoxDeliveryQty_MPI;
        private FlowLayoutPanel panelButtons_MPI;
        private Button buttonSave_MPI, buttonCancel_MPI;
    }
}
