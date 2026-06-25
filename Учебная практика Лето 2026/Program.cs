using System;
using System.Windows.Forms;

namespace MonteCarloApp
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            AboutForm about = new AboutForm(null);
            about.ShowDialog();
            Application.Run(new MainForm());
        }
    }
}