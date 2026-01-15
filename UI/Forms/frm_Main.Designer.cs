namespace UI.Forms
{
    partial class frm_Main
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
            panelTop = new Panel();
            groupBox1 = new GroupBox();
            statusStripMain = new StatusStrip();
            toolStripStatusDateTime = new ToolStripStatusLabel();
            lblCurrentUser = new Label();
            label1 = new Label();
            btnLogout = new Button();
            panelMenu = new Panel();
            btnReports = new Button();
            btnSales = new Button();
            btnSuppliers = new Button();
            btnProducts = new Button();
            panelContent = new Panel();
            timerDateTime = new System.Windows.Forms.Timer(components);
            panelTop.SuspendLayout();
            groupBox1.SuspendLayout();
            statusStripMain.SuspendLayout();
            panelMenu.SuspendLayout();
            SuspendLayout();
            // 
            // panelTop
            // 
            panelTop.Controls.Add(label1);
            panelTop.Controls.Add(groupBox1);
            panelTop.Controls.Add(lblCurrentUser);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Margin = new Padding(3, 4, 3, 4);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(921, 52);
            panelTop.TabIndex = 0;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(statusStripMain);
            groupBox1.Location = new Point(766, 29);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(155, 23);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            // 
            // statusStripMain
            // 
            statusStripMain.ImageScalingSize = new Size(20, 20);
            statusStripMain.Items.AddRange(new ToolStripItem[] { toolStripStatusDateTime });
            statusStripMain.Location = new Point(3, -3);
            statusStripMain.Name = "statusStripMain";
            statusStripMain.Size = new Size(149, 26);
            statusStripMain.TabIndex = 0;
            statusStripMain.Text = "statusStrip1";
            // 
            // toolStripStatusDateTime
            // 
            toolStripStatusDateTime.Name = "toolStripStatusDateTime";
            toolStripStatusDateTime.Size = new Size(151, 20);
            toolStripStatusDateTime.Text = "toolStripStatusLabel1";
            // 
            // lblCurrentUser
            // 
            lblCurrentUser.AutoSize = true;
            lblCurrentUser.Location = new Point(12, 9);
            lblCurrentUser.Name = "lblCurrentUser";
            lblCurrentUser.RightToLeft = RightToLeft.Yes;
            lblCurrentUser.Size = new Size(86, 20);
            lblCurrentUser.TabIndex = 1;
            lblCurrentUser.Text = "CurrentUser";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 163);
            label1.ForeColor = Color.FromArgb(0, 192, 192);
            label1.Location = new Point(360, 15);
            label1.Name = "label1";
            label1.Size = new Size(219, 23);
            label1.TabIndex = 0;
            label1.Text = "Hệ thống quản lý tạp hóa";
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(14, 501);
            btnLogout.Margin = new Padding(3, 4, 3, 4);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(86, 31);
            btnLogout.TabIndex = 1;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // panelMenu
            // 
            panelMenu.Controls.Add(btnLogout);
            panelMenu.Controls.Add(btnReports);
            panelMenu.Controls.Add(btnSales);
            panelMenu.Controls.Add(btnSuppliers);
            panelMenu.Controls.Add(btnProducts);
            panelMenu.Dock = DockStyle.Left;
            panelMenu.Location = new Point(0, 52);
            panelMenu.Margin = new Padding(3, 4, 3, 4);
            panelMenu.Name = "panelMenu";
            panelMenu.Size = new Size(114, 575);
            panelMenu.TabIndex = 1;
            // 
            // btnReports
            // 
            btnReports.Location = new Point(14, 240);
            btnReports.Margin = new Padding(3, 4, 3, 4);
            btnReports.Name = "btnReports";
            btnReports.Size = new Size(86, 31);
            btnReports.TabIndex = 4;
            btnReports.Text = "Reports";
            btnReports.UseVisualStyleBackColor = true;
            btnReports.Click += btnReports_Click;
            // 
            // btnSales
            // 
            btnSales.Location = new Point(14, 169);
            btnSales.Margin = new Padding(3, 4, 3, 4);
            btnSales.Name = "btnSales";
            btnSales.Size = new Size(86, 31);
            btnSales.TabIndex = 3;
            btnSales.Text = "Sales";
            btnSales.UseVisualStyleBackColor = true;
            btnSales.Click += btnSales_Click;
            // 
            // btnSuppliers
            // 
            btnSuppliers.Location = new Point(14, 101);
            btnSuppliers.Margin = new Padding(3, 4, 3, 4);
            btnSuppliers.Name = "btnSuppliers";
            btnSuppliers.Size = new Size(86, 31);
            btnSuppliers.TabIndex = 2;
            btnSuppliers.Text = "Suppliers";
            btnSuppliers.UseVisualStyleBackColor = true;
            btnSuppliers.Click += btnSuppliers_Click;
            // 
            // btnProducts
            // 
            btnProducts.Location = new Point(14, 35);
            btnProducts.Margin = new Padding(3, 4, 3, 4);
            btnProducts.Name = "btnProducts";
            btnProducts.Size = new Size(86, 31);
            btnProducts.TabIndex = 2;
            btnProducts.Text = "Products";
            btnProducts.UseVisualStyleBackColor = true;
            btnProducts.Click += btnProducts_Click;
            // 
            // panelContent
            // 
            panelContent.Dock = DockStyle.Fill;
            panelContent.Location = new Point(114, 52);
            panelContent.Margin = new Padding(3, 4, 3, 4);
            panelContent.Name = "panelContent";
            panelContent.Size = new Size(807, 575);
            panelContent.TabIndex = 2;
            // 
            // timerDateTime
            // 
            timerDateTime.Interval = 1000;
            // 
            // frm_Main
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(921, 627);
            Controls.Add(panelContent);
            Controls.Add(panelMenu);
            Controls.Add(panelTop);
            IsMdiContainer = true;
            Margin = new Padding(3, 4, 3, 4);
            Name = "frm_Main";
            Text = "Hệ thống";
            FormClosing += Frm_Main_FormClosing;
            Load += frm_Main_Load;
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            statusStripMain.ResumeLayout(false);
            statusStripMain.PerformLayout();
            panelMenu.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelTop;
        private Button btnLogout;
        private Label label1;
        private Panel panelMenu;
        private Button btnSuppliers;
        private Button btnProducts;
        private Button btnSales;
        private Button btnReports;
        private Panel panelContent;
        private Label lblCurrentUser;
        private GroupBox groupBox1;
        private StatusStrip statusStripMain;
        private ToolStripStatusLabel toolStripStatusDateTime;
        private System.Windows.Forms.Timer timerDateTime;
    }
}