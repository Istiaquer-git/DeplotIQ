using System;
using System.IO;
using System.Windows.Forms;
using DepotIQ.Forms;

namespace DepotIQ.Forms
{
    public partial class MDI : Form
    {
        public MDI()
        {
            InitializeComponent();
        }

        private void MDI_Load(object sender, EventArgs e)
        {
            string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "connect");
            if (File.Exists(path))
            {
                Login log = new Login();
                FormHelper.ShowWindow(log, this);
            }
            else
            {
                setting sett = new setting();
                FormHelper.ShowWindow(sett, this);
            }
        }

        private void settingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            setting sett = new setting();
            FormHelper.ShowWindow(sett, this);
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MDI.logoutToolStripMenuItem.Enabled = false;
            Login l = new Login();
            FormHelper.ShowWindow(l, this);
        }
    }
}

