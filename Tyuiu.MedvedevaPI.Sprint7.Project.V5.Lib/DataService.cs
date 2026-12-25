using System.Data;
using System.Globalization;
using System.Text;

namespace Tyuiu.MedvedevaPI.Sprint7.Project.V5.Lib
{
    public class WholesaleStats
    {
        public int Count { get; set; }
        public int TotalStock { get; set; }
        public double TotalValue { get; set; }
        public double AveragePrice { get; set; }
        public double MinPrice { get; set; }
        public double MaxPrice { get; set; }
    }

    public class DataService
    {
        public static readonly string[] DefaultHeaders =
        {
            "Код товара",
            "Название товара",
            "На складе",
            "Стоимость ед.",
            "Примечания",
            "Номер поставщика",
            "ФИО поставщика",
            "Срок поставки",
            "Кол-во в поставке"
        };

        public DataTable CreateEmptyTable()
        {
            DataTable table = new DataTable();
            foreach (string header in DefaultHeaders)
            {
                table.Columns.Add(header, typeof(string));
            }
            return table;
        }

        public DataTable LoadCsv(string path)
        {
            DataTable table = new DataTable();
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            {
                return CreateEmptyTable();
            }

            string[] lines = File.ReadAllLines(path, Encoding.UTF8);
            if (lines.Length == 0)
            {
                return CreateEmptyTable();
            }

            char delimiter = lines[0].Contains(';') ? ';' : ',';
            string[] headers = lines[0].Split(delimiter);
            foreach (string header in headers)
            {
                table.Columns.Add(header.Trim(), typeof(string));
            }

            for (int i = 1; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i])) continue;
                string[] parts = lines[i].Split(delimiter);
                DataRow row = table.NewRow();
                for (int j = 0; j < table.Columns.Count; j++)
                {
                    row[j] = j < parts.Length ? parts[j].Trim() : "";
                }
                table.Rows.Add(row);
            }

            return table;
        }

        public void SaveCsv(string path, DataTable table)
        {
            List<string> lines = new List<string>();
            string[] headers = table.Columns.Cast<DataColumn>().Select(c => c.ColumnName).ToArray();
            lines.Add(string.Join(";", headers));

            foreach (DataRow row in table.Rows)
            {
                string[] vals = new string[table.Columns.Count];
                for (int j = 0; j < table.Columns.Count; j++)
                {
                    string raw = row[j]?.ToString() ?? "";
                    vals[j] = raw.Replace(';', ',').Trim();
                }
                lines.Add(string.Join(";", vals));
            }

            File.WriteAllLines(path, lines, new UTF8Encoding(true));
        }

        public DataTable ApplyFilterAndSort(DataTable source, string search, string supplier, string sortOption)
        {
            DataTable result = source.Clone();
            string q = (search ?? "").Trim().ToLowerInvariant();
            bool filterSupplier = !string.IsNullOrEmpty(supplier) && supplier != "Все";

            IEnumerable<DataRow> rows = source.AsEnumerable();

            if (filterSupplier)
            {
                rows = rows.Where(r => string.Equals(r["ФИО поставщика"]?.ToString(), supplier, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrEmpty(q))
            {
                rows = rows.Where(r => source.Columns.Cast<DataColumn>()
                    .Any(c => (r[c]?.ToString() ?? "").ToLowerInvariant().Contains(q)));
            }

            rows = sortOption switch
            {
                "Цена (возр.)" => rows.OrderBy(r => ParseDouble(r["Стоимость ед."]?.ToString())),
                "Цена (убыв.)" => rows.OrderByDescending(r => ParseDouble(r["Стоимость ед."]?.ToString())),
                "Остаток (возр.)" => rows.OrderBy(r => ParseDouble(r["На складе"]?.ToString())),
                "Остаток (убыв.)" => rows.OrderByDescending(r => ParseDouble(r["На складе"]?.ToString())),
                "Название (А–Я)" => rows.OrderBy(r => r["Название товара"]?.ToString() ?? ""),
                "Срок поставки" => rows.OrderBy(r => r["Срок поставки"]?.ToString() ?? ""),
                _ => rows
            };

            foreach (DataRow row in rows)
            {
                result.ImportRow(row);
            }
            return result;
        }

        public WholesaleStats CalculateStats(DataTable table)
        {
            WholesaleStats stats = new WholesaleStats();
            if (table.Rows.Count == 0) return stats;

            List<double> prices = new List<double>();
            int totalStock = 0;
            double totalValue = 0;

            foreach (DataRow row in table.Rows)
            {
                double stock = ParseDouble(row["На складе"]?.ToString());
                double price = ParseDouble(row["Стоимость ед."]?.ToString());
                prices.Add(price);
                totalStock += (int)stock;
                totalValue += stock * price;
            }

            stats.Count = table.Rows.Count;
            stats.TotalStock = totalStock;
            stats.TotalValue = Math.Round(totalValue, 2);
            stats.AveragePrice = Math.Round(prices.Average(), 2);
            stats.MinPrice = Math.Round(prices.Min(), 2);
            stats.MaxPrice = Math.Round(prices.Max(), 2);
            return stats;
        }

        public Dictionary<string, double> GetValueBySupplier(DataTable table)
        {
            return table.AsEnumerable()
                .GroupBy(r => string.IsNullOrWhiteSpace(r["ФИО поставщика"]?.ToString()) ? "Не указан" : r["ФИО поставщика"]!.ToString()!)
                .OrderByDescending(g => g.Sum(r => ParseDouble(r["На складе"]?.ToString()) * ParseDouble(r["Стоимость ед."]?.ToString())))
                .ToDictionary(
                    g => g.Key,
                    g => Math.Round(g.Sum(r => ParseDouble(r["На складе"]?.ToString()) * ParseDouble(r["Стоимость ед."]?.ToString())), 2)
                );
        }

        public static double ParseDouble(string? s)
        {
            if (string.IsNullOrWhiteSpace(s)) return 0;
            string clean = s.Trim().Replace(',', '.');
            return double.TryParse(clean, NumberStyles.Any, CultureInfo.InvariantCulture, out double v) ? v : 0;
        }
    }
}
