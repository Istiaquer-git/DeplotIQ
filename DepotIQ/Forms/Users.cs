using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DepotIQ.Core;
using DepotIQ.Data.Repositories;
using DepotIQ.Data.Repositories.Implementation;
using Microsoft.VisualBasic;

namespace DepotIQ.Forms
{
    public partial class Users : Sample2
    {
        private int _edit;
        private short _status;
        private int _userId;
        private readonly IUserRepository _userRepository;
        private readonly ICategoryRepository _categoryRepository;

        public Users()
        {
            InitializeComponent();
            _userRepository = new UserRepository();
            _categoryRepository = new CategoryRepository();
        }

        private async void Users_Load(object sender, EventArgs e)
        {
            FormHelper.Disable(LeftPanel);
            try
            {
                await LoadUsersAsync();
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Users_Load");
                FormHelper.ShowMessage("Failed to load users", "Error", "Error");
            }
        }

        public override void AddBtn_Click(object sender, EventArgs e)
        {
            FormHelper.EnableReset(LeftPanel);
            _edit = 0;
        }

        public override async void SaveBtn_Click(object sender, EventArgs e)
        {
            ValidateFields();

            if (U_UsernameErrorLbl.Visible || U_NameErrorLbl.Visible || U_EmailErrorLbl.Visible || U_PassErrorLbl.Visible || U_StatusErrorLbl.Visible)
            {
                FormHelper.ShowMessage("All fields are required", "Validation", "Error");
                return;
            }

            SetStatusFromDropdown();

            try
            {
                if (_edit == 0)
                {
                    await _userRepository.CreateUserAsync(
                        U_NameTxt.Text,
                        U_UsernameTxt.Text,
                        U_EmailTxt.Text,
                        U_PassTxt.Text,
                        _status);

                    FormHelper.ShowMessage($"{U_NameTxt.Text} inserted successfully", "Success", "Success");
                }
                else if (_edit == 1)
                {
                    var result = FormHelper.ShowMessage("Are you sure you want to update this record?", "Confirm", "Question");
                    if (result == DialogResult.Yes)
                    {
                        await _userRepository.UpdateUserAsync(
                            _userId,
                            U_NameTxt.Text,
                            U_UsernameTxt.Text,
                            U_EmailTxt.Text,
                            U_PassTxt.Text,
                            _status);

                        FormHelper.ShowMessage("Updated successfully", "Success", "Success");
                    }
                }
                await LoadUsersAsync();
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "SaveBtn_Click");
                FormHelper.ShowMessage($"An error occurred: {ex.Message}", "Error", "Error");
            }
            finally
            {
                FormHelper.DisableReset(LeftPanel);
            }
        }

        public override async void DelBtn_Click(object sender, EventArgs e)
        {
            var result = FormHelper.ShowMessage("Are you sure you want to delete this record?", "Confirm", "Question");
            if (result == DialogResult.Yes)
            {
                try
                {
                    await _userRepository.DeleteUserAsync(_userId);
                    FormHelper.ShowMessage("Deleted successfully", "Success", "Success");
                    await LoadUsersAsync();
                }
                catch (Exception ex)
                {
                    Logger.LogError(ex, "DelBtn_Click");
                    FormHelper.ShowMessage($"An error occurred: {ex.Message}", "Error", "Error");
                }
            }
            FormHelper.Disable(LeftPanel);
        }

        public override void EditBtn_Click(object sender, EventArgs e)
        {
            FormHelper.Enable(LeftPanel);
            _edit = 1;
        }

        public override async void viewBtn_Click(object sender, EventArgs e)
        {
            try
            {
                await LoadUsersAsync();
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "viewBtn_Click");
                FormHelper.ShowMessage($"Failed to load users: {ex.Message}", "Error", "Error");
            }
        }

        public override async void searchtxt_TextChanged(object sender, EventArgs e)
        {
            try
            {
                var searchTerm = string.IsNullOrWhiteSpace(searchtxt.Text) ? null : searchtxt.Text;
                await LoadUsersAsync(searchTerm);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "searchtxt_TextChanged");
            }
        }

        private void UserdataGridView1_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                DataGridViewRow row = UserdataGridView1.Rows[e.RowIndex];
                _userId = Convert.ToInt32(row.Cells["U_IdGv"].Value.ToString());
                U_NameTxt.Text = row.Cells["U_NameGv"].Value.ToString();
                U_UsernameTxt.Text = row.Cells["U_UsernameGv"].Value.ToString();
                U_EmailTxt.Text = row.Cells["U_EmailGv"].Value.ToString();
                U_PassTxt.Text = row.Cells["U_PassGv"].Value.ToString();
                U_StatusDD.SelectedItem = row.Cells["U_StsGv"].Value.ToString();
            }
            FormHelper.Disable(LeftPanel);
        }

        private void ValidateFields()
        {
            U_UsernameErrorLbl.Visible = string.IsNullOrWhiteSpace(U_UsernameTxt.Text);
            U_NameErrorLbl.Visible = string.IsNullOrWhiteSpace(U_NameTxt.Text);
            U_EmailErrorLbl.Visible = string.IsNullOrWhiteSpace(U_EmailTxt.Text);
            U_PassErrorLbl.Visible = string.IsNullOrWhiteSpace(U_PassTxt.Text);
            U_StatusErrorLbl.Visible = U_StatusDD.SelectedIndex == -1;
        }

        private void SetStatusFromDropdown()
        {
            if (U_StatusDD.SelectedIndex == 0)
            {
                _status = 1;
            }
            else if (U_StatusDD.SelectedIndex == 1)
            {
                _status = 0;
            }
        }

        private async Task LoadUsersAsync(string searchTerm = null)
        {
            var users = await _userRepository.GetUsersAsync(searchTerm);
            UserdataGridView1.DataSource = users;
        }
    }
}

