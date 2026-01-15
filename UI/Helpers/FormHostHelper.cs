using System.Windows.Forms;

namespace UI.Helpers
{
    public static class FormHostHelper
    {
        public static void LoadChildForm(Panel panel, Form childForm)
        {
            if (panel.Controls.Count > 0)
            {
                var oldForm = panel.Controls[0] as Form;
                oldForm?.Close();
                oldForm?.Dispose();
                panel.Controls.Clear();
            }

            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            panel.Controls.Add(childForm);
            panel.Tag = childForm;

            childForm.Show();
        }


    }
}
