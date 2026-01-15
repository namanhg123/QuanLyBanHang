using System;
using System.Windows.Forms;

namespace UI
{
    using System.Windows.Forms;

    public static class ExitManager
    {
        private static bool _isExiting = false;
        private static bool _suppressNextPrompt = false;

        public static void SuppressNextPrompt()
            => _suppressNextPrompt = true;

        public static bool ShouldCancelClosing(FormClosingEventArgs e)
        {
            if (_suppressNextPrompt)
            {
                _suppressNextPrompt = false;
                return false;
            }

            if (_isExiting) return false;

            if (e.CloseReason == CloseReason.UserClosing)
            {
                var dr = MessageBox.Show(
                    "Bạn có chắc chắn muốn thoát chương trình?",
                    "Xác nhận thoát",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (dr == DialogResult.No)
                    return true;

                _isExiting = true;
                Application.Exit();
                return false;
            }

            return false;
        }
    }

}
