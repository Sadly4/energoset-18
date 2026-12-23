using System.Drawing;
using System.Windows.Forms;

namespace EnergoSet
{
    public partial class MainForm
    {
        private static readonly Color Ink = Color.FromArgb(21, 43, 56);
        private static readonly Color Muted = Color.FromArgb(76, 100, 111);
        private static readonly Color Teal = Color.FromArgb(9, 106, 96);
        private static readonly Color Paper = Color.FromArgb(241, 247, 247);
        private static readonly Color Tint = Color.FromArgb(224, 240, 237);

        private ComboBox cbConnector;
        private TextBox tbEnergy;
        private ListBox lbRequest;
        private Label lblTotal, lblStatus, lblProgress, lblHint, lblDocument;
        private Button btnConnect, btnAdd, btnRemove, btnPay, btnDisconnect;
        private Button btnHelp, btnTariffs, btnHistory, btnService, btnCloseDocument;
        private PictureBox picHint;
        private RichTextBox rtfDoc;
        private Panel pnlDocument;

        private void InitializeComponent()
        {
            SuspendLayout();
            Name = "MainForm";
            Text = "ЭнергоСеть — терминал зарядной станции";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(1064, 724);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            AutoScaleMode = AutoScaleMode.None;
            Font = new Font("Segoe UI", 11);
            ForeColor = Ink;
            BackColor = Paper;

            Panel header = MakePanel(this, 0, 0, 1064, 102, Ink);
            MakeLabel(header, "ЭнергоСеть", 32, 13, 420, 42, 27, FontStyle.Bold).ForeColor = Color.White;
            MakeLabel(header, "Терминал зарядной станции", 35, 57, 580, 29, 13)
                .ForeColor = Color.FromArgb(176, 205, 213);
            MakeLabel(header, "СИМУЛЯТОР ЗАРЯДКИ", 773, 38, 255, 31, 12, FontStyle.Bold)
                .ForeColor = Color.FromArgb(178, 228, 213);

            Panel request = MakePanel(this, 24, 120, 526, 444, Color.White);
            MakeLabel(request, "Подключение и заявка", 20, 12, 482, 34, 20, FontStyle.Bold);
            MakeLabel(request, "Станция и разъём", 20, 52, 318, 24, 11).ForeColor = Muted;
            cbConnector = new ComboBox
            {
                Name = "cbConnector",
                AccessibleName = "Станция и разъём",
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(20, 88),
                Size = new Size(310, 36)
            };
            request.Controls.Add(cbConnector);
            btnConnect = MakeButton(request, "btnConnect", "Подключить", 348, 60, 158);
            MakeLabel(request, "Целый объём, 1–100 кВт·ч", 20, 134, 310, 24, 11).ForeColor = Muted;
            tbEnergy = new TextBox
            {
                Name = "tbEnergy", AccessibleName = "Объём энергии в кВт·ч",
                Location = new Point(20, 168), Width = 310, MaxLength = 3, Font = new Font("Segoe UI", 15)
            };
            request.Controls.Add(tbEnergy);
            btnAdd = MakeButton(request, "btnAdd", "В заявку", 348, 146, 158);

            MakeLabel(request, "Позиция заявки", 20, 212, 310, 23, 11).ForeColor = Muted;
            lbRequest = new ListBox
            {
                Name = "lbRequest", AccessibleName = "Позиция заявки",
                Location = new Point(20, 244), Size = new Size(310, 61),
                IntegralHeight = false, BackColor = Paper, ForeColor = Ink
            };
            request.Controls.Add(lbRequest);
            btnRemove = MakeButton(request, "btnRemove", "Удалить", 348, 238, 158);

            MakeLabel(request, "К оплате", 20, 325, 280, 24, 11).ForeColor = Muted;
            lblTotal = MakeLabel(request, "0,00 ₽", 20, 346, 285, 58, 31, FontStyle.Bold);
            lblTotal.Name = "lblTotal";
            btnPay = MakeButton(request, "btnPay", "Оплатить и запустить", 292, 342, 214, true);

            Panel session = MakePanel(this, 568, 120, 472, 444, Color.White);
            MakeLabel(session, "Состояние зарядки", 20, 12, 432, 34, 20, FontStyle.Bold);
            lblProgress = MakeLabel(session, "0%", 20, 62, 432, 43, 24, FontStyle.Bold);
            lblProgress.Name = "lblProgress";
            picHint = new PictureBox
            {
                Name = "picHint", AccessibleName = "Индикатор заряда",
                Location = new Point(20, 117), Size = new Size(432, 36)
            };
            session.Controls.Add(picHint);
            lblHint = MakeLabel(session, "Ожидание подключения", 20, 168, 432, 29, 11);
            lblHint.Name = "lblHint";
            lblHint.ForeColor = Teal;
            btnDisconnect = MakeButton(session, "btnDisconnect", "Отключить", 20, 221, 432);
            btnHelp = MakeButton(session, "btnHelp", "Инструкция  (F1)", 20, 342, 208);
            btnTariffs = MakeButton(session, "btnTariffs", "Тарифы  (F2)", 244, 342, 208);

            pnlDocument = MakePanel(session, 0, 0, 472, 444, Color.White);
            pnlDocument.Name = "pnlDocument";
            lblDocument = MakeLabel(pnlDocument, "", 20, 12, 432, 35, 20, FontStyle.Bold);
            rtfDoc = new RichTextBox
            {
                Name = "rtfDoc", AccessibleName = "Документ",
                Location = new Point(20, 62), Size = new Size(432, 273),
                ReadOnly = true, DetectUrls = false, BackColor = Paper, ForeColor = Ink,
                BorderStyle = BorderStyle.None, Font = new Font("Segoe UI", 12)
            };
            pnlDocument.Controls.Add(rtfDoc);
            btnCloseDocument = MakeButton(pnlDocument, "btnCloseDocument", "Закрыть  (Esc)", 20, 354, 432);
            pnlDocument.Visible = false;

            Panel status = MakePanel(this, 24, 578, 1016, 43, Tint);
            lblStatus = MakeLabel(status, "Выберите станцию и подключите разъём.", 14, 2, 985, 39, 12);
            lblStatus.Name = "lblStatus";
            MakeLabel(this, "Служебные действия", 26, 634, 260, 30, 12, FontStyle.Bold);
            MakeLabel(this, "Оператор сети и техник", 26, 661, 260, 26, 10).ForeColor = Muted;
            btnHistory = MakeButton(this, "btnHistory", "Журнал сеансов", 296, 637, 286);
            btnService = MakeButton(this, "btnService", "Режим обслуживания станции", 600, 637, 440);
            ResumeLayout(false);
        }

        private static Panel MakePanel(Control parent, int x, int y, int width, int height, Color color)
        {
            var panel = new Panel { Bounds = new Rectangle(x, y, width, height), BackColor = color };
            parent.Controls.Add(panel);
            return panel;
        }

        private static Label MakeLabel(Control parent, string text, int x, int y, int width, int height,
            float size, FontStyle style = FontStyle.Regular)
        {
            var label = new Label
            {
                Text = text, Bounds = new Rectangle(x, y, width, height),
                Font = new Font("Segoe UI", size, style), TextAlign = ContentAlignment.MiddleLeft
            };
            parent.Controls.Add(label);
            return label;
        }

        private static Button MakeButton(Control parent, string name, string text, int x, int y, int width,
            bool accent = false)
        {
            var button = new Button
            {
                Name = name, Text = text, Bounds = new Rectangle(x, y, width, 62),
                Font = new Font("Segoe UI", 11, FontStyle.Bold), FlatStyle = FlatStyle.Flat,
                BackColor = accent ? Teal : Tint, ForeColor = accent ? Color.White : Ink
            };
            button.FlatAppearance.BorderSize = 0;
            parent.Controls.Add(button);
            return button;
        }
    }
}
