using System;
using System.Drawing;
using System.Windows.Forms;

namespace EnergoSet
{
    internal sealed class ChargeAnimation
    {
        private readonly PictureBox gauge;
        private readonly Label hint;
        private int frame;

        public ChargeAnimation(PictureBox gauge, Label hint)
        {
            this.gauge = gauge;
            this.hint = hint;
        }

        public void Draw(int percent, bool running)
        {
            frame = running ? frame + 1 : 0;
            hint.Visible = !running || frame / 3 % 2 == 0;
            var bitmap = new Bitmap(gauge.Width, gauge.Height);

            using (Graphics graphics = Graphics.FromImage(bitmap))
            using (var track = new SolidBrush(Color.FromArgb(224, 240, 237)))
            using (var fill = new SolidBrush(Color.FromArgb(9, 106, 96)))
            {
                graphics.Clear(Color.White);
                for (int i = 0; i < 10; i++)
                {
                    int left = i * gauge.Width / 10;
                    int width = (i + 1) * gauge.Width / 10 - left - 4;
                    int filled = width * Math.Min(10, Math.Max(0, percent - i * 10)) / 10;
                    graphics.FillRectangle(track, left, 0, width, gauge.Height);
                    graphics.FillRectangle(fill, left, 0, filled, gauge.Height);
                }
            }

            Image previous = gauge.Image;
            gauge.Image = bitmap;
            previous?.Dispose();
        }
    }
}
