namespace Billing_Solution
{
    partial class Home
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Home));
            lbDashboard = new Label();
            panel5 = new Panel();
            chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            label6 = new Label();
            panel3 = new Panel();
            pictureBox3 = new PictureBox();
            label4 = new Label();
            MEarnings = new Label();
            label3 = new Label();
            panel2 = new Panel();
            pictureBox2 = new PictureBox();
            TPrice = new Label();
            TEarning = new Label();
            label1 = new Label();
            panel1 = new Panel();
            panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chart1).BeginInit();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // lbDashboard
            // 
            lbDashboard.BackColor = Color.Silver;
            lbDashboard.FlatStyle = FlatStyle.Flat;
            lbDashboard.Font = new Font("Copperplate Gothic Bold", 28.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbDashboard.ForeColor = Color.Black;
            lbDashboard.Location = new Point(-2, -56);
            lbDashboard.Name = "lbDashboard";
            lbDashboard.Size = new Size(348, 56);
            lbDashboard.TabIndex = 11;
            lbDashboard.Text = "Dashboard";
            // 
            // panel5
            // 
            panel5.Controls.Add(chart1);
            panel5.Controls.Add(label6);
            panel5.Location = new Point(24, 364);
            panel5.Name = "panel5";
            panel5.Size = new Size(1039, 306);
            panel5.TabIndex = 10;
            // 
            // chart1
            // 
            chart1.BackColor = Color.Snow;
            chartArea1.Name = "ChartArea1";
            chart1.ChartAreas.Add(chartArea1);
            chart1.Dock = DockStyle.Fill;
            legend1.Name = "Legend1";
            chart1.Legends.Add(legend1);
            chart1.Location = new Point(0, 0);
            chart1.Name = "chart1";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chart1.Series.Add(series1);
            chart1.Size = new Size(1039, 306);
            chart1.TabIndex = 1;
            chart1.Text = "chart1";
            chart1.Click += chart1_Click;
            // 
            // label6
            // 
            label6.Font = new Font("Nirmala UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(3, 0);
            label6.Name = "label6";
            label6.Size = new Size(181, 35);
            label6.TabIndex = 0;
            label6.Text = "Sales Graph";
            label6.Click += label6_Click;
            // 
            // panel3
            // 
            panel3.BackColor = Color.Snow;
            panel3.Controls.Add(pictureBox3);
            panel3.Controls.Add(label4);
            panel3.Controls.Add(MEarnings);
            panel3.Controls.Add(label3);
            panel3.Location = new Point(542, 140);
            panel3.Name = "panel3";
            panel3.Size = new Size(521, 179);
            panel3.TabIndex = 9;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.InitialImage = (Image)resources.GetObject("pictureBox3.InitialImage");
            pictureBox3.Location = new Point(379, 16);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(124, 134);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 3;
            pictureBox3.TabStop = false;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(147, 159);
            label4.Name = "label4";
            label4.Size = new Size(95, 20);
            label4.TabIndex = 2;
            label4.Text = "Last 30 Days ";
            // 
            // MEarnings
            // 
            MEarnings.Font = new Font("Nirmala UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            MEarnings.Location = new Point(26, 16);
            MEarnings.Name = "MEarnings";
            MEarnings.Size = new Size(198, 35);
            MEarnings.TabIndex = 0;
            MEarnings.Text = "Mothly Earnings";
            // 
            // label3
            // 
            label3.Font = new Font("Tahoma", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.DarkOrange;
            label3.Location = new Point(26, 61);
            label3.Name = "label3";
            label3.Size = new Size(338, 89);
            label3.TabIndex = 1;
            // 
            // panel2
            // 
            panel2.BackColor = Color.Snow;
            panel2.BackgroundImageLayout = ImageLayout.Zoom;
            panel2.Controls.Add(pictureBox2);
            panel2.Controls.Add(TPrice);
            panel2.Controls.Add(TEarning);
            panel2.Location = new Point(24, 140);
            panel2.Name = "panel2";
            panel2.Size = new Size(502, 179);
            panel2.TabIndex = 8;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.InitialImage = (Image)resources.GetObject("pictureBox2.InitialImage");
            pictureBox2.Location = new Point(343, 16);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(133, 134);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 3;
            pictureBox2.TabStop = false;
            // 
            // TPrice
            // 
            TPrice.Font = new Font("Tahoma", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            TPrice.ForeColor = Color.DarkOrange;
            TPrice.Location = new Point(14, 61);
            TPrice.Name = "TPrice";
            TPrice.Size = new Size(310, 89);
            TPrice.TabIndex = 1;
            // 
            // TEarning
            // 
            TEarning.Font = new Font("Nirmala UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            TEarning.Location = new Point(14, 16);
            TEarning.Name = "TEarning";
            TEarning.Size = new Size(181, 35);
            TEarning.TabIndex = 0;
            TEarning.Text = "Today Earnings";
            // 
            // label1
            // 
            label1.BackColor = Color.Transparent;
            label1.FlatStyle = FlatStyle.Flat;
            label1.Font = new Font("Copperplate Gothic Bold", 28.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(348, 56);
            label1.TabIndex = 12;
            label1.Text = "Home";
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightSkyBlue;
            panel1.Controls.Add(label1);
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(2);
            panel1.Name = "panel1";
            panel1.Size = new Size(1129, 118);
            panel1.TabIndex = 13;
            // 
            // Home
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightGray;
            Controls.Add(lbDashboard);
            Controls.Add(panel5);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Margin = new Padding(2);
            Name = "Home";
            Size = new Size(1129, 720);
            panel5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)chart1).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label lbDashboard;
        private Panel panel5;
        private PictureBox pictureBox9;
        private Label label6;
        private Panel panel3;
        private PictureBox pictureBox3;
        private Label label4;
        private Label MEarnings;
        private Label label3;
        private Panel panel2;
        private PictureBox pictureBox2;
        private Label label2;
        private Label TPrice;
        private Label TEarning;
        private Label label1;
        private Panel panel1;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
    }
}
