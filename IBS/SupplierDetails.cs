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
    public partial class SupplierDetails : UserControl
    {
        public SupplierDetails()
        {
            InitializeComponent();
            MakeButtonRounded(button2);
            MakeButtonRounded(button1);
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
        private void LoadData()
        {
            using (MySqlConnection conn = DBConnector.GetConnection())
            {
                try
                {
                    conn.Open();
                    string query = "SELECT u.sup_id AS SupplierID, u.sup_name AS SupplierName, u.sup_role AS Role, u.sup_company AS Company, c.sup_email AS Email, c.sup_phone AS Phone\r\nFROM supplier u\r\nJOIN sup_contact c ON u.sup_id = c.sup_id;"; // your table or custom SELECT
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

        private void button1_Click(object sender, EventArgs e)
        {
            string suppname = textBox1.Text;
            string suppid = textBox2.Text;
            string company = textBox3.Text;
            string role = textBox4.Text;
            string email = textBox5.Text;
            string phone = textBox6.Text;

            try
            {
                using (MySqlConnection conn = DBConnector.GetConnection())
                {
                    conn.Open();
                    string query = "INSERT INTO supplier(sup_id, sup_name, sup_company, sup_role)\r\nVALUES\r\n(@suppid, @suppname, @company, @role);\r\n\r\nINSERT INTO sup_contact(sup_id, sup_email, sup_phone)\r\nVALUES\r\n(@suppid, @email, @phone);";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@suppname", suppname);
                    cmd.Parameters.AddWithValue("@suppid", suppid);
                    cmd.Parameters.AddWithValue("@company", company);
                    cmd.Parameters.AddWithValue("@role", role);
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@phone", phone);

                    MySqlDataReader reader = cmd.ExecuteReader();

                    reader.Close();
                    MessageBox.Show("Supplier Addded.");
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }


        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            string suppname = textBox1.Text;
            string suppid = textBox2.Text;

            try
            {
                using (MySqlConnection conn = DBConnector.GetConnection())
                {
                    conn.Open();
                    string query = "DELETE FROM supplier\r\nWHERE sup_id = @suppid AND sup_name = @suppname;";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@suppid", suppid);
                    cmd.Parameters.AddWithValue("@suppname", suppname);

                    MySqlDataReader reader = cmd.ExecuteReader();

                    reader.Close();
                    MessageBox.Show("Supplier Deleted.");
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        
        }
    }
}
