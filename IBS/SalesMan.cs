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

namespace Billing_Solution
{
    public partial class SalesMan : Form
    {
        private Button activeButton = null;

        private void ActivateButton(Button clickedButton)
        {
            if (activeButton != null)
            {
                activeButton.BackColor = Color.Snow; // reset previous
                activeButton.ForeColor = Color.Black;
            }

            activeButton = clickedButton;
            activeButton.BackColor = Color.DeepSkyBlue; // highlight color
            activeButton.ForeColor = Color.Black;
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
        public SalesMan()
        {
            InitializeComponent();
            LoadUserControl(new Home());
            MakeButtonRounded(button8);
            MakeButtonRounded(btnMainMenu);
            MakeButtonRounded(btnGenerateInvoice);
            MakeButtonRounded(btnOrderHistory);
            MakeButtonRounded(btnStockCheck);
            MakeButtonRounded(btnLogOut);
        }

        private void LoadUserControl(UserControl uc)
        {
            pnlContent.Controls.Clear();       // Clear old content
            uc.Dock = DockStyle.Fill;                // Make it fill the panel
            pnlContent.Controls.Add(uc);       // Add new control
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void pnlSidebar_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnMainMenu_Click(object sender, EventArgs e)
        {
            LoadUserControl(new Home());
            ActivateButton(btnMainMenu);
        }

        private void btnGenerateInvoice_Click(object sender, EventArgs e)
        {
            LoadUserControl(new ZH_GenerateInvoice());
            ActivateButton(btnGenerateInvoice);
        }

        private void btnOrderHistory_Click(object sender, EventArgs e)
        {
            LoadUserControl(new ZH_OrderHistory());
            ActivateButton(btnOrderHistory);
        }

        private void btnStockCheck_Click(object sender, EventArgs e)
        {
            LoadUserControl(new ZH_StockCheck());
            ActivateButton(btnStockCheck);
        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            Login adminForm = new Login();
            adminForm.Show();
            this.Hide();
        }

        private void SalesManDashboard_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void pnlHeader_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnlContent_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button8_Click(object sender, EventArgs e)
        {

        }
    }
}

