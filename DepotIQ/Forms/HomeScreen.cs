using System.Windows.Forms;
using DepotIQ.Core;
using DepotIQ.Forms;

namespace DepotIQ.Forms
{
    public partial class HomeScreen : Sample
    {
        public HomeScreen()
        {
            InitializeComponent();
        }

        private void HomeScreen_Load(object sender, System.EventArgs e)
        {
            MDI.logoutToolStripMenuItem.Enabled = true;
            WlcUserLbl.Text = UserContext.Instance.Name;
        }

        private void Users_Click(object sender, System.EventArgs e)
        {
            Users users = new Users();
            FormHelper.ShowWindow(users, this, MDI.ActiveForm);
        }

        private void CatBtn_Click(object sender, System.EventArgs e)
        {
            Catagories windowOpen = new Catagories();
            FormHelper.ShowWindow(windowOpen, this, MDI.ActiveForm);
        }

        private void Products_Click(object sender, System.EventArgs e)
        {
            Products windowOpen = new Products();
            FormHelper.ShowWindow(windowOpen, this, MDI.ActiveForm);
        }

        private void SupplierBtn_Click(object sender, System.EventArgs e)
        {
            Suppliers windowOpen = new Suppliers();
            FormHelper.ShowWindow(windowOpen, this, MDI.ActiveForm);
        }

        private void Inv_purc_Click(object sender, System.EventArgs e)
        {
            PurchuaseInvoice windowOpen = new PurchuaseInvoice();
            FormHelper.ShowWindow(windowOpen, this, MDI.ActiveForm);
        }

        private void Stocks_Click(object sender, System.EventArgs e)
        {
            Stocks windowOpen = new Stocks();
            FormHelper.ShowWindow(windowOpen, this, MDI.ActiveForm);
        }
    }
}

