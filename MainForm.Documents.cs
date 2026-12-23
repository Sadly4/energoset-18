using System;

namespace EnergoSet
{
    public partial class MainForm
    {
        private HelpViewer helpViewer;

        private void btnHelp_Click(object sender, EventArgs e)
        {
            ToggleDocument("Инструкция водителя", helpViewer.ShowDocument("instruction.txt"));
        }

        private void btnTariffs_Click(object sender, EventArgs e)
        {
            ToggleDocument("Тарифы", helpViewer.ShowDocument("tariffs.txt"));
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            string records = controller.History.Count == 0 ? "Завершённых сеансов пока нет."
                : string.Join(Environment.NewLine, controller.History);
            ToggleDocument("Журнал сеансов", records);
        }

        private void btnCloseDocument_Click(object sender, EventArgs e)
        {
            pnlDocument.Hide();
            helpViewer.Close();
            btnHelp.Focus();
        }

        private void ToggleDocument(string title, string content)
        {
            if (pnlDocument.Visible && lblDocument.Text == title)
            {
                btnCloseDocument.PerformClick();
                return;
            }

            lblDocument.Text = title;
            helpViewer.Display(content);
            pnlDocument.Show();
            pnlDocument.BringToFront();
            rtfDoc.Focus();
        }
    }
}
