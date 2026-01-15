namespace UI.Forms.Sales
{
    partial class frm_Invoice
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
            components = new System.ComponentModel.Container();
            txtInvoiceCode = new MaskedTextBox();
            txtEmployeeId = new TextBox();
            txtCustomerPhone = new TextBox();
            txtQuantity = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            lblTotalAmount = new Label();
            dgvItems = new DataGridView();
            cbProduct = new ComboBox();
            label4 = new Label();
            label5 = new Label();
            btnAddItem = new Button();
            btnRemoveItem = new Button();
            btnNewInvoice = new Button();
            btnSaveInvoice = new Button();
            errorProvider1 = new ErrorProvider(components);
            label6 = new Label();
            btnUpdateItem = new Button();
            btnCancelItemEdit = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvItems).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // txtInvoiceCode
            // 
            txtInvoiceCode.BackColor = SystemColors.ControlLight;
            txtInvoiceCode.Location = new Point(137, 9);
            txtInvoiceCode.Margin = new Padding(3, 4, 3, 4);
            txtInvoiceCode.Name = "txtInvoiceCode";
            txtInvoiceCode.ReadOnly = true;
            txtInvoiceCode.Size = new Size(164, 27);
            txtInvoiceCode.TabIndex = 0;
            txtInvoiceCode.TabStop = false;
            // 
            // txtEmployeeId
            // 
            txtEmployeeId.Location = new Point(137, 45);
            txtEmployeeId.Margin = new Padding(3, 4, 3, 4);
            txtEmployeeId.Name = "txtEmployeeId";
            txtEmployeeId.ReadOnly = true;
            txtEmployeeId.Size = new Size(164, 27);
            txtEmployeeId.TabIndex = 1;
            // 
            // txtCustomerPhone
            // 
            txtCustomerPhone.Location = new Point(137, 80);
            txtCustomerPhone.Margin = new Padding(3, 4, 3, 4);
            txtCustomerPhone.Name = "txtCustomerPhone";
            txtCustomerPhone.Size = new Size(164, 27);
            txtCustomerPhone.TabIndex = 2;
            // 
            // txtQuantity
            // 
            txtQuantity.Location = new Point(448, 31);
            txtQuantity.Margin = new Padding(3, 4, 3, 4);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(179, 27);
            txtQuantity.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(40, 13);
            label1.Name = "label1";
            label1.Size = new Size(98, 20);
            label1.TabIndex = 4;
            label1.Text = "Invoice Code:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(40, 49);
            label2.Name = "label2";
            label2.Size = new Size(95, 20);
            label2.TabIndex = 5;
            label2.Text = "Employee Id:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(40, 84);
            label3.Name = "label3";
            label3.Size = new Size(92, 20);
            label3.TabIndex = 6;
            label3.Text = "Customer Id:";
            // 
            // lblTotalAmount
            // 
            lblTotalAmount.AutoSize = true;
            lblTotalAmount.Location = new Point(452, 110);
            lblTotalAmount.Name = "lblTotalAmount";
            lblTotalAmount.Size = new Size(99, 20);
            lblTotalAmount.TabIndex = 7;
            lblTotalAmount.Text = "Total Amount";
            // 
            // dgvItems
            // 
            dgvItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvItems.Location = new Point(12, 182);
            dgvItems.Margin = new Padding(3, 4, 3, 4);
            dgvItems.Name = "dgvItems";
            dgvItems.RowHeadersWidth = 51;
            dgvItems.Size = new Size(733, 350);
            dgvItems.TabIndex = 8;
            dgvItems.CellClick += dgvItems_CellClick;
            // 
            // cbProduct
            // 
            cbProduct.FormattingEnabled = true;
            cbProduct.Location = new Point(448, 66);
            cbProduct.Margin = new Padding(3, 4, 3, 4);
            cbProduct.Name = "cbProduct";
            cbProduct.Size = new Size(179, 28);
            cbProduct.TabIndex = 9;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(381, 35);
            label4.Name = "label4";
            label4.Size = new Size(65, 20);
            label4.TabIndex = 10;
            label4.Text = "Quantity";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(381, 70);
            label5.Name = "label5";
            label5.Size = new Size(60, 20);
            label5.TabIndex = 11;
            label5.Text = "Product";
            // 
            // btnAddItem
            // 
            btnAddItem.Location = new Point(12, 143);
            btnAddItem.Margin = new Padding(3, 4, 3, 4);
            btnAddItem.Name = "btnAddItem";
            btnAddItem.Size = new Size(86, 31);
            btnAddItem.TabIndex = 12;
            btnAddItem.Text = "Add";
            btnAddItem.UseVisualStyleBackColor = true;
            btnAddItem.Click += btnAddItem_Click;
            // 
            // btnRemoveItem
            // 
            btnRemoveItem.Enabled = false;
            btnRemoveItem.Location = new Point(316, 143);
            btnRemoveItem.Margin = new Padding(3, 4, 3, 4);
            btnRemoveItem.Name = "btnRemoveItem";
            btnRemoveItem.Size = new Size(86, 31);
            btnRemoveItem.TabIndex = 13;
            btnRemoveItem.Text = "Remove";
            btnRemoveItem.UseVisualStyleBackColor = true;
            btnRemoveItem.Click += btnRemoveItem_Click;
            // 
            // btnNewInvoice
            // 
            btnNewInvoice.Location = new Point(113, 143);
            btnNewInvoice.Margin = new Padding(3, 4, 3, 4);
            btnNewInvoice.Name = "btnNewInvoice";
            btnNewInvoice.Size = new Size(86, 31);
            btnNewInvoice.TabIndex = 14;
            btnNewInvoice.Text = "New";
            btnNewInvoice.UseVisualStyleBackColor = true;
            btnNewInvoice.Click += btnNewInvoice_Click;
            // 
            // btnSaveInvoice
            // 
            btnSaveInvoice.Location = new Point(215, 143);
            btnSaveInvoice.Margin = new Padding(3, 4, 3, 4);
            btnSaveInvoice.Name = "btnSaveInvoice";
            btnSaveInvoice.Size = new Size(86, 31);
            btnSaveInvoice.TabIndex = 15;
            btnSaveInvoice.Text = "Save";
            btnSaveInvoice.UseVisualStyleBackColor = true;
            btnSaveInvoice.Click += btnSaveInvoice_Click;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Times New Roman", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 163);
            label6.Location = new Point(392, 110);
            label6.Name = "label6";
            label6.Size = new Size(54, 20);
            label6.TabIndex = 16;
            label6.Text = "Tổng:";
            // 
            // btnUpdateItem
            // 
            btnUpdateItem.Enabled = false;
            btnUpdateItem.Location = new Point(417, 144);
            btnUpdateItem.Name = "btnUpdateItem";
            btnUpdateItem.Size = new Size(94, 29);
            btnUpdateItem.TabIndex = 17;
            btnUpdateItem.Text = "Update";
            btnUpdateItem.UseVisualStyleBackColor = true;
            btnUpdateItem.Click += btnUpdateItem_Click;
            // 
            // btnCancelItemEdit
            // 
            btnCancelItemEdit.Location = new Point(533, 144);
            btnCancelItemEdit.Name = "btnCancelItemEdit";
            btnCancelItemEdit.Size = new Size(94, 29);
            btnCancelItemEdit.TabIndex = 18;
            btnCancelItemEdit.Text = "Cancel";
            btnCancelItemEdit.UseVisualStyleBackColor = true;
            btnCancelItemEdit.Click += btnCancelItemEdit_Click;
            // 
            // frm_Invoice
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(763, 542);
            Controls.Add(btnCancelItemEdit);
            Controls.Add(btnUpdateItem);
            Controls.Add(label6);
            Controls.Add(btnSaveInvoice);
            Controls.Add(btnNewInvoice);
            Controls.Add(btnRemoveItem);
            Controls.Add(btnAddItem);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(cbProduct);
            Controls.Add(dgvItems);
            Controls.Add(lblTotalAmount);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtQuantity);
            Controls.Add(txtCustomerPhone);
            Controls.Add(txtEmployeeId);
            Controls.Add(txtInvoiceCode);
            Margin = new Padding(3, 4, 3, 4);
            Name = "frm_Invoice";
            Text = "frm_Invoice";
            Load += frm_Invoice_Load;
            ((System.ComponentModel.ISupportInitialize)dgvItems).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MaskedTextBox txtInvoiceCode;
        private TextBox txtEmployeeId;
        private TextBox txtCustomerPhone;
        private TextBox txtQuantity;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label lblTotalAmount;
        private DataGridView dgvItems;
        private ComboBox cbProduct;
        private Label label4;
        private Label label5;
        private Button btnAddItem;
        private Button btnRemoveItem;
        private Button btnNewInvoice;
        private Button btnSaveInvoice;
        private ErrorProvider errorProvider1;
        private Label label6;
        private Button btnUpdateItem;
        private Button btnCancelItemEdit;
    }
}