using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms.DataVisualization.Charting;
using System.Windows.Forms;
using MySql.Data.MySqlClient;


namespace Billing_Solution
{
    public partial class Home : UserControl
    {
        public Home()
        {
            InitializeComponent();
            UpdateGrandTotalDaily();
            UpdateGrandTotalMonthly();
            LoadMonthlySalesChart();
        }

        private void UpdateGrandTotalDaily()
        {

            using (MySqlConnection conn = DBConnector.GetConnection())
            {
                try
                {
                    conn.Open();

                    string query = @"
                       SELECT SUM(ord_total) AS TotalSales
                       FROM `order` u
                       JOIN invoice i ON u.inv_id = i.inv_id 
                       WHERE i.inv_date = CURDATE();
                       ";

                    MySqlCommand cmd = new MySqlCommand(query, conn);

                    object result = cmd.ExecuteScalar(); // since we only need one value

                    if (result != DBNull.Value && result != null)
                    {
                        decimal totalSales = Convert.ToDecimal(result);
                        TPrice.Text = "Total Sales: Rs " + totalSales.ToString("N2"); // Format to 2 decimals
                    }
                    else
                    {
                        TPrice.Text = "Total Sales: Rs 0.00";
                    }


                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error generating report: " + ex.Message);
                }
            }
        }

        private void UpdateGrandTotalMonthly()
        {

            using (MySqlConnection conn = DBConnector.GetConnection())
            {
                try
                {
                    conn.Open();

                    string query = @"
                       SELECT SUM(ord_total) AS TotalSales
                       FROM `order` u
                       JOIN invoice i ON u.inv_id = i.inv_id 
                       WHERE i.inv_date >= CURDATE() - INTERVAL 30 DAY;
                       ";

                    MySqlCommand cmd = new MySqlCommand(query, conn);

                    object result = cmd.ExecuteScalar(); // since we only need one value

                    if (result != DBNull.Value && result != null)
                    {
                        decimal totalSales = Convert.ToDecimal(result);
                        label3.Text = "Total Sales: Rs " + totalSales.ToString("N2"); // Format to 2 decimals
                    }
                    else
                    {
                        label3.Text = "Total Sales: Rs 0.00";
                    }


                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error generating report: " + ex.Message);
                }
            }
        }



        private void LoadMonthlySalesChart()
        {
            using (MySqlConnection conn = DBConnector.GetConnection())
            {
                try
                {
                    conn.Open();

                    string query = @"
                SELECT CAST(inv_date AS DATE) AS SaleDate, 
                       SUM(grand_total) AS TotalSales
                FROM invoice
                WHERE MONTH(inv_date) = MONTH(CURDATE())
                  AND YEAR(inv_date) = YEAR(CURDATE())
                GROUP BY CAST(inv_date AS DATE)
                ORDER BY CAST(inv_date AS DATE);
            ";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    MySqlDataReader reader = cmd.ExecuteReader();

                    chart1.Series.Clear();
                    Series series = new Series("Total Sales");
                    series.ChartType = SeriesChartType.StackedColumn;
                    series.Color = Color.DarkOrange;

                    chart1.ChartAreas[0].AxisX.LabelStyle.Angle = -45;
                    chart1.ChartAreas[0].AxisX.LabelStyle.Format = "MMM dd";

                    chart1.ChartAreas[0].AxisX.MajorGrid.Enabled = false;
                    chart1.ChartAreas[0].AxisY.MajorGrid.Enabled = false;

                    while (reader.Read())
                    {
                        DateTime saleDate = Convert.ToDateTime(reader["SaleDate"]);
                        decimal total = Convert.ToDecimal(reader["TotalSales"]);

                        series.Points.AddXY(saleDate, total);
                    }

                    chart1.Series.Add(series);
                    chart1.Invalidate(); // force redraw
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading chart: " + ex.Message);
                }
            }
        }



        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void chart1_Click(object sender, EventArgs e)
        {

        }
    }
}
