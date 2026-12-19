using System;
using System.Windows.Forms;

namespace Wenyan
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            using (var form = new QuizForm())
            {
                form.Load += delegate { form.ToggleFullScreen(); };
                Application.Run(form);
            }
        }
    }
}
