using System.Windows.Forms;

namespace UI.Helpers
{
    public static class ValidationHelper
    {
        public static void ClearErrors(ErrorProvider errorProvider)
        {
            errorProvider.Clear();
        }

        public static void SetError(ErrorProvider errorProvider, Control control, string message)
        {
            errorProvider.SetError(control, message);
        }
    }
}
