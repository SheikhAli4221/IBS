namespace Billing_Solution
{
    partial class SalesMan
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SalesMan));
            pnlSidebar = new Panel();
            button8 = new Button();
            pictureBox7 = new PictureBox();
            btnStockCheck = new Button();
            pictureBox10 = new PictureBox();
            btnLogOut = new Button();
            pictureBox6 = new PictureBox();
            pictureBox5 = new PictureBox();
            pictureBox4 = new PictureBox();
            btnMainMenu = new Button();
            btnGenerateInvoice = new Button();
            btnOrderHistory = new Button();
            pnlContent = new Panel();
            pnlSidebar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox10).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.Snow;
            pnlSidebar.Controls.Add(button8);
            pnlSidebar.Controls.Add(pictureBox7);
            pnlSidebar.Controls.Add(btnStockCheck);
            pnlSidebar.Controls.Add(pictureBox10);
            pnlSidebar.Controls.Add(btnLogOut);
            pnlSidebar.Controls.Add(pictureBox6);
            pnlSidebar.Controls.Add(pictureBox5);
            pnlSidebar.Controls.Add(pictureBox4);
            pnlSidebar.Controls.Add(btnMainMenu);
            pnlSidebar.Controls.Add(btnGenerateInvoice);
            pnlSidebar.Controls.Add(btnOrderHistory);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(284, 720);
            pnlSidebar.TabIndex = 0;
            pnlSidebar.Paint += pnlSidebar_Paint;
            // 
            // button8
            // 
            button8.BackColor = Color.Transparent;
            button8.BackgroundImageLayout = ImageLayout.None;
            button8.FlatStyle = FlatStyle.Popup;
            button8.Font = new Font("Arial Rounded MT Bold", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button8.ForeColor = Color.DeepSkyBlue;
            button8.Location = new Point(2, 28);
            button8.Margin = new Padding(2);
            button8.Name = "button8";
            button8.Size = new Size(282, 61);
            button8.TabIndex = 24;
            button8.Text = "Sales Man";
            button8.UseVisualStyleBackColor = false;
            button8.Click += button8_Click;
            // 
            // pictureBox7
            // 
            pictureBox7.Image = (Image)resources.GetObject("pictureBox7.Image");
            pictureBox7.Location = new Point(20, 415);
            pictureBox7.Name = "pictureBox7";
            pictureBox7.Size = new Size(42, 49);
            pictureBox7.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox7.TabIndex = 15;
            pictureBox7.TabStop = false;
            // 
            // btnStockCheck
            // 
            btnStockCheck.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnStockCheck.BackColor = Color.Transparent;
            btnStockCheck.FlatAppearance.BorderSize = 0;
            btnStockCheck.FlatStyle = FlatStyle.Popup;
            btnStockCheck.Font = new Font("Arial", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnStockCheck.ForeColor = Color.Black;
            btnStockCheck.Location = new Point(20, 415);
            btnStockCheck.Margin = new Padding(0);
            btnStockCheck.Name = "btnStockCheck";
            btnStockCheck.Padding = new Padding(5, 10, 5, 10);
            btnStockCheck.Size = new Size(236, 48);
            btnStockCheck.TabIndex = 14;
            btnStockCheck.Text = "          Check Stock";
            btnStockCheck.UseVisualStyleBackColor = false;
            btnStockCheck.Click += btnStockCheck_Click;
            // 
            // pictureBox10
            // 
            pictureBox10.Image = (Image)resources.GetObject("pictureBox10.Image");
            pictureBox10.Location = new Point(49, 623);
            pictureBox10.Name = "pictureBox10";
            pictureBox10.Size = new Size(45, 60);
            pictureBox10.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox10.TabIndex = 20;
            pictureBox10.TabStop = false;
            // 
            // btnLogOut
            // 
            btnLogOut.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnLogOut.BackColor = Color.DeepSkyBlue;
            btnLogOut.FlatAppearance.BorderSize = 0;
            btnLogOut.FlatStyle = FlatStyle.Popup;
            btnLogOut.Font = new Font("Arial", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogOut.ForeColor = Color.Black;
            btnLogOut.Location = new Point(49, 623);
            btnLogOut.Margin = new Padding(0);
            btnLogOut.Name = "btnLogOut";
            btnLogOut.Padding = new Padding(5, 10, 5, 10);
            btnLogOut.Size = new Size(174, 60);
            btnLogOut.TabIndex = 19;
            btnLogOut.Text = "    Log Out";
            btnLogOut.UseVisualStyleBackColor = false;
            btnLogOut.Click += btnLogOut_Click;
            // 
            // pictureBox6
            // 
            pictureBox6.Image = (Image)resources.GetObject("pictureBox6.Image");
            pictureBox6.Location = new Point(20, 347);
            pictureBox6.Name = "pictureBox6";
            pictureBox6.Size = new Size(42, 49);
            pictureBox6.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox6.TabIndex = 16;
            pictureBox6.TabStop = false;
            // 
            // pictureBox5
            // 
            pictureBox5.Image = (Image)resources.GetObject("pictureBox5.Image");
            pictureBox5.Location = new Point(20, 277);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(42, 49);
            pictureBox5.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox5.TabIndex = 17;
            pictureBox5.TabStop = false;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(20, 215);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(42, 50);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 18;
            pictureBox4.TabStop = false;
            // 
            // btnMainMenu
            // 
            btnMainMenu.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnMainMenu.BackColor = Color.Transparent;
            btnMainMenu.FlatAppearance.BorderSize = 0;
            btnMainMenu.FlatStyle = FlatStyle.Popup;
            btnMainMenu.Font = new Font("Arial", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMainMenu.ForeColor = Color.Black;
            btnMainMenu.Location = new Point(20, 215);
            btnMainMenu.Margin = new Padding(0);
            btnMainMenu.Name = "btnMainMenu";
            btnMainMenu.Padding = new Padding(5, 10, 5, 10);
            btnMainMenu.Size = new Size(236, 50);
            btnMainMenu.TabIndex = 10;
            btnMainMenu.Text = "Home";
            btnMainMenu.UseVisualStyleBackColor = false;
            btnMainMenu.Click += btnMainMenu_Click;
            // 
            // btnGenerateInvoice
            // 
            btnGenerateInvoice.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnGenerateInvoice.BackColor = Color.Transparent;
            btnGenerateInvoice.FlatAppearance.BorderSize = 0;
            btnGenerateInvoice.FlatStyle = FlatStyle.Popup;
            btnGenerateInvoice.Font = new Font("Arial", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGenerateInvoice.ForeColor = Color.Black;
            btnGenerateInvoice.Location = new Point(20, 277);
            btnGenerateInvoice.Margin = new Padding(0);
            btnGenerateInvoice.Name = "btnGenerateInvoice";
            btnGenerateInvoice.Padding = new Padding(5, 10, 5, 10);
            btnGenerateInvoice.Size = new Size(236, 49);
            btnGenerateInvoice.TabIndex = 11;
            btnGenerateInvoice.Text = "  Invoice";
            btnGenerateInvoice.UseVisualStyleBackColor = false;
            btnGenerateInvoice.Click += btnGenerateInvoice_Click;
            // 
            // btnOrderHistory
            // 
            btnOrderHistory.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnOrderHistory.BackColor = Color.Transparent;
            btnOrderHistory.FlatAppearance.BorderSize = 0;
            btnOrderHistory.FlatStyle = FlatStyle.Popup;
            btnOrderHistory.Font = new Font("Arial", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnOrderHistory.ForeColor = Color.Black;
            btnOrderHistory.Location = new Point(23, 347);
            btnOrderHistory.Margin = new Padding(0);
            btnOrderHistory.Name = "btnOrderHistory";
            btnOrderHistory.Padding = new Padding(5, 10, 5, 10);
            btnOrderHistory.Size = new Size(233, 49);
            btnOrderHistory.TabIndex = 12;
            btnOrderHistory.Text = " History";
            btnOrderHistory.UseVisualStyleBackColor = false;
            btnOrderHistory.Click += btnOrderHistory_Click;
            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.LightGray;
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(284, 0);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1078, 720);
            pnlContent.TabIndex = 2;
            pnlContent.Paint += pnlContent_Paint;
            // 
            // SalesMan
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.HighlightText;
            ClientSize = new Size(1362, 720);
            Controls.Add(pnlContent);
            Controls.Add(pnlSidebar);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Margin = new Padding(3, 4, 3, 4);
            Name = "SalesMan";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Salesman Dashboard";
            Load += SalesManDashboard_Load;
            pnlSidebar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox7).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox10).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSidebar;
        private Panel pnlContent;
        private PictureBox pictureBox10;
        private Button btnLogOut;
        private PictureBox pictureBox7;
        private PictureBox pictureBox6;
        private PictureBox pictureBox5;
        private PictureBox pictureBox4;
        private Button btnMainMenu;
        private Button btnGenerateInvoice;
        private Button btnOrderHistory;
        private Button btnStockCheck;
        private Button button8;
        private PictureBox pictureBox1;
    }
}