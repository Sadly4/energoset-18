using System;
using System.Globalization;
using System.Windows.Forms;

namespace EnergoSet
{
    public partial class MainForm : Form
    {
        private readonly ChargingController controller = new ChargingController();
        private readonly AudioNotifier audio = new AudioNotifier();

        public MainForm()
        {
            InitializeComponent();
            animation = new ChargeAnimation(picHint, lblHint);
            helpViewer = new HelpViewer(rtfDoc);
            BindEvents();
            UpdateConnectorList(0);
            UpdateSessionView();
        }

        private ChargeConnector SelectedConnector => controller.Connectors[cbConnector.SelectedIndex];

        private void btnConnect_Click(object sender, EventArgs e)
        {
            if (!RunAction(() => controller.Connect(SelectedConnector), "Разъём подключён. Введите объём энергии."))
                return;
            tbEnergy.Focus();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(tbEnergy.Text, NumberStyles.None, CultureInfo.InvariantCulture, out int energy))
            {
                ShowError("Введите целое число от 1 до 100 кВт·ч.");
                tbEnergy.Focus();
                return;
            }

            if (RunAction(() => controller.SetEnergy(energy), "Заявка обновлена. Проверьте сумму перед оплатой."))
            {
                tbEnergy.Clear();
                lbRequest.Focus();
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (RunAction(controller.RemoveEnergy, "Объём удалён. Можно добавить новый объём."))
                tbEnergy.Focus();
        }

        private void btnPay_Click(object sender, EventArgs e)
        {
            ChargingSession session = controller.Session;
            if (session?.State != SessionState.Draft || session.Energy == 0)
            {
                ShowError("Добавьте объём энергии в заявку.");
                return;
            }

            string payment = $"Подтвердить учебную оплату {Money(session.Total)} за {session.Energy} кВт·ч?";
            DialogResult answer = MessageBox.Show(this, payment, "Учебная оплата",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (answer != DialogResult.Yes)
            {
                SetStatus("Оплата не подтверждена. Заявка сохранена.");
                return;
            }

            if (RunAction(controller.StartCharging, "Учебная оплата подтверждена. Зарядка началась."))
            {
                audio.Play("charge-start.wav");
                tmrAnimation.Start();
            }
        }

        private void btnDisconnect_Click(object sender, EventArgs e)
        {
            if (RunAction(controller.Disconnect, "Разъём отключён. Терминал готов к новому сеансу."))
                cbConnector.Focus();
        }

        private void btnService_Click(object sender, EventArgs e)
        {
            ChargeConnector connector = SelectedConnector;
            try
            {
                bool inService = controller.ToggleMaintenance(connector);
                int selectedIndex = cbConnector.SelectedIndex;
                UpdateConnectorList(selectedIndex);
                SetStatus(inService ? $"{connector.Code} переведена на обслуживание."
                    : $"{connector.Code} возвращена в работу.");
            }
            catch (InvalidOperationException failure)
            {
                ShowError(failure.Message);
            }
        }

        private bool RunAction(Action action, string message)
        {
            try
            {
                action();
                UpdateSessionView();
                SetStatus(message);
                return true;
            }
            catch (InvalidOperationException failure)
            {
                ShowError(failure.Message);
                return false;
            }
        }

        private void UpdateSessionView()
        {
            ChargingSession session = controller.Session;
            bool draft = session?.State == SessionState.Draft;
            bool hasEnergy = session != null && session.Energy > 0;
            bool completed = session?.State == SessionState.Complete;
            cbConnector.Enabled = btnConnect.Enabled = session == null;
            tbEnergy.Enabled = btnAdd.Enabled = draft;
            btnRemove.Enabled = btnPay.Enabled = draft && hasEnergy;
            btnDisconnect.Enabled = completed;
            lbRequest.Items.Clear();
            if (hasEnergy)
            {
                lbRequest.Items.Add($"{session.Energy} кВт·ч × {Money(session.Connector.Tariff.PricePerKwh)}");
                lbRequest.SelectedIndex = 0;
            }

            lblTotal.Text = Money(session?.Total ?? 0m);
            UpdateProgress();
        }

        private static string SessionHint(ChargingSession session)
        {
            if (session == null) return "Ожидание подключения";
            switch (session.State)
            {
                case SessionState.Draft: return "Станция подключена";
                case SessionState.Charging: return "Идёт зарядка";
                default: return "Зарядка завершена. Отключите разъём.";
            }
        }

        private void UpdateConnectorList(int index)
        {
            cbConnector.Items.Clear();
            foreach (ChargeConnector connector in controller.Connectors) cbConnector.Items.Add(connector.ToString());
            cbConnector.SelectedIndex = index;
        }

        private static string Money(decimal amount)
        {
            return amount.ToString("N2", ChargingController.Culture) + " ₽";
        }

        private void SetStatus(string message)
        {
            lblStatus.Text = message;
        }

        private void ShowError(string message)
        {
            SetStatus(message);
            audio.Play("error.wav");
        }
    }
}
