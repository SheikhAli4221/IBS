using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Billing_Solution
{
    public partial class MR_Low : UserControl
    {
        public MR_Low()
        {
            
            InitializeComponent();
            LoadData();
        }
        private void LoadData()
        {
            using (MySqlConnection conn = DBConnector.GetConnection())
            {
                    try
                    {
                        conn.Open();
                        string query = "SELECT prod_id AS ProductID, prod_name AS ProductName, quantity AS Quantity, category AS Category, buy_price AS BuyPrice FROM stock WHERE quantity < 10"; // your table or custom SELECT
                        MySqlCommand cmd = new MySqlCommand(query, conn);
                        MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        dataGridViewInventoryLow.DataSource = dt; // bind to DataGridView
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
