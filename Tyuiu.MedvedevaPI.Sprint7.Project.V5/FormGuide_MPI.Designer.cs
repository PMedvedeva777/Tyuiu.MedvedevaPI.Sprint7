namespace Tyuiu.MedvedevaPI.Sprint7.Project.V5
{
    partial class FormGuide_MPI
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            textBoxGuide_MPI = new TextBox();
            buttonCloseGuide_MPI = new Button();
            SuspendLayout();

            textBoxGuide_MPI.Dock = DockStyle.Fill;
            textBoxGuide_MPI.Multiline = true;
            textBoxGuide_MPI.ReadOnly = true;
            textBoxGuide_MPI.ScrollBars = ScrollBars.Vertical;
            textBoxGuide_MPI.Text =
                "РУКОВОДСТВО ПОЛЬЗОВАТЕЛЯ — ОПТОВАЯ БАЗА\r\n\r\n" +
                "1. Открытие и сохранение данных:\r\n" +
                "   При запуске автоматически загружается Wholesale.csv. Для открытия другого файла или сохранения изменений используйте меню «Файл» или кнопки панели инструментов.\r\n\r\n" +
                "2. Управление товарами:\r\n" +
                "   • «Добавить» — открывает форму ввода нового товара и поставки.\r\n" +
                "   • «Изменить» (или двойной клик по строке) — редактирование выбранной записи.\r\n" +
                "   • «Удалить» — удаление записи после подтверждения.\r\n\r\n" +
                "3. Поиск, фильтрация и сортировка:\r\n" +
                "   • Поле «Поиск» + кнопка «Найти» фильтруют записи по любому столбцу.\r\n" +
                "   • Выпадающий список «Поставщик» отбирает товары выбранного поставщика.\r\n" +
                "   • «Сортировка» упорядочивает таблицу по цене, остатку, названию или сроку поставки.\r\n\r\n" +
                "4. Статистика и диаграмма:\r\n" +
                "   В нижней строке отображается количество позиций, остаток, общая стоимость склада, средняя, мин. и макс. цена. Кнопка «График» открывает диаграмму стоимости остатков по поставщикам.";

            buttonCloseGuide_MPI.Dock = DockStyle.Bottom;
            buttonCloseGuide_MPI.Height = 36;
            buttonCloseGuide_MPI.Text = "Закрыть";
            buttonCloseGuide_MPI.UseVisualStyleBackColor = true;
            buttonCloseGuide_MPI.Click += buttonCloseGuide_MPI_Click;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(520, 350);
            Controls.Add(textBoxGuide_MPI);
            Controls.Add(buttonCloseGuide_MPI);
            Font = new Font("Segoe UI", 9.5F);
            Name = "FormGuide_MPI";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Руководство пользователя | Медведева П. И.";
            ResumeLayout(false);
            PerformLayout();
        }

        private TextBox textBoxGuide_MPI;
        private Button buttonCloseGuide_MPI;
    }
}
