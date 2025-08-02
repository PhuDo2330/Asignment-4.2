using System;
using System.Windows.Forms;

namespace Asignment_4._2
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new LoginForm());  // Start at LoginForm
        }
    }
}
