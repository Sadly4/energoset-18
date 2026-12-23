using System;
using System.Windows.Forms;

namespace EnergoSet
{
    public partial class MainForm
    {
        private void MainForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Modifiers != Keys.None) return;

            switch (e.KeyCode)
            {
                case Keys.Enter when !pnlDocument.Visible:
                    if (btnAdd.Enabled) btnAdd.PerformClick();
                    else return;
                    break;
                case Keys.Delete when btnRemove.Enabled && !tbEnergy.Focused && !pnlDocument.Visible:
                    btnRemove.PerformClick();
                    break;
                case Keys.F1:
                    btnHelp.PerformClick();
                    break;
                case Keys.F2:
                    btnTariffs.PerformClick();
                    break;
                case Keys.Escape:
                    if (pnlDocument.Visible) btnCloseDocument.PerformClick();
                    else if (controller.Session?.State == SessionState.Draft) CancelDraft();
                    else return;
                    break;
                default:
                    return;
            }

            e.Handled = true;
            e.SuppressKeyPress = true;
        }

        // WinForms can route Enter and Escape through dialog handling before KeyDown.
        protected override bool ProcessDialogKey(Keys keyData)
        {
            if (keyData == Keys.Enter || keyData == Keys.Escape)
            {
                var keyEvent = new KeyEventArgs(keyData);
                MainForm_KeyDown(this, keyEvent);
                if (keyEvent.Handled) return true;
            }

            return base.ProcessDialogKey(keyData);
        }

        private void tbEnergy_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsControl(e.KeyChar) && (e.KeyChar < '0' || e.KeyChar > '9');
        }

        private void CancelDraft()
        {
            if (!RunAction(controller.Cancel, "Заявка отменена. Разъём отключён.")) return;
            tbEnergy.Clear();
            cbConnector.Focus();
        }
    }
}
