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
    public partial class UC_Supplier : UserControl
    {
        public UC_Supplier()
        {
            InitializeComponent();
            MakeButtonRounded(button1);
            MakeButtonRounded(button2);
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
            string suppid = textBox1.Text;
            string pmntid = textBox2.Text;
            using (MySqlConnection conn = DBConnector.GetConnection())
            {
                if (string.IsNullOrEmpty(pmntid))
                {
                    try
                    {
                        conn.Open();
                        string query = "SELECT u.sup_id AS SupplierID, u.sup_name AS SupplierName, c.pmnt_id AS PaymentID, c.pmnt_date AS PaymentDate, c.pmnt_amount AS PaymentAmount, c.balance AS Balance, c.total AS Total FROM supplier u JOIN sup_pmnt c ON u.sup_id = c.sup_id WHERE c.sup_id LIKE @suppid;"; // your table or custom SELECT
                        MySqlCommand cmd = new MySqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@suppid", suppid);
                        cmd.Parameters.AddWithValue("@pmntid", pmntid);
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
                else if (string.IsNullOrEmpty(suppid) && string.IsNullOrEmpty(pmntid))
                {
                    MessageBox.Show("Please enter at least Supplier ID");
                    return;
                }
                else
                {
                    try
                    {
                        conn.Open();
                        string query = "SELECT u.sup_id AS SupplierID, u.sup_name AS SupplierName, c.pmnt_id AS PaymentID, c.pmnt_date AS PaymentDate, c.pmnt_amount AS PaymentAmount, c.balance AS Balance, c.total AS Total FROM supplier u JOIN sup_pmnt c ON u.sup_id = c.sup_id WHERE c.sup_id = @suppid && c.pmnt_id = @pmnt_id;"; // your table or custom SELECT
                        MySqlCommand cmd = new MySqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@suppid", suppid);
                        cmd.Parameters.AddWithValue("@pmntid", pmntid);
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

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string suppid = textBox1.Text;
            string pmntid = textBox2.Text;
            string pmntamount = textBox4.Text;

            string total = textBox5.Text;
            string date = textBox6.Text;

            try
            {
                using (MySqlConnection conn = DBConnector.GetConnection())
                {
                    conn.Open();
                    string query = "INSERT INTO sup_pmnt(sup_id, pmnt_id, pmnt_amount, total, pmnt_date) VALUES(@suppid, @pmntid, @pmntamount, @total, @date);";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@suppid", suppid);
                    cmd.Parameters.AddWithValue("@pmntid", pmntid);
                    cmd.Parameters.AddWithValue("@pmntamount", pmntamount);
                    cmd.Parameters.AddWithValue("@total", total);
                    cmd.Parameters.AddWithValue("@date", date);

                    MySqlDataReader reader = cmd.ExecuteReader();

                    MessageBox.Show("Done");

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void UC_Supplier_Load(object sender, EventArgs e)
        {

        }
    }
}
