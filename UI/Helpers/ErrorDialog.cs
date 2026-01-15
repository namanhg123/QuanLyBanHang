using System;
using System.Windows.Forms;

namespace UI.Helpers
{
    public static class ErrorDialog
    {
        public static void ShowSystemError(string friendlyMessage)
        {
            MessageBox.Show(
                friendlyMessage,
                "Lỗi hệ thống",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        public static void ShowBusinessError(string message)
        {
            MessageBox.Show(
                message,
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }
}
