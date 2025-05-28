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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace IBS
{
    public partial class ManagingUsers : UserControl
    {
        public ManagingUsers()
        {
            InitializeComponent();
            MakeButtonRounded(button1);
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

        private void LoadData()
        {
            using (MySqlConnection conn = DBConnector.GetConnection())
            {
                try
                {
                    conn.Open();
                    string query = "SELECT u.u_id AS UserID, u.u_name AS UserName, u.u_role AS Role, u.u_cnic AS CNIC, c.u_email AS Email, c.u_phone AS Phone\r\nFROM user u\r\nJOIN user_contact c ON u.u_id = c.u_id;"; // your table or custom SELECT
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


        private void UC_ManagingUsers_Load(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text;
            string cnic = textBox2.Text;
            string role = textBox4.Text;
            string userId = textBox5.Text;
            string email = textBox3.Text;
            string contact = textBox6.Text;

            try
            {
                using (MySqlConnection conn = DBConnector.GetConnection())
                {
                    conn.Open();
                    string query = "INSERT INTO user(u_id, u_name, u_cnic, u_role)\r\nVALUES\r\n(@userid, @username, @cnic, @role);\r\n\r\nINSERT INTO user_contact(u_id, u_email, u_phone)\r\nVALUES\r\n(@userid, @email, @contact)";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@cnic", cnic);
                    cmd.Parameters.AddWithValue("@role", role);
                    cmd.Parameters.AddWithValue("@userid", userId);
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@contact", contact);
                    
                    MySqlDataReader reader = cmd.ExecuteReader();

                    reader.Close();
                    MessageBox.Show("User Addded.");
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            string userId = textBox5.Text;
            string cnic = textBox2.Text;

            try
            {
                using (MySqlConnection conn = DBConnector.GetConnection())
                {
                    conn.Open();
                    string query = "DELETE FROM user\r\nWHERE u_id = @userid AND u_cnic = @cnic;";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@userid", userId);
                    cmd.Parameters.AddWithValue("@cnic", cnic);

                    MySqlDataReader reader = cmd.ExecuteReader();

                    reader.Close();
                    MessageBox.Show("User Deleted.");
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
