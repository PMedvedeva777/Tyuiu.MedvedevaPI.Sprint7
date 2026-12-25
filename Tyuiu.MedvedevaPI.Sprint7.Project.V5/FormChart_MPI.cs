using System.Data;
using System.Windows.Forms.DataVisualization.Charting;
using Tyuiu.MedvedevaPI.Sprint7.Project.V5.Lib;

namespace Tyuiu.MedvedevaPI.Sprint7.Project.V5
{
    public partial class FormChart_MPI : Form
    {
        public FormChart_MPI(DataTable currentTable)
        {
            InitializeComponent();
            DataService ds = new DataService();
            Dictionary<string, double> data = ds.GetValueBySupplier(currentTable);

            Series s = chartSuppliers_MPI.Series[0];
            s.Points.Clear();
            s.IsXValueIndexed = true;
            s.IsValueShownAsLabel = true;
            s.LabelFormat = "#,0";

            int idx = 0;
            foreach (var kv in data)
            {
                DataPoint pt = new DataPoint();
                pt.SetValueXY(idx++, kv.Value);
                pt.AxisLabel = kv.Key;
                s.Points.Add(pt);
            }
        }

        private void buttonCloseChart_MPI_Click(object sender, EventArgs e) => Close();
    }
}
