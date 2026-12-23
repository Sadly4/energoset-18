using System;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace EnergoSet
{
    internal sealed class HelpViewer
    {
        private readonly RichTextBox viewer;

        public HelpViewer(RichTextBox viewer)
        {
            this.viewer = viewer;
        }

        public string ShowDocument(string fileName)
        {
            string path = Path.Combine(AppContext.BaseDirectory, "help", fileName);
            try
            {
                return File.ReadAllText(path, Encoding.UTF8);
            }
            catch (IOException)
            {
                return "Не удалось загрузить документ: " + fileName;
            }
            catch (UnauthorizedAccessException)
            {
                return "Нет доступа к документу: " + fileName;
            }
        }

        public void Display(string text)
        {
            viewer.Text = text;
            viewer.SelectionStart = 0;
            viewer.ScrollToCaret();
        }

        public void Close()
        {
            viewer.Clear();
        }
    }
}
