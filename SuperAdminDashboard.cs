using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab_09__Assignment
{
    public partial class SuperAdminDashboard : Form
    {
        public SuperAdminDashboard()
        {
            InitializeComponent();
        }

        private void SuperAdminDashboard_Load(object sender, EventArgs e)
        {
            if (Session.UserID <= 0 ||
      Session.Role != "SuperAdmin")
            {
                MessageBox.Show(
                    "Unauthorized access!",
                    "Access Denied",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                this.Close();
                return;
            }

            lblWelcome.Text =
                "Welcome, " + Session.FullName;

            lblUserID.Text =
                "User ID: " + Session.UserID;

            lblFullName.Text =
                "Full Name: " + Session.FullName;

            lblEmail.Text =
                "Email: " + Session.Email;

            lblRole.Text =
                "Role: " + Session.Role;
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
        "Are you sure you want to logout?",
        "Logout Confirmation",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Session.Clear();
                this.Close();
            }
        }

        private void btnAdmins_Click(object sender, EventArgs e)
        {
            using (UserManagementForm form = new UserManagementForm())
            {
                form.ShowDialog();
            }
        }
    }
}
