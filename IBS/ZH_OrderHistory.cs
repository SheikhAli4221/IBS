using System;
using System.Collections;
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
    public partial class ZH_OrderHistory : UserControl
    {
        public ZH_OrderHistory()
        {
            InitializeComponent();
            LoadData();
            MakeButtonRounded(btnSearch);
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
        private void LoadData()
        {

            using (MySqlConnection conn = DBConnector.GetConnection())
            {
                try
                {
                    conn.Open();
                    string query = "SELECT u.inv_id AS InvoiceID, u.prod_id AS ProdID, c.prod_name AS ProductName, u.ord_quantity AS Quantity, u.ord_total AS Total FROM `order` u\r\nJOIN stock c ON u.prod_id = c.prod_id;"; // your table or custom SELECT
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dataGridViewHIstory.DataSource = dt; // bind to DataGridView
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
                finally
                {
                    conn.Close();
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string invid = textBoxSearch.Text;
            using (MySqlConnection conn = DBConnector.GetConnection())
            {
                try
                {
                    conn.Open();
                    string query = "SELECT u.inv_id AS InvoiceID, u.prod_id AS ProdID, c.prod_name AS ProductName, u.ord_quantity AS Quantity, u.ord_total AS Total FROM `order` u JOIN stock c ON u.prod_id = c.prod_id WHERE u.inv_id = @invid; "; // your table or custom SELECT
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    cmd.Parameters.AddWithValue("@invid", invid);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dataGridViewHIstory.DataSource = dt; // bind to DataGridView
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
                finally
                {
                    conn.Close();
                }
            }
        }
    }
}
