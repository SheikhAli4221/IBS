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
    public partial class MR_Manage : UserControl
    {
        public MR_Manage()
        {
            InitializeComponent();
            LoadData();
            MakeButtonRounded(button1);
            MakeButtonRounded(btnRemoveWhole);
            MakeButtonRounded(btnRemoveStock);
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
                string search = textBox1.Text;
                try
                {
                    conn.Open();
                    string query = "SELECT prod_id AS ProductID, prod_name AS ProductName, quantity AS Quantity, category AS Category, buy_price AS BuyPrice FROM stock;"; // your table or custom SELECT
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dataGridViewInventory.DataSource = dt; // bind to DataGridView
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

        private void btnRemoveWhole_Click(object sender, EventArgs e)
        {
            string code = textBox3.Text;

            try
            {
                using (MySqlConnection conn = DBConnector.GetConnection())
                {
                    conn.Open();
                    if (textBox3.Text != "")
                    {
                        string query = "DELETE FROM stock WHERE prod_id = @code;";
                        MySqlCommand cmd = new MySqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@code", code);

                        MySqlDataReader reader = cmd.ExecuteReader();

                        reader.Close();
                        LoadData();
                    }
                    else
                    {
                        MessageBox.Show("Please enter the Item Code and Quantity to update or delete.");
                    }

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnRemoveStock_Click(object sender, EventArgs e)
        {
            string code = textBox3.Text;
            string quantity = textBox2.Text;

            try
            {
                using (MySqlConnection conn = DBConnector.GetConnection())
                {
                    conn.Open();
                    if (textBox2.Text != "" && textBox3.Text != "")
                    {
                        string query = "UPDATE stock SET quantity = @quantity WHERE prod_id = @code;";
                        MySqlCommand cmd = new MySqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@code", code);
                        cmd.Parameters.AddWithValue("@quantity", quantity);

                        MySqlDataReader reader = cmd.ExecuteReader();

                        reader.Close();
                        LoadData();
                    }
                    else
                    {
                        MessageBox.Show("Please enter the Item Code and Quantity to update or delete.");
                    }

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string search = textBox1.Text;
            using (MySqlConnection conn = DBConnector.GetConnection())
            {
                try
                {
                    conn.Open();
                    string query = "SELECT prod_id AS ProductID, prod_name AS ProductName, quantity AS Quantity, category AS Category, buy_price AS BuyPrice FROM stock WHERE prod_id LIKE @search OR prod_name LIKE @search;"; // your table or custom SELECT
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@search", search);
                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridViewInventory.DataSource = dt; // bind to DataGridView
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

        private void MR_Manage_Load(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dataGridViewInventory_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
