namespace Billing_Solution
{
    partial class MR_Low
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
            dataGridViewInventoryLow = new DataGridView();
            label1 = new Label();
            panel2 = new Panel();
            panel1 = new Panel();
            ((System.ComponentModel.ISupportInitialize)dataGridViewInventoryLow).BeginInit();
            panel2.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridViewInventoryLow
            // 
            dataGridViewInventoryLow.AllowUserToOrderColumns = true;
            dataGridViewInventoryLow.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewInventoryLow.BackgroundColor = Color.LightGray;
            dataGridViewInventoryLow.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewInventoryLow.Dock = DockStyle.Fill;
            dataGridViewInventoryLow.Location = new Point(0, 0);
            dataGridViewInventoryLow.Margin = new Padding(2);
            dataGridViewInventoryLow.Name = "dataGridViewInventoryLow";
            dataGridViewInventoryLow.RowHeadersVisible = false;
            dataGridViewInventoryLow.RowHeadersWidth = 62;
            dataGridViewInventoryLow.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewInventoryLow.Size = new Size(1129, 575);
            dataGridViewInventoryLow.TabIndex = 7;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Copperplate Gothic Bold", 28F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(2, 0);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(307, 53);
            label1.TabIndex = 0;
            label1.Text = "Low Stock";
            // 
            // panel2
            // 
            panel2.BackColor = Color.Gainsboro;
            panel2.Controls.Add(dataGridViewInventoryLow);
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
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(2);
            panel1.Name = "panel1";
            panel1.Size = new Size(1129, 145);
            panel1.TabIndex = 2;
            // 
            // MR_Low
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel2);
            Controls.Add(panel1);
            Margin = new Padding(2);
            Name = "MR_Low";
            Size = new Size(1129, 720);
            ((System.ComponentModel.ISupportInitialize)dataGridViewInventoryLow).EndInit();
            panel2.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridViewInventoryLow;
        private Label label1;
        private Panel panel2;
        private Panel panel1;
    }
}
