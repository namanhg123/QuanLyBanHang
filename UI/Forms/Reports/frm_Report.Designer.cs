namespace UI.Forms.Reports
{
    partial class frm_Report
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
            dtpFrom = new DateTimePicker();
            dtpTo = new DateTimePicker();
            btnRunRevenue = new Button();
            dgvRevenue = new DataGridView();
            lblRevenueSum = new Label();
            nudThreshold = new NumericUpDown();
            btnRunLowStock = new Button();
            dgvLowStock = new DataGridView();
            lblLowStockCount = new Label();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            ((System.ComponentModel.ISupportInitialize)dgvRevenue).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudThreshold).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvLowStock).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // dtpFrom
            // 
            dtpFrom.Location = new Point(20, 29);
            dtpFrom.Margin = new Padding(3, 4, 3, 4);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(255, 27);
            dtpFrom.TabIndex = 0;
            // 
            // dtpTo
            // 
            dtpTo.Location = new Point(20, 68);
            dtpTo.Margin = new Padding(3, 4, 3, 4);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(255, 27);
            dtpTo.TabIndex = 1;
            // 
            // btnRunRevenue
            // 
            btnRunRevenue.Location = new Point(31, 503);
            btnRunRevenue.Margin = new Padding(3, 4, 3, 4);
            btnRunRevenue.Name = "btnRunRevenue";
            btnRunRevenue.Size = new Size(86, 31);
            btnRunRevenue.TabIndex = 2;
            btnRunRevenue.Text = "Report";
            btnRunRevenue.UseVisualStyleBackColor = true;
            btnRunRevenue.Click += btnRunRevenue_Click;
            // 
            // dgvRevenue
            // 
            dgvRevenue.AllowUserToAddRows = false;
            dgvRevenue.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRevenue.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRevenue.Location = new Point(20, 104);
            dgvRevenue.Margin = new Padding(3, 4, 3, 4);
            dgvRevenue.Name = "dgvRevenue";
            dgvRevenue.ReadOnly = true;
            dgvRevenue.RowHeadersWidth = 51;
            dgvRevenue.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRevenue.Size = new Size(256, 355);
            dgvRevenue.TabIndex = 3;
            // 
            // lblRevenueSum
            // 
            lblRevenueSum.AutoSize = true;
            lblRevenueSum.Location = new Point(103, 477);
            lblRevenueSum.Name = "lblRevenueSum";
            lblRevenueSum.Size = new Size(116, 20);
            lblRevenueSum.TabIndex = 4;
            lblRevenueSum.Text = "Sum of Revenue";
            // 
            // nudThreshold
            // 
            nudThreshold.Location = new Point(175, 503);
            nudThreshold.Margin = new Padding(3, 4, 3, 4);
            nudThreshold.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudThreshold.Name = "nudThreshold";
            nudThreshold.Size = new Size(137, 27);
            nudThreshold.TabIndex = 5;
            nudThreshold.Value = new decimal(new int[] { 25, 0, 0, 0 });
            // 
            // btnRunLowStock
            // 
            btnRunLowStock.Location = new Point(30, 499);
            btnRunLowStock.Margin = new Padding(3, 4, 3, 4);
            btnRunLowStock.Name = "btnRunLowStock";
            btnRunLowStock.Size = new Size(86, 31);
            btnRunLowStock.TabIndex = 6;
            btnRunLowStock.Text = "LowStock";
            btnRunLowStock.UseVisualStyleBackColor = true;
            btnRunLowStock.Click += btnRunLowStock_Click;
            // 
            // dgvLowStock
            // 
            dgvLowStock.AllowUserToAddRows = false;
            dgvLowStock.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLowStock.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLowStock.Location = new Point(6, 79);
            dgvLowStock.Margin = new Padding(3, 4, 3, 4);
            dgvLowStock.Name = "dgvLowStock";
            dgvLowStock.ReadOnly = true;
            dgvLowStock.RowHeadersWidth = 51;
            dgvLowStock.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLowStock.Size = new Size(417, 355);
            dgvLowStock.TabIndex = 7;
            // 
            // lblLowStockCount
            // 
            lblLowStockCount.AutoSize = true;
            lblLowStockCount.Location = new Point(213, 453);
            lblLowStockCount.Name = "lblLowStockCount";
            lblLowStockCount.Size = new Size(67, 20);
            lblLowStockCount.TabIndex = 8;
            lblLowStockCount.Text = "LS Count";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 163);
            label1.Location = new Point(31, 472);
            label1.Name = "label1";
            label1.Size = new Size(60, 23);
            label1.TabIndex = 9;
            label1.Text = "Tổng:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 163);
            label2.Location = new Point(143, 32);
            label2.Name = "label2";
            label2.Size = new Size(152, 23);
            label2.TabIndex = 10;
            label2.Text = "Kiểm tra tồn kho";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 163);
            label3.Location = new Point(17, 448);
            label3.Name = "label3";
            label3.Size = new Size(207, 23);
            label3.TabIndex = 11;
            label3.Text = "Mặt hàng tồn kho thấp:";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dgvLowStock);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(nudThreshold);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(btnRunLowStock);
            groupBox1.Controls.Add(lblLowStockCount);
            groupBox1.Location = new Point(352, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(429, 553);
            groupBox1.TabIndex = 12;
            groupBox1.TabStop = false;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dgvRevenue);
            groupBox2.Controls.Add(dtpFrom);
            groupBox2.Controls.Add(label1);
            groupBox2.Controls.Add(dtpTo);
            groupBox2.Controls.Add(lblRevenueSum);
            groupBox2.Controls.Add(btnRunRevenue);
            groupBox2.Location = new Point(12, 12);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(290, 553);
            groupBox2.TabIndex = 13;
            groupBox2.TabStop = false;
            // 
            // frm_Report
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(812, 596);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "frm_Report";
            Text = "frm_Report";
            Load += frm_Report_Load;
            ((System.ComponentModel.ISupportInitialize)dgvRevenue).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudThreshold).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvLowStock).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DateTimePicker dtpFrom;
        private DateTimePicker dtpTo;
        private Button btnRunRevenue;
        private DataGridView dgvRevenue;
        private Label lblRevenueSum;
        private NumericUpDown nudThreshold;
        private Button btnRunLowStock;
        private DataGridView dgvLowStock;
        private Label lblLowStockCount;
        private Label label1;
        private Label label2;
        private Label label3;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
    }
}