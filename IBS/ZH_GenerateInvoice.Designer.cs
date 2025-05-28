namespace Billing_Solution
{
    partial class ZH_GenerateInvoice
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
            label1 = new Label();
            dataGridViewInvoice = new DataGridView();
            ProductID = new DataGridViewTextBoxColumn();
            ProductName = new DataGridViewTextBoxColumn();
            Quantity = new DataGridViewTextBoxColumn();
            Price = new DataGridViewTextBoxColumn();
            Total = new DataGridViewTextBoxColumn();
            groupBoxSummary = new GroupBox();
            tableLayoutPanelSummary = new TableLayoutPanel();
            label8 = new Label();
            textBoxAmountGiven = new TextBox();
            textBox1 = new TextBox();
            label6 = new Label();
            textBox2 = new TextBox();
            label7 = new Label();
            btnCalculate = new Button();
            btnPrint = new Button();
            panel1 = new Panel();
            label2 = new Label();
            label3 = new Label();
            comboBox1 = new ComboBox();
            button1 = new Button();
            textBox3 = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dataGridViewInvoice).BeginInit();
            groupBoxSummary.SuspendLayout();
            tableLayoutPanelSummary.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Copperplate Gothic Bold", 28.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(507, 68);
            label1.TabIndex = 0;
            label1.Text = "Sales Invoice ";
            label1.Click += label1_Click;
            // 
            // dataGridViewInvoice
            // 
            dataGridViewInvoice.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewInvoice.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewInvoice.BackgroundColor = Color.LightGray;
            dataGridViewInvoice.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewInvoice.Columns.AddRange(new DataGridViewColumn[] { ProductID, ProductName, Quantity, Price, Total });
            dataGridViewInvoice.Location = new Point(78, 231);
            dataGridViewInvoice.Name = "dataGridViewInvoice";
            dataGridViewInvoice.RowHeadersWidth = 51;
            dataGridViewInvoice.Size = new Size(949, 250);
            dataGridViewInvoice.TabIndex = 1;
            dataGridViewInvoice.CellContentClick += dataGridViewInvoice_CellContentClick;
            // 
            // ProductID
            // 
            ProductID.HeaderText = "Product ID";
            ProductID.MinimumWidth = 6;
            ProductID.Name = "ProductID";
            ProductID.ReadOnly = true;
            // 
            // ProductName
            // 
            ProductName.HeaderText = "Product Name";
            ProductName.MinimumWidth = 6;
            ProductName.Name = "ProductName";
            // 
            // Quantity
            // 
            Quantity.HeaderText = "Quantity";
            Quantity.MinimumWidth = 6;
            Quantity.Name = "Quantity";
            // 
            // Price
            // 
            Price.HeaderText = "Price";
            Price.MinimumWidth = 6;
            Price.Name = "Price";
            // 
            // Total
            // 
            Total.HeaderText = "Total";
            Total.MinimumWidth = 6;
            Total.Name = "Total";
            // 
            // groupBoxSummary
            // 
            groupBoxSummary.Controls.Add(tableLayoutPanelSummary);
            groupBoxSummary.Font = new Font("Cooper Black", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBoxSummary.Location = new Point(33, 487);
            groupBoxSummary.Name = "groupBoxSummary";
            groupBoxSummary.Size = new Size(500, 180);
            groupBoxSummary.TabIndex = 3;
            groupBoxSummary.TabStop = false;
            groupBoxSummary.Text = "Invoice Summary";
            // 
            // tableLayoutPanelSummary
            // 
            tableLayoutPanelSummary.ColumnCount = 2;
            tableLayoutPanelSummary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanelSummary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanelSummary.Controls.Add(label8, 0, 4);
            tableLayoutPanelSummary.Controls.Add(textBoxAmountGiven, 1, 3);
            tableLayoutPanelSummary.Controls.Add(textBox1, 1, 4);
            tableLayoutPanelSummary.Controls.Add(label6, 0, 2);
            tableLayoutPanelSummary.Controls.Add(textBox2, 1, 2);
            tableLayoutPanelSummary.Controls.Add(label7, 0, 3);
            tableLayoutPanelSummary.Location = new Point(6, 24);
            tableLayoutPanelSummary.Name = "tableLayoutPanelSummary";
            tableLayoutPanelSummary.RowCount = 5;
            tableLayoutPanelSummary.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanelSummary.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanelSummary.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanelSummary.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanelSummary.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanelSummary.Size = new Size(500, 150);
            tableLayoutPanelSummary.TabIndex = 0;
            // 
            // label8
            // 
            label8.Font = new Font("Nirmala Text", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(3, 120);
            label8.Name = "label8";
            label8.Size = new Size(243, 30);
            label8.TabIndex = 0;
            label8.Text = "Balance";
            label8.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // textBoxAmountGiven
            // 
            textBoxAmountGiven.Font = new Font("Calibri", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBoxAmountGiven.Location = new Point(253, 93);
            textBoxAmountGiven.Name = "textBoxAmountGiven";
            textBoxAmountGiven.Size = new Size(244, 28);
            textBoxAmountGiven.TabIndex = 3;
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Calibri", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox1.Location = new Point(253, 123);
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(244, 28);
            textBox1.TabIndex = 1;
            // 
            // label6
            // 
            label6.Font = new Font("Nirmala Text", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(3, 60);
            label6.Name = "label6";
            label6.Size = new Size(243, 30);
            label6.TabIndex = 0;
            label6.Text = "Grandtotal";
            label6.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // textBox2
            // 
            textBox2.Font = new Font("Calibri", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBox2.Location = new Point(253, 63);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(241, 28);
            textBox2.TabIndex = 14;
            // 
            // label7
            // 
            label7.Font = new Font("Nirmala Text", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(3, 90);
            label7.Name = "label7";
            label7.Size = new Size(243, 30);
            label7.TabIndex = 0;
            label7.Text = "Amount Given";
            label7.TextAlign = ContentAlignment.MiddleCenter;
            label7.Click += label7_Click;
            // 
            // btnCalculate
            // 
            btnCalculate.BackColor = Color.DeepSkyBlue;
            btnCalculate.FlatStyle = FlatStyle.Popup;
            btnCalculate.Font = new Font("Arial Rounded MT Bold", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCalculate.ForeColor = Color.Black;
            btnCalculate.Location = new Point(551, 487);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(120, 33);
            btnCalculate.TabIndex = 4;
            btnCalculate.Text = "Calculate";
            btnCalculate.UseVisualStyleBackColor = false;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // btnPrint
            // 
            btnPrint.BackColor = Color.DeepSkyBlue;
            btnPrint.FlatStyle = FlatStyle.Popup;
            btnPrint.Font = new Font("Microsoft YaHei", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPrint.ForeColor = Color.Black;
            btnPrint.Location = new Point(65, 684);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(149, 33);
            btnPrint.TabIndex = 5;
            btnPrint.Text = "Print";
            btnPrint.UseVisualStyleBackColor = false;
            btnPrint.Click += btnPrint_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightSkyBlue;
            panel1.Controls.Add(label1);
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(2);
            panel1.Name = "panel1";
            panel1.Size = new Size(1129, 126);
            panel1.TabIndex = 6;
            // 
            // label2
            // 
            label2.Font = new Font("Nirmala Text", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(-15, 153);
            label2.Name = "label2";
            label2.Size = new Size(229, 21);
            label2.TabIndex = 9;
            label2.Text = "Product Name";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            label3.Font = new Font("Nirmala Text", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(-15, 186);
            label3.Name = "label3";
            label3.Size = new Size(229, 21);
            label3.TabIndex = 10;
            label3.Text = "Quantity";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // comboBox1
            // 
            comboBox1.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            comboBox1.AutoCompleteSource = AutoCompleteSource.CustomSource;
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(206, 146);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(169, 28);
            comboBox1.TabIndex = 11;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged_1;
            // 
            // button1
            // 
            button1.BackColor = Color.DeepSkyBlue;
            button1.FlatStyle = FlatStyle.Popup;
            button1.Font = new Font("Arial Rounded MT Bold", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.Black;
            button1.Location = new Point(419, 141);
            button1.Name = "button1";
            button1.Size = new Size(120, 33);
            button1.TabIndex = 12;
            button1.Text = "Add";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(206, 186);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(169, 27);
            textBox3.TabIndex = 13;
            // 
            // ZH_GenerateInvoice
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightGray;
            Controls.Add(textBox3);
            Controls.Add(button1);
            Controls.Add(comboBox1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(panel1);
            Controls.Add(btnPrint);
            Controls.Add(btnCalculate);
            Controls.Add(groupBoxSummary);
            Controls.Add(dataGridViewInvoice);
            Name = "ZH_GenerateInvoice";
            Size = new Size(1129, 720);
            Load += ZH_GenerateInvoice_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewInvoice).EndInit();
            groupBoxSummary.ResumeLayout(false);
            tableLayoutPanelSummary.ResumeLayout(false);
            tableLayoutPanelSummary.PerformLayout();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DataGridView dataGridViewInvoice;
        private GroupBox groupBoxSummary;
        private TableLayoutPanel tableLayoutPanelSummary;
        private Label label6;
        private Label label7;
        private Label label8;
        private TextBox textBoxAmountGiven;
        private TextBox textBox1;
        private Button btnCalculate;
        private Button btnPrint;
        private Panel panel1;
        private Label label2;
        private Label label3;
        private ComboBox comboBox1;
        private Button button1;
        private DataGridViewTextBoxColumn ProductID;
        private DataGridViewTextBoxColumn ProductName;
        private DataGridViewTextBoxColumn Quantity;
        private DataGridViewTextBoxColumn Price;
        private DataGridViewTextBoxColumn Total;
        private TextBox textBox3;
        private TextBox textBox2;
    }
}
