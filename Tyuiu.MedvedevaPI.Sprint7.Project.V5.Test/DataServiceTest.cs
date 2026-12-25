using System.Data;
using Tyuiu.MedvedevaPI.Sprint7.Project.V5.Lib;

namespace Tyuiu.MedvedevaPI.Sprint7.Project.V5.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        private DataTable CreateSample()
        {
            DataService ds = new DataService();
            DataTable dt = ds.CreateEmptyTable();
            dt.Rows.Add("ТОВ-001", "Цемент М500", "100", "400", "Упаковка 50 кг", "П-101", "Иванов П. С.", "2026-12-28", "50");
            dt.Rows.Add("ТОВ-002", "Краска белая", "50", "1000", "Акриловая", "П-102", "Петрова Е. А.", "2027-01-05", "30");
            dt.Rows.Add("ТОВ-003", "Саморезы", "200", "200", "Пачка 1000 шт", "П-101", "Иванов П. С.", "2026-12-30", "100");
            return dt;
        }

        [TestMethod]
        public void ValidSaveAndLoadCsv()
        {
            string path = Path.GetTempFileName();
            try
            {
                DataService ds = new DataService();
                ds.SaveCsv(path, CreateSample());
                DataTable loaded = ds.LoadCsv(path);

                Assert.AreEqual(3, loaded.Rows.Count);
                Assert.AreEqual("Краска белая", loaded.Rows[1]["Название товара"].ToString());
            }
            finally
            {
                File.Delete(path);
            }
        }

        [TestMethod]
        public void ValidSearch()
        {
            DataService ds = new DataService();
            DataTable res = ds.ApplyFilterAndSort(CreateSample(), "краск", "Все", "Без сортировки");
            Assert.AreEqual(1, res.Rows.Count);
            Assert.AreEqual("ТОВ-002", res.Rows[0]["Код товара"].ToString());
        }

        [TestMethod]
        public void ValidSupplierFilter()
        {
            DataService ds = new DataService();
            DataTable res = ds.ApplyFilterAndSort(CreateSample(), "", "Иванов П. С.", "Без сортировки");
            Assert.AreEqual(2, res.Rows.Count);
        }

        [TestMethod]
        public void ValidSortByPriceDesc()
        {
            DataService ds = new DataService();
            DataTable res = ds.ApplyFilterAndSort(CreateSample(), "", "Все", "Цена (убыв.)");
            Assert.AreEqual("1000", res.Rows[0]["Стоимость ед."].ToString());
            Assert.AreEqual("200", res.Rows[2]["Стоимость ед."].ToString());
        }

        [TestMethod]
        public void ValidStats()
        {
            DataService ds = new DataService();
            WholesaleStats st = ds.CalculateStats(CreateSample());
            Assert.AreEqual(3, st.Count);
            Assert.AreEqual(350, st.TotalStock);
            Assert.AreEqual(130000, st.TotalValue);
            Assert.AreEqual(533.33, st.AveragePrice);
            Assert.AreEqual(200, st.MinPrice);
            Assert.AreEqual(1000, st.MaxPrice);
        }

        [TestMethod]
        public void ValidSupplierChartGrouping()
        {
            DataService ds = new DataService();
            var dict = ds.GetValueBySupplier(CreateSample());
            Assert.AreEqual(80000, dict["Иванов П. С."]);
            Assert.AreEqual(50000, dict["Петрова Е. А."]);
        }
    }
}
