using System.Windows.Forms;
using DepotIQ.Core;
using DepotIQ.Forms;

namespace DepotIQ.Forms
{
    public partial class Sample : Form
    {
        public Sample()
        {
            InitializeComponent();
        }

        public virtual void BackBtn_Click(object sender, System.EventArgs e)
        {
            HomeScreen hs = new HomeScreen();
            FormHelper.ShowWindow(hs, this, MDI.ActiveForm);
        }
    }
}

