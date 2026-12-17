using System;
using System.Windows.Forms;

namespace Lab_09__Assignment
{
    public partial class LoginForm : Form
    {
        private int failedAttempts = 0;

        private UserRepository repository =
            new UserRepository();

        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(
            object sender, EventArgs e)
        {
            string login = txtEmail.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(login) ||
                string.IsNullOrEmpty(password))
            {
                MessageBox.Show(
                    "Please enter email or username and password.");

                return;
            }

            try
            {
                User user =
                    repository.Authenticate(login, password);

                if (user == null)
                {
                    failedAttempts++;

                    txtPassword.Clear();

                    if (failedAttempts >= 3)
                    {
                        btnLogin.Enabled = false;

                        MessageBox.Show(
                            "Three failed login attempts. " +
                            "Login has been disabled.",
                            "Access Denied");

                        return;
                    }

                    MessageBox.Show(
                        "Invalid login credentials.\n" +
                        "Remaining attempts: " +
                        (3 - failedAttempts));

                    return;
                }

                if (user.Status == "Pending")
                {
                    txtPassword.Clear();

                    MessageBox.Show(
                        "Your account is pending approval.");

                    return;
                }

                if (user.Status == "Suspended")
                {
                    txtPassword.Clear();

                    MessageBox.Show(
                        "Your account has been suspended.");

                    return;
                }

                if (user.Status != "Active")
                {
                    txtPassword.Clear();

                    MessageBox.Show("Account is not active.");
                    return;
                }

                failedAttempts = 0;

                Session.Start(user);

                this.Hide();

                try
                {
                    using (Form dashboard =
                        user.CreateDashboard())
                    {
                        dashboard.ShowDialog();
                    }
                }
                finally
                {
                    Session.Clear();
                    txtPassword.Clear();
                    this.Show();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnRegister_Click(
            object sender, EventArgs e)
        {
            using (RegisterForm form =
                new RegisterForm())
            {
                form.ShowDialog();
            }
        }
    }
}