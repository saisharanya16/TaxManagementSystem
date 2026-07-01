using System;
using System.Drawing;
using System.Windows.Forms;

namespace TaxManagementSystem.Forms
{
    public class LoginForm : Form
    {
        private TextBox txtUser;
        private TextBox txtPass;
        private Button btnLogin;

        public LoginForm()
        {
            Text = "Tax Management - Login";
            Size = new Size(350, 200);
            StartPosition = FormStartPosition.CenterScreen;

            var lblUser = new Label { Text = "Username:", Left = 20, Top = 20, Width = 80 };
            txtUser = new TextBox { Left = 110, Top = 20, Width = 180 };

            var lblPass = new Label { Text = "Password:", Left = 20, Top = 60, Width = 80 };
            txtPass = new TextBox { Left = 110, Top = 60, Width = 180, UseSystemPasswordChar = true };

            btnLogin = new Button { Text = "Login", Left = 110, Top = 100, Width = 80 };
            btnLogin.Click += BtnLogin_Click;

            Controls.Add(lblUser);
            Controls.Add(txtUser);
            Controls.Add(lblPass);
            Controls.Add(txtPass);
            Controls.Add(btnLogin);
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            var user = txtUser.Text.Trim();
            var pass = txtPass.Text.Trim();
            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Enter username and password.");
                return;
            }

            try
            {
                if (DataAccess.ValidateUser(user, pass))
                {
                    Hide();
                    var main = new MainForm();
                    main.FormClosed += (s, args) => Close();
                    main.Show();
                }
                else
                {
                    MessageBox.Show("Invalid credentials.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Login failed: " + ex.Message);
            }
        }
    }
}
