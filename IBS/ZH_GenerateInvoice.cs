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
    public partial class ZH_GenerateInvoice : UserControl
    {
        public ZH_GenerateInvoice()
        {
            InitializeComponent();
            LoadProductNames();
            MakeButtonRounded(btnCalculate);
            MakeButtonRounded(btnPrint);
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
        private void UpdateGrandTotal()
        {
            decimal grandTotal = 0;

            foreach (DataGridViewRow row in dataGridViewInvoice.Rows)
            {
                if (row.Cells["Total"].Value != null)
                {
                    grandTotal += Convert.ToDecimal(row.Cells["Total"].Value);
                }
            }

            textBox2.Text = grandTotal.ToString("0.00");
        }


        private void maskedTextBox1_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void dataGridViewInvoice_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            CalculateChange();
        }




        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void ZH_GenerateInvoice_Load(object sender, EventArgs e)
        {

        }

        private void LoadProductNames()
        {
            using (MySqlConnection conn = DBConnector.GetConnection())
            {
                try
                {
                    conn.Open();
                    string query = "SELECT prod_name FROM stock";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    MySqlDataReader reader = cmd.ExecuteReader();

                    AutoCompleteStringCollection collection = new AutoCompleteStringCollection();

                    while (reader.Read())
                    {
                        string name = reader.GetString("prod_name");
                        comboBox1.Items.Add(name);         // For dropdown
                        collection.Add(name);                    // For auto-complete
                    }

                    comboBox1.AutoCompleteCustomSource = collection;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string productName = comboBox1.Text.Trim();
            int quantityRequested;

            if (!int.TryParse(textBox3.Text, out quantityRequested) || quantityRequested <= 0)
            {
                MessageBox.Show("Please enter a valid quantity.");
                return;
            }

            using (MySqlConnection conn = DBConnector.GetConnection())
            {
                try
                {
                    conn.Open();

                    // 1. Fetch product details
                    string fetchQuery = "SELECT prod_id, sale_price, quantity FROM stock WHERE prod_name = @name";
                    MySqlCommand fetchCmd = new MySqlCommand(fetchQuery, conn);
                    fetchCmd.Parameters.AddWithValue("@name", productName);

                    using (MySqlDataReader reader = fetchCmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int prodId = Convert.ToInt32(reader["prod_id"]);
                            decimal price = Convert.ToDecimal(reader["sale_price"]);
                            int availableStock = Convert.ToInt32(reader["quantity"]);

                            if (availableStock < quantityRequested)
                            {
                                MessageBox.Show("Insufficient stock.");
                                return;
                            }

                            // Calculate total
                            decimal total = price * quantityRequested;

                            // Add to DataGridView
                            dataGridViewInvoice.Rows.Add(prodId, productName, quantityRequested, price, total);
                            UpdateGrandTotal();

                            reader.Close();
                        }
                        else
                        {
                            MessageBox.Show("Product not found.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void comboBox1_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            LoadProductNames();
        }

        private void CalculateChange()
        {
            decimal grandTotal, amountGiven;

            if (decimal.TryParse(textBox2.Text, out grandTotal) &&
                decimal.TryParse(textBoxAmountGiven.Text, out amountGiven))
            {
                decimal change = amountGiven - grandTotal;

                if (change < 0)
                {
                    textBox1.Text = "Insufficient amount";
                }
                else
                {
                    textBox1.Text = change.ToString("0.00");
                }
            }
            else
            {
                textBox1.Text = "Invalid input";
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (dataGridViewInvoice.Rows.Count == 0)
            {
                MessageBox.Show("No products in invoice.");
                return;
            }

            using (MySqlConnection conn = DBConnector.GetConnection())
            {
                conn.Open();
                MySqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    // 1. Insert Invoice
                    string insertInvoice = "INSERT INTO invoice (inv_date, grand_total) VALUES (@date, @total)";
                    MySqlCommand cmdInvoice = new MySqlCommand(insertInvoice, conn, transaction);
                    cmdInvoice.Parameters.AddWithValue("@date", DateTime.Now.Date);
                    cmdInvoice.Parameters.AddWithValue("@total", Convert.ToDecimal(textBox2.Text));
                    cmdInvoice.ExecuteNonQuery();

                    int inv_id = (int)cmdInvoice.LastInsertedId;

                    // 2. Insert each order line + Update stock
                    foreach (DataGridViewRow row in dataGridViewInvoice.Rows)
                    {
                        if (row.IsNewRow) continue;  // 💡 skip the empty last row
                        int prod_id = Convert.ToInt32(row.Cells["ProductID"].Value);
                        int quantity = Convert.ToInt32(row.Cells["Quantity"].Value);
                        decimal total = Convert.ToDecimal(row.Cells["Total"].Value);


                        // Insert into `order`
                        string orderQuery = "INSERT INTO `order` (inv_id, prod_id, ord_quantity, ord_total) VALUES (@inv_id, @prod_id, @qty, @total)";
                        MySqlCommand cmdOrder = new MySqlCommand(orderQuery, conn, transaction);
                        cmdOrder.Parameters.AddWithValue("@inv_id", inv_id);
                        cmdOrder.Parameters.AddWithValue("@prod_id", prod_id);
                        cmdOrder.Parameters.AddWithValue("@qty", quantity);
                        cmdOrder.Parameters.AddWithValue("@total", total);
                        cmdOrder.ExecuteNonQuery();

                        // Update stock
                        string updateStock = "UPDATE stock SET quantity = quantity - @qty WHERE prod_id = @prod_id";
                        MySqlCommand cmdStock = new MySqlCommand(updateStock, conn, transaction);
                        cmdStock.Parameters.AddWithValue("@qty", quantity);
                        cmdStock.Parameters.AddWithValue("@prod_id", prod_id);
                        cmdStock.ExecuteNonQuery();
                    }

                    transaction.Commit();
                    MessageBox.Show("Invoice saved and stock updated successfully!", "Success");

                    // Optional: Clear UI
                    dataGridViewInvoice.Rows.Clear();
                    textBox2.Text = "";
                    textBoxAmountGiven.Text = "";
                    textBox1.Text = "";
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("Error: " + ex.Message, "Failed");
                }
            }
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }
    }
}
