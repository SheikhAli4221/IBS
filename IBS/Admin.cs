using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace IBS
{
    public partial class Admin : Form
    {

        public Admin()
        {
            InitializeComponent();
            LoadUserControl(new Home());
            MakeButtonRounded(button1);
            MakeButtonRounded(button2);
            MakeButtonRounded(button3);
            MakeButtonRounded(button4);
            MakeButtonRounded(button5);
            MakeButtonRounded(button6);
            MakeButtonRounded(button7);
            MakeButtonRounded(button8);
            MakeButtonRounded(button10);
            MakeButtonRounded(button12);
            MakeButtonRounded(btnGenerateInvoice);
            MakeButtonRounded(btnOrderHistory);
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
        private void Admin_Load(object sender, EventArgs e)
        {
        }



        private void splitContainer1_Panel2_Paint(object sender, PaintEventArgs e)
        {
            // Yahaan per custom drawing ya background set kar sakte ho
            e.Graphics.FillRectangle(Brushes.LightGray, e.ClipRectangle);
        }



        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void LoadUserControl(UserControl uc)
        {
            Panel.Controls.Clear();       // Clear old content
            uc.Dock = DockStyle.Fill;                // Make it fill the panel
            Panel.Controls.Add(uc);       // Add new control
        }

        private void button2_Click(object sender, EventArgs e)
        {
            LoadUserControl(new ManagingUsers());
            ActivateButton(button2);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            LoadUserControl(new SalesReport());
            ActivateButton(button3);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            LoadUserControl(new Supplier());
            ActivateButton(button4);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            LoadUserControl(new Inventory());
            ActivateButton(button5);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Login adminForm = new Login();
            adminForm.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ActivateButton(button1);
        }

        private void button7_Click(object sender, EventArgs e)
        {
            LoadUserControl(new SupplierDetails());
            ActivateButton(button7);
        }

        private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button8_Click(object sender, EventArgs e)
        {
            LoadUserControl(new Home());
            ActivateButton(button8);
        }

        private void button10_Click(object sender, EventArgs e)
        {
            LoadUserControl(new Low());
            ActivateButton(button10);
        }

        private void button12_Click(object sender, EventArgs e)
        {
            LoadUserControl(new Damage());
            ActivateButton(button12);
        }

        private void btnGenerateInvoice_Click(object sender, EventArgs e)
        {
            LoadUserControl(new GenerateInvoice());
            ActivateButton(btnGenerateInvoice);
        }

        private void btnOrderHistory_Click(object sender, EventArgs e)
        {
            LoadUserControl(new OrderHistory());
            ActivateButton(btnOrderHistory);
        }
    }
}
