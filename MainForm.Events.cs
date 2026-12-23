namespace EnergoSet
{
    public partial class MainForm
    {
        private void BindEvents()
        {
            KeyPreview = true;
            KeyDown += MainForm_KeyDown;
            tbEnergy.KeyPress += tbEnergy_KeyPress;
            btnConnect.Click += btnConnect_Click;
            btnAdd.Click += btnAdd_Click;
            btnRemove.Click += btnRemove_Click;
            btnPay.Click += btnPay_Click;
            btnDisconnect.Click += btnDisconnect_Click;
            btnService.Click += btnService_Click;
            tmrAnimation.Tick += tmrAnimation_Tick;
            btnHelp.Click += btnHelp_Click;
            btnTariffs.Click += btnTariffs_Click;
            btnHistory.Click += btnHistory_Click;
            btnCloseDocument.Click += btnCloseDocument_Click;
        }
    }
}
