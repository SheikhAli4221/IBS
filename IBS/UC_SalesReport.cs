using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Billing_Solution
{
    public partial class UC_SalesReport : UserControl
    {
        public UC_SalesReport()
        {
            InitializeComponent();
            MakeButtonRounded(button1);
        }

        private void MakeButtonRounded(Button button)
        {
            int cornerRadius = 20; // Adjust the roundness of the edges
            GraphicsPath path = new GraphicsPath();

            // Create a rounded rectangle
            path.AddArc(0, 0, cornerRadius, cornerRadius, 180, 90); // Top-left corner
            path.AddArc(button.Width - cornerRadius, 0, cornerRadius, cornerRadius, 270, 90); // Top-right
            path.AddArc(button.Width - cornerRadius, button.Height - cornerRadius, cornerRadius, cornerRadius, 0, 90); // Bottom-right
            path.AddArc(0, button.Height - cornerRadius, cornerRadius, cornerRadius, 90, 90); // Bottom-left
            path.CloseFigure();

            // Apply the rounded region to the button
            button.Region = new Region(path);

            // Optional: Remove default button border
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void UpdateGrandTotal()
        {
            DateTime fromDate = dateTimePicker1.Value.Date;
            DateTime toDate = dateTimePicker2.Value.Date;

            using (MySqlConnection conn = DBConnector.GetConnection())
            {
                try
                {
                    conn.Open();

                    string query = @"
                       SELECT SUM(ord_total) AS TotalSales
                       FROM `order` u
                       JOIN invoice i ON u.inv_id = i.inv_id 
                       WHERE i.inv_date BETWEEN @fromDate AND @toDate;
                       ";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@fromDate", fromDate);
                    cmd.Parameters.AddWithValue("@toDate", toDate);

                    object result = cmd.ExecuteScalar(); // since we only need one value

                    if (result != DBNull.Value && result != null)
                    {
                        decimal totalSales = Convert.ToDecimal(result);
                        label4.Text = "Total Sales: Rs " + totalSales.ToString("N2"); // Format to 2 decimals
                    }
                    else
                    {
                        label4.Text = "Total Sales: Rs 0.00";
                    }


                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error generating report: " + ex.Message);
                }
            }
        }
    

        private void button1_Click(object sender, EventArgs e)
        {
            DateTime fromDate = dateTimePicker1.Value.Date;
            DateTime toDate = dateTimePicker2.Value.Date;

            using (MySqlConnection conn = DBConnector.GetConnection())
            {
                try
                {
                    conn.Open();

                    string query = @"
                       SELECT u.inv_id AS InvoiceID,
                       u.prod_id AS ProductID,
                       c.prod_name AS ProductName,
                       u.ord_quantity AS Quantity,
                       u.ord_total AS Total,
                       i.inv_date AS Date
                       FROM `order` u 
                       JOIN stock c ON u.prod_id = c.prod_id
                       JOIN invoice i ON u.inv_id = i.inv_id 
                       WHERE i.inv_date BETWEEN @fromDate AND @toDate
                       ORDER BY u.inv_id DESC;
                       ";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@fromDate", fromDate);
                    cmd.Parameters.AddWithValue("@toDate", toDate);

                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dataGridView1.DataSource = dt;

                    UpdateGrandTotal();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error generating report: " + ex.Message);
                }
            }
        }
    }
}
