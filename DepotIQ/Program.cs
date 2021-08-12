using System;
using System.Windows.Forms;
using DepotIQ.Forms;

namespace DepotIQ
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MDI());
        }
    }
}
