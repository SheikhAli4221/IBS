namespace Billing_Solution
{
    partial class ZH_OrderHistory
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
            history = new Label();
            dataGridViewHIstory = new DataGridView();
            textBoxSearch = new TextBox();
            btnSearch = new Button();
            panel1 = new Panel();
            ((System.ComponentModel.ISupportInitialize)dataGridViewHIstory).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // history
            // 
            history.BackColor = Color.Transparent;
            history.Font = new Font("Copperplate Gothic Bold", 28.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            history.Location = new Point(-1, 0);
            history.Name = "history";
            history.Size = new Size(562, 81);
            history.TabIndex = 0;
            history.Text = "Order History";
            // 
            // dataGridViewHIstory
            // 
            dataGridViewHIstory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewHIstory.BackgroundColor = Color.LightGray;
            dataGridViewHIstory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewHIstory.Location = new Point(36, 236);
            dataGridViewHIstory.Name = "dataGridViewHIstory";
            dataGridViewHIstory.RowHeadersWidth = 51;
            dataGridViewHIstory.Size = new Size(1036, 298);
            dataGridViewHIstory.TabIndex = 1;
            // 
            // textBoxSearch
            // 
            textBoxSearch.Location = new Point(434, 188);
            textBoxSearch.Name = "textBoxSearch";
            textBoxSearch.PlaceholderText = "Invoice ID";
            textBoxSearch.Size = new Size(149, 27);
            textBoxSearch.TabIndex = 2;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.DeepSkyBlue;
            btnSearch.FlatStyle = FlatStyle.Popup;
            btnSearch.Font = new Font("Nirmala UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSearch.ForeColor = Color.Black;
            btnSearch.Location = new Point(612, 184);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(114, 38);
            btnSearch.TabIndex = 3;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightSkyBlue;
            panel1.Controls.Add(history);
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(2);
            panel1.Name = "panel1";
            panel1.Size = new Size(1129, 145);
            panel1.TabIndex = 4;
            // 
            // ZH_OrderHistory
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightGray;
            Controls.Add(panel1);
            Controls.Add(btnSearch);
            Controls.Add(textBoxSearch);
            Controls.Add(dataGridViewHIstory);
            Name = "ZH_OrderHistory";
            Size = new Size(1129, 720);
            ((System.ComponentModel.ISupportInitialize)dataGridViewHIstory).EndInit();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label history;
        private DataGridView dataGridViewHIstory;
        private TextBox textBoxSearch;
        private Button btnSearch;
        private Panel panel1;
    }
}
