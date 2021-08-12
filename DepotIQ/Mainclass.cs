using System.Windows.Forms;
using DepotIQ.Core;

namespace DepotIQ.Core
{
    public static class FormHelper
    {
        public static void ShowWindow(Form openForm, Form parentMDI)
        {
            WindowManager.ShowWindow(openForm, parentMDI);
        }

        public static void ShowWindow(Form openForm, Form closeForm, Form parentMDI)
        {
            WindowManager.ReplaceWindow(openForm, closeForm, parentMDI);
        }

        public static DialogResult ShowMessage(string message, string heading, string type)
        {
            return type.ToLower() switch
            {
                "success" => MessageService.ShowSuccess(message, heading),
                "error" => MessageService.ShowError(message, heading),
                "question" => MessageService.ShowQuestion(message, heading),
                "warning" => MessageService.ShowWarning(message, heading),
                _ => MessageService.ShowQuestion(message, heading)
            };
        }

        public static void DisableReset(Panel panel)
        {
            foreach (Control control in panel.Controls)
            {
                switch (control)
                {
                    case TextBox textBox:
                        textBox.Text = string.Empty;
                        textBox.Enabled = false;
                        textBox.BackColor = System.Drawing.Color.DarkGray;
                        break;
                    case ComboBox comboBox:
                        comboBox.Text = string.Empty;
                        comboBox.Enabled = false;
                        comboBox.SelectedIndex = -1;
                        comboBox.BackColor = System.Drawing.Color.DarkGray;
                        break;
                    case RadioButton radioButton:
                        radioButton.Enabled = false;
                        radioButton.Checked = false;
                        break;
                    case CheckBox checkBox:
                        checkBox.Enabled = false;
                        checkBox.Checked = false;
                        break;
                }
            }
        }

        public static void Disable(Panel panel)
        {
            foreach (Control control in panel.Controls)
            {
                switch (control)
                {
                    case TextBox textBox:
                        textBox.Enabled = false;
                        textBox.BackColor = System.Drawing.Color.DarkGray;
                        break;
                    case ComboBox comboBox:
                        comboBox.Enabled = false;
                        comboBox.BackColor = System.Drawing.Color.DarkGray;
                        break;
                    case RadioButton radioButton:
                        radioButton.Enabled = false;
                        break;
                    case CheckBox checkBox:
                        checkBox.Enabled = false;
                        break;
                }
            }
        }

        public static void EnableReset(Panel panel)
        {
            foreach (Control control in panel.Controls)
            {
                switch (control)
                {
                    case TextBox textBox:
                        textBox.Text = string.Empty;
                        textBox.Enabled = true;
                        textBox.BackColor = System.Drawing.Color.White;
                        break;
                    case ComboBox comboBox:
                        comboBox.Text = string.Empty;
                        comboBox.Enabled = true;
                        comboBox.SelectedIndex = -1;
                        comboBox.BackColor = System.Drawing.Color.White;
                        break;
                    case RadioButton radioButton:
                        radioButton.Enabled = true;
                        radioButton.Checked = false;
                        break;
                    case CheckBox checkBox:
                        checkBox.Enabled = true;
                        checkBox.Checked = false;
                        break;
                }
            }
        }

        public static void Enable(Panel panel)
        {
            foreach (Control control in panel.Controls)
            {
                switch (control)
                {
                    case TextBox textBox:
                        textBox.Enabled = true;
                        textBox.BackColor = System.Drawing.Color.White;
                        break;
                    case ComboBox comboBox:
                        comboBox.Enabled = true;
                        comboBox.BackColor = System.Drawing.Color.White;
                        break;
                    case RadioButton radioButton:
                        radioButton.Enabled = true;
                        break;
                    case CheckBox checkBox:
                        checkBox.Enabled = true;
                        break;
                }
            }
        }
    }
}
