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
    public partial class Inventory : UserControl
    {
        private void LoadData()
        {
            using (MySqlConnection conn = DBConnector.GetConnection())
            {
                try
                {
                    conn.Open();
                    string query = "SELECT prod_id AS ItemCode, prod_name AS ProductName, buy_price AS BuyPrice, sale_price AS SalePrice, category AS Category, quantity AS Quantity FROM stock;"; // your table or custom SELECT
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
        public Inventory()
        {
            InitializeComponent();
            MakeButtonRounded(button1);
            MakeButtonRounded(button2);
            MakeButtonRounded(button3);
            LoadData();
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

        private void button1_Click(object sender, EventArgs e)
        {
            string code = textBox1.Text;
            string name = textBox2.Text;
            string buy = textBox3.Text;
            string sale = textBox6.Text;
            string category = textBox5.Text;
            string quantity = textBox4.Text;

            try
            {
                using (MySqlConnection conn = DBConnector.GetConnection())
                {
                    conn.Open();
                    string query = "INSERT INTO stock(prod_id, prod_name, buy_price, sale_price, category, quantity)\r\nVALUES\r\n(@code ,@name ,@buy ,@sale , @category, @quantity);";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@code", code);
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@buy", buy);
                    cmd.Parameters.AddWithValue("@sale", sale);
                    cmd.Parameters.AddWithValue("@category", category);
                    cmd.Parameters.AddWithValue("@quantity", quantity);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Product Added.");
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
            string code = textBox1.Text;
            string quantity = textBox4.Text;

            try
            {
                using (MySqlConnection conn = DBConnector.GetConnection())
                {

                    conn.Open();
                    string query;
                    if (textBox1.Text != "" && textBox4.Text != "")
                    {
                        query = "UPDATE stock\r\nSET quantity = @quantity\r\nWHERE prod_id = @code;\r\n;";
                        MessageBox.Show("Stock Updated.");
                    }
                    else if (textBox4.Text == "" && textBox1.Text != "")
                    {
                        query = "DELETE FROM stock\r\nWHERE prod_id = @code;";
                        MessageBox.Show("Product Deleted.");
                    }
                    else
                    {
                        MessageBox.Show("Please enter the Item Code and Quantity to update or delete.");
                        return;
                    }
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@code", code);
                    cmd.Parameters.AddWithValue("@quantity", quantity);

                    MySqlDataReader reader = cmd.ExecuteReader();

                    reader.Close();
                    LoadData();



                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            using (MySqlConnection conn = DBConnector.GetConnection())
            {
                string search = textBox7.Text;
                try
                {
                    conn.Open();
                    string query = "SELECT prod_id AS ItemCode, prod_name AS ProductName, buy_price AS BuyPrice, sale_price AS SalePrice, category AS Category, quantity AS Quantity FROM stock WHERE prod_id = @search OR prod_name = @search;"; // your table or custom SELECT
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
