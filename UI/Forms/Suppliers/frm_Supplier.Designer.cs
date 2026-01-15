namespace UI.Forms.Suppliers
{
    partial class frm_Supplier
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
            dgvSuppliers = new DataGridView();
            txtSearch = new TextBox();
            label1 = new Label();
            btnSearch = new Button();
            btnRefresh = new Button();
            label5 = new Label();
            label4 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtPhoneNumber = new TextBox();
            txtSupplierName = new TextBox();
            txtSupplierCode = new TextBox();
            txtAddress = new TextBox();
            btnCancel = new Button();
            btnSave = new Button();
            btnDelete = new Button();
            btnEdit = new Button();
            btnAdd = new Button();
            errorProvider1 = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)dgvSuppliers).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // dgvSuppliers
            // 
            dgvSuppliers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSuppliers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSuppliers.Location = new Point(12, 169);
            dgvSuppliers.Margin = new Padding(3, 4, 3, 4);
            dgvSuppliers.MultiSelect = false;
            dgvSuppliers.Name = "dgvSuppliers";
            dgvSuppliers.ReadOnly = true;
            dgvSuppliers.RowHeadersWidth = 51;
            dgvSuppliers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSuppliers.Size = new Size(738, 358);
            dgvSuppliers.TabIndex = 22;
            dgvSuppliers.CellClick += dgvSuppliers_CellClick;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(446, 59);
            txtSearch.Margin = new Padding(3, 4, 3, 4);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(155, 27);
            txtSearch.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(387, 63);
            label1.Name = "label1";
            label1.Size = new Size(56, 20);
            label1.TabIndex = 1;
            label1.Text = "Search:";
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(607, 57);
            btnSearch.Margin = new Padding(3, 4, 3, 4);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(86, 31);
            btnSearch.TabIndex = 3;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(584, 134);
            btnRefresh.Margin = new Padding(3, 4, 3, 4);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(70, 27);
            btnRefresh.TabIndex = 21;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(379, 18);
            label5.Name = "label5";
            label5.Size = new Size(65, 20);
            label5.TabIndex = 30;
            label5.Text = "Address:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(19, 91);
            label4.Name = "label4";
            label4.Size = new Size(111, 20);
            label4.TabIndex = 29;
            label4.Text = "Phone Number:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(24, 53);
            label2.Name = "label2";
            label2.Size = new Size(111, 20);
            label2.TabIndex = 28;
            label2.Text = "Supplier Name:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(24, 14);
            label3.Name = "label3";
            label3.Size = new Size(106, 20);
            label3.TabIndex = 27;
            label3.Text = "Supplier Code:";
            // 
            // txtPhoneNumber
            // 
            txtPhoneNumber.Location = new Point(126, 87);
            txtPhoneNumber.Margin = new Padding(3, 4, 3, 4);
            txtPhoneNumber.Name = "txtPhoneNumber";
            txtPhoneNumber.Size = new Size(195, 27);
            txtPhoneNumber.TabIndex = 26;
            // 
            // txtSupplierName
            // 
            txtSupplierName.Location = new Point(126, 49);
            txtSupplierName.Margin = new Padding(3, 4, 3, 4);
            txtSupplierName.Name = "txtSupplierName";
            txtSupplierName.Size = new Size(195, 27);
            txtSupplierName.TabIndex = 25;
            // 
            // txtSupplierCode
            // 
            txtSupplierCode.Location = new Point(126, 10);
            txtSupplierCode.Margin = new Padding(3, 4, 3, 4);
            txtSupplierCode.Name = "txtSupplierCode";
            txtSupplierCode.Size = new Size(195, 27);
            txtSupplierCode.TabIndex = 24;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(445, 14);
            txtAddress.Margin = new Padding(3, 4, 3, 4);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(209, 27);
            txtAddress.TabIndex = 23;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(477, 134);
            btnCancel.Margin = new Padding(3, 4, 3, 4);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(70, 27);
            btnCancel.TabIndex = 35;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(364, 134);
            btnSave.Margin = new Padding(3, 4, 3, 4);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(70, 27);
            btnSave.TabIndex = 34;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(251, 134);
            btnDelete.Margin = new Padding(3, 4, 3, 4);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(70, 27);
            btnDelete.TabIndex = 33;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(137, 134);
            btnEdit.Margin = new Padding(3, 4, 3, 4);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(70, 27);
            btnEdit.TabIndex = 32;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(24, 134);
            btnAdd.Margin = new Padding(3, 4, 3, 4);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(70, 27);
            btnAdd.TabIndex = 31;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // frm_Supplier
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(758, 540);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(btnAdd);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label2);
            Controls.Add(label3);
            Controls.Add(txtPhoneNumber);
            Controls.Add(txtSupplierName);
            Controls.Add(txtSupplierCode);
            Controls.Add(txtAddress);
            Controls.Add(dgvSuppliers);
            Controls.Add(btnRefresh);
            Controls.Add(btnSearch);
            Controls.Add(label1);
            Controls.Add(txtSearch);
            Margin = new Padding(3, 4, 3, 4);
            Name = "frm_Supplier";
            Text = "frm_Supplier";
            Load += frm_Supplier_Load;
            ((System.ComponentModel.ISupportInitialize)dgvSuppliers).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtSearch;
        private Label label1;
        private Button btnSearch;
        private Button btnRefresh;
        private DataGridView dgvSuppliers;
        private Label label5;
        private Label label4;
        private Label label2;
        private Label label3;
        private TextBox txtPhoneNumber;
        private TextBox txtSupplierName;
        private TextBox txtSupplierCode;
        private TextBox txtAddress;
        private Button btnCancel;
        private Button btnSave;
        private Button btnDelete;
        private Button btnEdit;
        private Button btnAdd;
        private ErrorProvider errorProvider1;
    }
}