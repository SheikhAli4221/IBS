namespace Billing_Solution
{
    partial class MR_Manage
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
            dataGridViewInventory = new DataGridView();
            button1 = new Button();
            textBox1 = new TextBox();
            label1 = new Label();
            btnRemoveStock = new Button();
            panel2 = new Panel();
            panel1 = new Panel();
            textBox3 = new TextBox();
            textBox2 = new TextBox();
            btnRemoveWhole = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewInventory).BeginInit();
            panel2.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridViewInventory
            // 
            dataGridViewInventory.AllowUserToOrderColumns = true;
            dataGridViewInventory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewInventory.BackgroundColor = Color.LightGray;
            dataGridViewInventory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewInventory.Dock = DockStyle.Fill;
            dataGridViewInventory.Location = new Point(0, 0);
            dataGridViewInventory.Margin = new Padding(2);
            dataGridViewInventory.Name = "dataGridViewInventory";
            dataGridViewInventory.RowHeadersVisible = false;
            dataGridViewInventory.RowHeadersWidth = 62;
            dataGridViewInventory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewInventory.Size = new Size(1129, 575);
            dataGridViewInventory.TabIndex = 7;
            dataGridViewInventory.CellContentClick += dataGridViewInventory_CellContentClick;
            // 
            // button1
            // 
            button1.BackColor = Color.DeepSkyBlue;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Popup;
            button1.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.Black;
            button1.Location = new Point(224, 113);
            button1.Margin = new Padding(2);
            button1.Name = "button1";
            button1.Size = new Size(90, 27);
            button1.TabIndex = 8;
            button1.Text = "Search";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(40, 113);
            textBox1.Margin = new Padding(2);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "Search";
            textBox1.Size = new Size(161, 27);
            textBox1.TabIndex = 7;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Copperplate Gothic Bold", 28F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(0, 0);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(405, 53);
            label1.TabIndex = 0;
            label1.Text = "Manage Stock";
            // 
            // btnRemoveStock
            // 
            btnRemoveStock.BackColor = Color.DeepSkyBlue;
            btnRemoveStock.Cursor = Cursors.Hand;
            btnRemoveStock.FlatStyle = FlatStyle.Flat;
            btnRemoveStock.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            btnRemoveStock.ForeColor = Color.Black;
            btnRemoveStock.ImageAlign = ContentAlignment.MiddleRight;
            btnRemoveStock.Location = new Point(927, 103);
            btnRemoveStock.Margin = new Padding(2);
            btnRemoveStock.Name = "btnRemoveStock";
            btnRemoveStock.Size = new Size(155, 37);
            btnRemoveStock.TabIndex = 4;
            btnRemoveStock.Text = "Remove Quantity";
            btnRemoveStock.UseVisualStyleBackColor = false;
            btnRemoveStock.Click += btnRemoveStock_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.Gainsboro;
            panel2.Controls.Add(dataGridViewInventory);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 145);
            panel2.Margin = new Padding(2);
            panel2.Name = "panel2";
            panel2.Size = new Size(1129, 575);
            panel2.TabIndex = 3;
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightSkyBlue;
            panel1.Controls.Add(textBox3);
            panel1.Controls.Add(textBox2);
            panel1.Controls.Add(btnRemoveWhole);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(textBox1);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(btnRemoveStock);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(2);
            panel1.Name = "panel1";
            panel1.Size = new Size(1129, 145);
            panel1.TabIndex = 2;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(756, 63);
            textBox3.Margin = new Padding(2);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(214, 27);
            textBox3.TabIndex = 10;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(974, 63);
            textBox2.Margin = new Padding(2);
            textBox2.Name = "textBox2";
            textBox2.PlaceholderText = "Quantity";
            textBox2.Size = new Size(101, 27);
            textBox2.TabIndex = 8;
            // 
            // btnRemoveWhole
            // 
            btnRemoveWhole.BackColor = Color.DeepSkyBlue;
            btnRemoveWhole.Cursor = Cursors.Hand;
            btnRemoveWhole.FlatStyle = FlatStyle.Flat;
            btnRemoveWhole.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            btnRemoveWhole.ForeColor = Color.Black;
            btnRemoveWhole.ImageAlign = ContentAlignment.MiddleLeft;
            btnRemoveWhole.Location = new Point(756, 103);
            btnRemoveWhole.Margin = new Padding(2);
            btnRemoveWhole.Name = "btnRemoveWhole";
            btnRemoveWhole.Size = new Size(166, 37);
            btnRemoveWhole.TabIndex = 9;
            btnRemoveWhole.Text = "Remove Whole";
            btnRemoveWhole.TextAlign = ContentAlignment.MiddleRight;
            btnRemoveWhole.UseVisualStyleBackColor = false;
            btnRemoveWhole.Click += btnRemoveWhole_Click;
            // 
            // MR_Manage
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightGray;
            Controls.Add(panel2);
            Controls.Add(panel1);
            Margin = new Padding(2);
            Name = "MR_Manage";
            Size = new Size(1129, 720);
            Load += MR_Manage_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewInventory).EndInit();
            panel2.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private DataGridView dataGridViewInventory;
        private Button button1;
        private TextBox textBox1;
        private Label label1;
        private Button btnRemoveStock;
        private Panel panel2;
        private Panel panel1;
        private Button btnRemoveWhole;
        private TextBox textBox3;
        private TextBox textBox2;
    }
}
