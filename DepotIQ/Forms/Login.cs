using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using DepotIQ.Core;
using DepotIQ.Data.Repositories.Implementation;

namespace DepotIQ.Forms
{
    public partial class Login : Sample
    {
        private readonly IUserRepository _userRepository;

        public Login()
        {
            InitializeComponent();
            _userRepository = new UserRepository();
        }

        private async void LoginBtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(unameTxt.Text))
            {
                unameErrorLbl.Visible = true;
            }
            else
            {
                unameErrorLbl.Visible = false;
            }

            if (string.IsNullOrWhiteSpace(PassTxt.Text))
            {
                PassErrorLbl.Visible = true;
            }
            else
            {
                PassErrorLbl.Visible = false;
            }

            if (unameErrorLbl.Visible || PassErrorLbl.Visible)
            {
                FormHelper.ShowMessage("All fields are required", "Validation", "Error");
                return;
            }

            try
            {
                bool isValid = await _userRepository.ValidateUserAsync(unameTxt.Text, PassTxt.Text);
                if (isValid)
                {
                    UserContext.Instance.SetUser(1, unameTxt.Text, unameTxt.Text);
                    var homeScreen = new HomeScreen();
                    FormHelper.ShowWindow(homeScreen, this, MDI.ActiveForm);
                }
                else
                {
                    FormHelper.ShowMessage("Invalid username or password", "Login Failed", "Error");
                }
            }
            catch (Exception ex)
            {
                FormHelper.ShowMessage($"An error occurred: {ex.Message}", "Error", "Error");
            }
        }

        private void unameTxt_TextChanged(object sender, EventArgs e)
        {
            unameErrorLbl.Visible = string.IsNullOrWhiteSpace(unameTxt.Text);
        }

        private void PassTxt_TextChanged(object sender, EventArgs e)
        {
            PassErrorLbl.Visible = string.IsNullOrWhiteSpace(PassTxt.Text);
        }

        private void Login_Load(object sender, EventArgs e)
        {
            MDI.logoutToolStripMenuItem.Enabled = false;
            UserContext.Instance.Clear();
        }
    }
}

