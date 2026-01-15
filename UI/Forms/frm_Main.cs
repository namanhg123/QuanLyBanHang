using System;

using UI.Helpers;
using UI.Forms.Products;
using UI.Forms.Suppliers;
using UI.Forms.Sales;
using UI.Forms.Reports;

namespace UI.Forms
{
    public partial class frm_Main : Form
    {
        private readonly string _currentUsername;
        private readonly string _roleName;
        private int _employeeId = 0;
        private string _employeeCode;
        private string _employeeName;


        public frm_Main(string roleName, string username = null)
        {
            _roleName = roleName;
            _currentUsername = username;

            InitializeComponent();
        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            FormHostHelper.LoadChildForm(panelContent, new frm_Product());
        }

        private void btnSuppliers_Click(object sender, EventArgs e)
        {
            FormHostHelper.LoadChildForm(panelContent, new frm_Supplier());
        }

        private void btnSales_Click(object sender, EventArgs e)
        {
            FormHostHelper.LoadChildForm(panelContent, new frm_Invoice());
        }

        private async void btnReports_Click(object sender, EventArgs e)
        {
            FormHostHelper.LoadChildForm(panelContent, new frm_Report());
            await LoadDashboard();
        }


        private async Task LoadDashboard()
        {
            await Task.Yield();

            var dashboardForm = new frm_Report();
            FormHostHelper.LoadChildForm(panelContent, dashboardForm);
        }


        private async void frm_Main_Load(object sender, EventArgs e)
        {
            
            UpdateDateTimeStatus();
            await LoadCurrentUserDisplayAsync();
            timerDateTime.Tick += timerDateTime_Tick;
            timerDateTime.Start();

            lblCurrentUser.Text = string.IsNullOrWhiteSpace(_currentUsername)
            ? $"Role: {_roleName}"
            : $"User: {_currentUsername} ({_roleName})";

            await LoadDashboard();
            //if (_roleName != "admin")
            //{
            //    btnSuppliers.Enabled = false;
            //}
            await LoadCurrentUserDisplayAsync();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            var loginForm = new UI.Forms.frm_dangnhap();
            loginForm.Show();

            ExitManager.SuppressNextPrompt();
            this.Close();
        }

        private void UpdateDateTimeStatus()
        {
            toolStripStatusDateTime.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        }
        private void timerDateTime_Tick(object sender, EventArgs e)
        {
            UpdateDateTimeStatus();
        }


        private void Frm_Main_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = ExitManager.ShouldCancelClosing(e);
        }

        private async Task LoadCurrentUserDisplayAsync()
        {
            var currentUser = UI.CompositionRoot.Bootstrap.CurrentUser;

            if (currentUser == null)
            {
                lblCurrentUser.Text = string.Empty;
                return;
            }

            if (currentUser.RoleName == "admin")
            {
                _employeeId = 0;
                _employeeCode = null;
                _employeeName = null;

                lblCurrentUser.Text = "ADMIN";
                return;
            }

            if (currentUser.RoleName == "user")
            {
                try
                {
                    var result = await UI.CompositionRoot.Bootstrap.EmployeeService
                        .GetByIdAsync(currentUser.UserAccountId);

                    if (!result.IsSuccess || result.Data == null)
                    {
                        _employeeId = 0;
                        _employeeCode = null;
                        _employeeName = null;

                        lblCurrentUser.Text = "USER";
                        return;
                    }

                    _employeeId = result.Data.EmployeeId;
                    _employeeCode = result.Data.EmployeeCode;
                    _employeeName = result.Data.EmployeeName;

                    lblCurrentUser.Text = $"{_employeeName} ({_employeeCode})";
                }
                catch
                {
                    _employeeId = 0;
                    _employeeCode = null;
                    _employeeName = null;

                    lblCurrentUser.Text = "USER";
                }
            }
        }

    }
}
