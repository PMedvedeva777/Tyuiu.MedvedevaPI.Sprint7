using System.Windows.Forms.DataVisualization.Charting;

namespace Tyuiu.MedvedevaPI.Sprint7.Project.V5
{
    partial class FormChart_MPI
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            ChartArea ca = new ChartArea();
            Legend lg = new Legend();
            Series sr = new Series();
            Title tt = new Title();
            chartSuppliers_MPI = new Chart();
            panelBottom_MPI = new FlowLayoutPanel();
            buttonCloseChart_MPI = new Button();
            ((System.ComponentModel.ISupportInitialize)chartSuppliers_MPI).BeginInit();
            SuspendLayout();

            ca.AxisX.Title = "Поставщик";
            ca.AxisX.Interval = 1;
            ca.AxisY.Title = "Стоимость остатков, руб.";
            ca.AxisY.LabelStyle.Format = "#,0";
            ca.Name = "ChartAreaMain";
            chartSuppliers_MPI.ChartAreas.Add(ca);
            lg.Docking = Docking.Bottom;
            lg.Name = "LegendMain";
            chartSuppliers_MPI.Legends.Add(lg);
            sr.ChartArea = "ChartAreaMain";
            sr.ChartType = SeriesChartType.Column;
            sr.Color = Color.SteelBlue;
            sr.Legend = "LegendMain";
            sr.Name = "Стоимость товаров на складе (руб.)";
            chartSuppliers_MPI.Series.Add(sr);
            tt.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            tt.Text = "Распределение стоимости остатков по поставщикам";
            chartSuppliers_MPI.Titles.Add(tt);
            chartSuppliers_MPI.Dock = DockStyle.Fill;

            panelBottom_MPI.Dock = DockStyle.Bottom;
            panelBottom_MPI.FlowDirection = FlowDirection.RightToLeft;
            panelBottom_MPI.Height = 46;
            panelBottom_MPI.Padding = new Padding(12, 8, 12, 8);
            panelBottom_MPI.Controls.Add(buttonCloseChart_MPI);

            buttonCloseChart_MPI.Size = new Size(100, 30);
            buttonCloseChart_MPI.Text = "Закрыть";
            buttonCloseChart_MPI.UseVisualStyleBackColor = true;
            buttonCloseChart_MPI.Click += buttonCloseChart_MPI_Click;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(242, 245, 250);
            ClientSize = new Size(820, 480);
            Controls.Add(chartSuppliers_MPI);
            Controls.Add(panelBottom_MPI);
            Font = new Font("Segoe UI", 9F);
            MinimumSize = new Size(600, 380);
            Name = "FormChart_MPI";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Диаграмма стоимости остатков | Медведева П. И.";
            ((System.ComponentModel.ISupportInitialize)chartSuppliers_MPI).EndInit();
            ResumeLayout(false);
        }

        private Chart chartSuppliers_MPI;
        private FlowLayoutPanel panelBottom_MPI;
        private Button buttonCloseChart_MPI;
    }
}
