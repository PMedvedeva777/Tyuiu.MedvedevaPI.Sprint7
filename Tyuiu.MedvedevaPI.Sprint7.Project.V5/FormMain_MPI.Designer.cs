namespace Tyuiu.MedvedevaPI.Sprint7.Project.V5
{
    partial class FormMain_MPI
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            menuStripMain_MPI = new MenuStrip();
            menuFile_MPI = new ToolStripMenuItem();
            menuOpen_MPI = new ToolStripMenuItem();
            menuSave_MPI = new ToolStripMenuItem();
            menuExit_MPI = new ToolStripMenuItem();
            menuGoods_MPI = new ToolStripMenuItem();
            menuAdd_MPI = new ToolStripMenuItem();
            menuEdit_MPI = new ToolStripMenuItem();
            menuDelete_MPI = new ToolStripMenuItem();
            menuAnalysis_MPI = new ToolStripMenuItem();
            menuChart_MPI = new ToolStripMenuItem();
            menuReset_MPI = new ToolStripMenuItem();
            menuHelp_MPI = new ToolStripMenuItem();
            menuGuide_MPI = new ToolStripMenuItem();
            menuAbout_MPI = new ToolStripMenuItem();

            toolStripMain_MPI = new ToolStrip();
            toolBtnOpen_MPI = new ToolStripButton();
            toolBtnSave_MPI = new ToolStripButton();
            toolSep1_MPI = new ToolStripSeparator();
            toolBtnAdd_MPI = new ToolStripButton();
            toolBtnEdit_MPI = new ToolStripButton();
            toolBtnDelete_MPI = new ToolStripButton();
            toolSep2_MPI = new ToolStripSeparator();
            toolBtnChart_MPI = new ToolStripButton();
            toolBtnGuide_MPI = new ToolStripButton();
            toolBtnAbout_MPI = new ToolStripButton();

            panelFilter_MPI = new FlowLayoutPanel();
            labelSearch_MPI = new Label();
            textBoxSearch_MPI = new TextBox();
            buttonSearch_MPI = new Button();
            labelSupplier_MPI = new Label();
            comboBoxSupplier_MPI = new ComboBox();
            labelSort_MPI = new Label();
            comboBoxSort_MPI = new ComboBox();
            buttonReset_MPI = new Button();

            groupBoxGrid_MPI = new GroupBox();
            dataGridViewGoods_MPI = new DataGridView();
            groupBoxStats_MPI = new GroupBox();
            labelStatsSummary_MPI = new Label();
            toolTipMain_MPI = new ToolTip(components);
            openFileDialogCsv_MPI = new OpenFileDialog();
            saveFileDialogCsv_MPI = new SaveFileDialog();

            ((System.ComponentModel.ISupportInitialize)dataGridViewGoods_MPI).BeginInit();
            SuspendLayout();

            openFileDialogCsv_MPI.Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";
            saveFileDialogCsv_MPI.Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";

            // MenuStrip
            menuStripMain_MPI.Items.AddRange(new ToolStripItem[] { menuFile_MPI, menuGoods_MPI, menuAnalysis_MPI, menuHelp_MPI });
            menuFile_MPI.Text = "Файл";
            menuFile_MPI.DropDownItems.AddRange(new ToolStripItem[] { menuOpen_MPI, menuSave_MPI, new ToolStripSeparator(), menuExit_MPI });
            menuOpen_MPI.Text = "Открыть CSV..."; menuOpen_MPI.Click += OpenCsvAction;
            menuSave_MPI.Text = "Сохранить CSV..."; menuSave_MPI.Click += SaveCsvAction;
            menuExit_MPI.Text = "Выход"; menuExit_MPI.Click += ExitAction;

            menuGoods_MPI.Text = "Товары";
            menuGoods_MPI.DropDownItems.AddRange(new ToolStripItem[] { menuAdd_MPI, menuEdit_MPI, menuDelete_MPI });
            menuAdd_MPI.Text = "Добавить"; menuAdd_MPI.Click += AddAction;
            menuEdit_MPI.Text = "Изменить"; menuEdit_MPI.Click += EditAction;
            menuDelete_MPI.Text = "Удалить"; menuDelete_MPI.Click += DeleteAction;

            menuAnalysis_MPI.Text = "Анализ";
            menuAnalysis_MPI.DropDownItems.AddRange(new ToolStripItem[] { menuChart_MPI, menuReset_MPI });
            menuChart_MPI.Text = "Диаграмма поставщиков"; menuChart_MPI.Click += ChartAction;
            menuReset_MPI.Text = "Сбросить фильтры"; menuReset_MPI.Click += ResetAction;

            menuHelp_MPI.Text = "Справка";
            menuHelp_MPI.DropDownItems.AddRange(new ToolStripItem[] { menuGuide_MPI, menuAbout_MPI });
            menuGuide_MPI.Text = "Руководство пользователя"; menuGuide_MPI.Click += GuideAction;
            menuAbout_MPI.Text = "О программе"; menuAbout_MPI.Click += AboutAction;

            // ToolStrip
            toolStripMain_MPI.GripStyle = ToolStripGripStyle.Hidden;
            toolStripMain_MPI.Items.AddRange(new ToolStripItem[] {
                toolBtnOpen_MPI, toolBtnSave_MPI, toolSep1_MPI,
                toolBtnAdd_MPI, toolBtnEdit_MPI, toolBtnDelete_MPI, toolSep2_MPI,
                toolBtnChart_MPI, toolBtnGuide_MPI, toolBtnAbout_MPI
            });
            toolBtnOpen_MPI.Text = "Открыть CSV"; toolBtnOpen_MPI.ToolTipText = "Загрузить таблицу из CSV файла"; toolBtnOpen_MPI.Click += OpenCsvAction;
            toolBtnSave_MPI.Text = "Сохранить CSV"; toolBtnSave_MPI.ToolTipText = "Сохранить данные в CSV файл"; toolBtnSave_MPI.Click += SaveCsvAction;
            toolBtnAdd_MPI.Text = "Добавить"; toolBtnAdd_MPI.ToolTipText = "Добавить новый товар"; toolBtnAdd_MPI.Click += AddAction;
            toolBtnEdit_MPI.Text = "Изменить"; toolBtnEdit_MPI.ToolTipText = "Изменить выбранный товар"; toolBtnEdit_MPI.Click += EditAction;
            toolBtnDelete_MPI.Text = "Удалить"; toolBtnDelete_MPI.ToolTipText = "Удалить выбранный товар"; toolBtnDelete_MPI.Click += DeleteAction;
            toolBtnChart_MPI.Text = "График"; toolBtnChart_MPI.ToolTipText = "Открыть диаграмму стоимости по поставщикам"; toolBtnChart_MPI.Click += ChartAction;
            toolBtnGuide_MPI.Text = "Руководство"; toolBtnGuide_MPI.ToolTipText = "Краткое руководство пользователя"; toolBtnGuide_MPI.Click += GuideAction;
            toolBtnAbout_MPI.Text = "О программе"; toolBtnAbout_MPI.ToolTipText = "Сведения о программе"; toolBtnAbout_MPI.Click += AboutAction;

            // Filter bar (same clean horizontal bar as AvramenkoMA!)
            panelFilter_MPI.AutoSize = true;
            panelFilter_MPI.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            panelFilter_MPI.Dock = DockStyle.Top;
            panelFilter_MPI.Padding = new Padding(10, 6, 10, 6);
            panelFilter_MPI.Controls.AddRange(new Control[] {
                labelSearch_MPI, textBoxSearch_MPI, buttonSearch_MPI,
                labelSupplier_MPI, comboBoxSupplier_MPI,
                labelSort_MPI, comboBoxSort_MPI, buttonReset_MPI
            });

            labelSearch_MPI.AutoSize = true;
            labelSearch_MPI.Margin = new Padding(2, 7, 4, 2);
            labelSearch_MPI.Text = "Поиск:";

            textBoxSearch_MPI.Width = 190;
            textBoxSearch_MPI.Margin = new Padding(2, 4, 4, 2);
            toolTipMain_MPI.SetToolTip(textBoxSearch_MPI, "Введите текст для поиска по всем полям");

            buttonSearch_MPI.Size = new Size(88, 27);
            buttonSearch_MPI.Text = "Найти";
            buttonSearch_MPI.ImageAlign = ContentAlignment.MiddleLeft;
            buttonSearch_MPI.TextAlign = ContentAlignment.MiddleRight;
            buttonSearch_MPI.TextImageRelation = TextImageRelation.ImageBeforeText;
            buttonSearch_MPI.UseVisualStyleBackColor = true;
            buttonSearch_MPI.Click += SearchAction;

            labelSupplier_MPI.AutoSize = true;
            labelSupplier_MPI.Margin = new Padding(14, 7, 4, 2);
            labelSupplier_MPI.Text = "Поставщик:";

            comboBoxSupplier_MPI.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxSupplier_MPI.Width = 145;
            comboBoxSupplier_MPI.Margin = new Padding(2, 4, 4, 2);
            comboBoxSupplier_MPI.Items.Add("Все");
            comboBoxSupplier_MPI.SelectedIndexChanged += FilterChanged;

            labelSort_MPI.AutoSize = true;
            labelSort_MPI.Margin = new Padding(14, 7, 4, 2);
            labelSort_MPI.Text = "Сортировка:";

            comboBoxSort_MPI.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxSort_MPI.Width = 155;
            comboBoxSort_MPI.Margin = new Padding(2, 4, 6, 2);
            comboBoxSort_MPI.Items.AddRange(new object[] {
                "Без сортировки", "Цена (возр.)", "Цена (убыв.)", "Остаток (возр.)", "Остаток (убыв.)", "Название (А–Я)", "Срок поставки"
            });
            comboBoxSort_MPI.SelectedIndexChanged += FilterChanged;

            buttonReset_MPI.Size = new Size(88, 27);
            buttonReset_MPI.Text = "Сброс";
            buttonReset_MPI.TextImageRelation = TextImageRelation.ImageBeforeText;
            buttonReset_MPI.UseVisualStyleBackColor = true;
            buttonReset_MPI.Click += ResetAction;

            // Main Grid GroupBox
            groupBoxGrid_MPI.Dock = DockStyle.Fill;
            groupBoxGrid_MPI.Padding = new Padding(8, 6, 8, 8);
            groupBoxGrid_MPI.Text = "Список товаров оптовой базы";
            groupBoxGrid_MPI.Controls.Add(dataGridViewGoods_MPI);

            dataGridViewGoods_MPI.AllowUserToAddRows = false;
            dataGridViewGoods_MPI.AllowUserToDeleteRows = false;
            dataGridViewGoods_MPI.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewGoods_MPI.BackgroundColor = Color.White;
            dataGridViewGoods_MPI.Dock = DockStyle.Fill;
            dataGridViewGoods_MPI.MultiSelect = false;
            dataGridViewGoods_MPI.ReadOnly = true;
            dataGridViewGoods_MPI.RowHeadersVisible = false;
            dataGridViewGoods_MPI.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewGoods_MPI.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 248, 252);
            dataGridViewGoods_MPI.CellDoubleClick += EditAction;

            // Bottom Statistics strip (matching AvramenkoMA!)
            groupBoxStats_MPI.Dock = DockStyle.Bottom;
            groupBoxStats_MPI.Height = 52;
            groupBoxStats_MPI.Padding = new Padding(10, 4, 10, 4);
            groupBoxStats_MPI.Text = "Статистика по отображаемым товарам";
            groupBoxStats_MPI.Controls.Add(labelStatsSummary_MPI);

            labelStatsSummary_MPI.Dock = DockStyle.Fill;
            labelStatsSummary_MPI.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            labelStatsSummary_MPI.TextAlign = ContentAlignment.MiddleLeft;
            labelStatsSummary_MPI.Text = "Записей: 0";

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(242, 245, 250);
            ClientSize = new Size(1080, 620);
            // Dock order: Fill first, Bottom, Top, MenuStrip last!
            Controls.Add(groupBoxGrid_MPI);
            Controls.Add(groupBoxStats_MPI);
            Controls.Add(panelFilter_MPI);
            Controls.Add(toolStripMain_MPI);
            Controls.Add(menuStripMain_MPI);
            Font = new Font("Segoe UI", 9F);
            MainMenuStrip = menuStripMain_MPI;
            MinimumSize = new Size(920, 500);
            Name = "FormMain_MPI";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 7 | Вариант 5 | Оптовая база | Медведева П. И.";
            ((System.ComponentModel.ISupportInitialize)dataGridViewGoods_MPI).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private MenuStrip menuStripMain_MPI;
        private ToolStripMenuItem menuFile_MPI, menuOpen_MPI, menuSave_MPI, menuExit_MPI;
        private ToolStripMenuItem menuGoods_MPI, menuAdd_MPI, menuEdit_MPI, menuDelete_MPI;
        private ToolStripMenuItem menuAnalysis_MPI, menuChart_MPI, menuReset_MPI;
        private ToolStripMenuItem menuHelp_MPI, menuGuide_MPI, menuAbout_MPI;
        private ToolStrip toolStripMain_MPI;
        private ToolStripButton toolBtnOpen_MPI, toolBtnSave_MPI, toolBtnAdd_MPI, toolBtnEdit_MPI, toolBtnDelete_MPI, toolBtnChart_MPI, toolBtnGuide_MPI, toolBtnAbout_MPI;
        private ToolStripSeparator toolSep1_MPI, toolSep2_MPI;
        private FlowLayoutPanel panelFilter_MPI;
        private Label labelSearch_MPI, labelSupplier_MPI, labelSort_MPI;
        private TextBox textBoxSearch_MPI;
        private ComboBox comboBoxSupplier_MPI, comboBoxSort_MPI;
        private Button buttonSearch_MPI, buttonReset_MPI;
        private GroupBox groupBoxGrid_MPI, groupBoxStats_MPI;
        private DataGridView dataGridViewGoods_MPI;
        private Label labelStatsSummary_MPI;
        private ToolTip toolTipMain_MPI;
        private OpenFileDialog openFileDialogCsv_MPI;
        private SaveFileDialog saveFileDialogCsv_MPI;
    }
}
