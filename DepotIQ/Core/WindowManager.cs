using System.Windows.Forms;

namespace DepotIQ.Core
{
    public static class WindowManager
    {
        public static void ShowWindow(Form openWindow, Form parentMDI)
        {
            openWindow.MdiParent = parentMDI;
            openWindow.WindowState = FormWindowState.Maximized;
            openWindow.Show();
        }

        public static void ReplaceWindow(Form openWindow, Form closeWindow, Form parentMDI)
        {
            closeWindow.Close();
            openWindow.MdiParent = parentMDI;
            openWindow.WindowState = FormWindowState.Maximized;
            openWindow.Show();
        }
    }
}

