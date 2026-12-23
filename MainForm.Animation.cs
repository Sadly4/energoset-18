using System;
using System.Windows.Forms;

namespace EnergoSet
{
    public partial class MainForm
    {
        private readonly Timer tmrAnimation = new Timer { Interval = 200 };
        private ChargeAnimation animation;

        private void tmrAnimation_Tick(object sender, EventArgs e)
        {
            bool completed = controller.AdvanceCharge();
            UpdateProgress();
            if (!completed) return;

            tmrAnimation.Stop();
            UpdateSessionView();
            SetStatus("Зарядка завершена. Отсоедините разъём.");
            audio.Play("charge-complete.wav");
        }

        private void UpdateProgress()
        {
            ChargingSession session = controller.Session;
            int percent = session?.Percent ?? 0;
            bool running = session?.State == SessionState.Charging;
            lblProgress.Text = running || session?.State == SessionState.Complete
                ? $"{percent}%   ·   {session.Delivered:0.##} из {session.Energy} кВт·ч"
                : $"{percent}%";
            lblHint.Text = SessionHint(session);
            animation.Draw(percent, running);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                tmrAnimation.Dispose();
                audio.Dispose();
                if (picHint != null)
                {
                    picHint.Image?.Dispose();
                    picHint.Image = null;
                }
            }

            base.Dispose(disposing);
        }
    }
}
