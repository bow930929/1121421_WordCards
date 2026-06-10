using System;
using System.Windows.Forms;

namespace WordCards
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmWordCards());
        }
    }
}
