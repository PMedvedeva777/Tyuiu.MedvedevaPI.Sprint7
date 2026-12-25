namespace Tyuiu.MedvedevaPI.Sprint7.Project.V5
{
    partial class FormAbout_MPI
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            labelTitle_MPI = new Label();
            labelInfo_MPI = new Label();
            buttonCloseAbout_MPI = new Button();
            SuspendLayout();

            labelTitle_MPI.Dock = DockStyle.Top;
            labelTitle_MPI.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            labelTitle_MPI.ForeColor = Color.SteelBlue;
            labelTitle_MPI.Height = 46;
            labelTitle_MPI.Text = "Оптовая база (Спринт #7, Вариант 5)";
            labelTitle_MPI.TextAlign = ContentAlignment.MiddleCenter;

            labelInfo_MPI.Dock = DockStyle.Fill;
            labelInfo_MPI.Padding = new Padding(18, 10, 18, 10);
            labelInfo_MPI.Text =
                "Итоговый проект по дисциплине «Программирование на C#».\r\n" +
                "Учёт товаров на складе, цен, поставщиков и сроков поставок с хранением данных в формате CSV.\r\n\r\n" +
                "Выполнила: Медведева Полина Ивановна\r\n" +
                "Группа: РППб-26-1\r\n" +
                "Тюменский индустриальный университет, 2026\r\n\r\n" +
                "Технологии: C#, .NET 8, Windows Forms, WinForms.DataVisualization, MSTest.";

            buttonCloseAbout_MPI.Dock = DockStyle.Bottom;
            buttonCloseAbout_MPI.Height = 36;
            buttonCloseAbout_MPI.Text = "Закрыть";
            buttonCloseAbout_MPI.UseVisualStyleBackColor = true;
            buttonCloseAbout_MPI.Click += buttonCloseAbout_MPI_Click;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(242, 245, 250);
            ClientSize = new Size(440, 260);
            Controls.Add(labelInfo_MPI);
            Controls.Add(labelTitle_MPI);
            Controls.Add(buttonCloseAbout_MPI);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormAbout_MPI";
            StartPosition = FormStartPosition.CenterParent;
            Text = "О программе | Медведева П. И.";
            ResumeLayout(false);
        }

        private Label labelTitle_MPI, labelInfo_MPI;
        private Button buttonCloseAbout_MPI;
    }
}
