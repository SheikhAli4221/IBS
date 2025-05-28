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

namespace IBS
{
    public partial class Damage : UserControl
    {
        public Damage()
        {
            InitializeComponent();
            LoadData();
            MakeButtonRounded(button1);
            MakeButtonRounded(button2);
        }

        private void MR_Damage2_Load(object sender, EventArgs e)
        {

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
                string search = textBoxSearchDamage.Text;
                if (string.IsNullOrEmpty(search))
                {
                    try
                    {
                        conn.Open();
                        string query = "SELECT u.inv_id AS InvoiceID, u.prod_id AS ProdID, s.prod_name AS ProductName, u.ret_quantity AS Quantity, u.ret_total AS Total FROM `return` u JOIN stock s WHERE u.prod_id = s.prod_id;"; // your table or custom SELECT
                        MySqlCommand cmd = new MySqlCommand(query, conn);
                        MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        dataGridView1.DataSource = dt; // bind to DataGridView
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

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnClearSearchDamage_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string invid = textBox2.Text;
            string quantity = textBox4.Text;
            string prodid = textBox3.Text;

            try
            {
                using (MySqlConnection conn = DBConnector.GetConnection())
                {
                    conn.Open();
                    string query = "INSERT INTO `return` (inv_id, prod_id, ret_quantity) VALUES (@invid, @prodid, @quantity);";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@invid", invid);
                    cmd.Parameters.AddWithValue("@quantity", quantity);
                    cmd.Parameters.AddWithValue("@prodid", prodid);

                    MySqlDataReader reader = cmd.ExecuteReader();
                    MessageBox.Show("Product Addded.");
                    reader.Close();
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            using (MySqlConnection conn = DBConnector.GetConnection())
            {
                string search = textBoxSearchDamage.Text;
                try
                {

                    conn.Open();
                    string query = "SELECT u.inv_id AS InvoiceID, u.prod_id AS ProdID, s.prod_name AS ProductName, u.ret_quantity AS Quantity, u.ret_total AS Total FROM `return` u JOIN stock s ON u.prod_id = s.prod_id WHERE u.prod_id = @search OR s.prod_name = @search;"; // your table or custom SELECT
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@search", search);
                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt; // bind to DataGridView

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
