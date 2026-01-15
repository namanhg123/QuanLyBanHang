using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static UI.Forms.frm_Main;

namespace UI.Forms
{
    public partial class frm_dangnhap : Form
    {
        public frm_dangnhap()
        {
            InitializeComponent();
        }
        private async void btnLogin_Click(object sender, System.EventArgs e)
        {
            try
            {
                lblError.Visible = false;

                var username = txtUsername.Text?.Trim();
                var password = txtPassword.Text;

                var result = await UI.CompositionRoot.Bootstrap.AuthService.LoginAsync(username, password);

                if (!result.IsSuccess)
                {
                    lblError.Text = result.ErrorMessage;
                    lblError.Visible = true;
                    return;
                }

                UI.CompositionRoot.Bootstrap.SetCurrentUser(result.Data);


                var mainForm = new frm_Main(result.Data.RoleName, result.Data.Username);
                mainForm.Show();
                this.Hide();

            }

            catch (Exception ex)
            {
                UI.Helpers.ErrorDialog.ShowSystemError("Có lỗi hệ thống khi đăng nhập.");
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frm_dangnhap_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = ExitManager.ShouldCancelClosing(e);
        }

    }
}
