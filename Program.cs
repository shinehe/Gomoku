using System;
using System.Windows.Forms;

namespace Gomoku
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            StartForm startForm = new StartForm();
            if (startForm.ShowDialog() == DialogResult.OK)
            {
                Application.Run(new Form1(startForm.IsPvE, startForm.AIDifficulty));
            }
        }
    }
}
