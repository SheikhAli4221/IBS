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
    public partial class InventoryManager : Form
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

        public InventoryManager()
        {
            InitializeComponent();
            LoadUserControl(new Home());
        }

        private void InventoryManager_Load(object sender, EventArgs e)
        {
            MakeButtonRounded(button8);
            MakeButtonRounded(button9);
            MakeButtonRounded(button10);
            MakeButtonRounded(button11);
            MakeButtonRounded(button5);
            MakeButtonRounded(button12);
            MakeButtonRounded(buttonExit);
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

        private void LoadUserControl(UserControl uc)
        {
            pnlContent.Controls.Clear();       // Clear old content
            uc.Dock = DockStyle.Fill;                // Make it fill the panel
            pnlContent.Controls.Add(uc);       // Add new control
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            Login adminForm = new Login();
            adminForm.Show();
            this.Hide();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            ActivateButton(button9);
            LoadUserControl(new MR_Entry());
        }

        private void button10_Click(object sender, EventArgs e)
        {
            ActivateButton(button10);
            LoadUserControl(new MR_Low());
        }

        private void button11_Click(object sender, EventArgs e)
        {
            ActivateButton(button11);
            LoadUserControl(new MR_Manage());
        }

        private void button12_Click(object sender, EventArgs e)
        {
            ActivateButton(button12);
            LoadUserControl(new MR_Damage2());
        }

        private void button8_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            ActivateButton(button5);
            LoadUserControl(new Home());
        }
    }
}
