using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Lab_09__Assignment
{
    public partial class UserManagementForm : Form
    {
        private TextBox txtSearch;
        private ComboBox cmbRole;
        private DataGridView dgvUsers;

        public UserManagementForm()
        {
            InitializeComponent();
            SetupDesign();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            if (Session.Role != "SuperAdmin")
            {
                MessageBox.Show("Unauthorized access.");
                Close();
                return;
            }

            LoadUsers();
        }

        private void SetupDesign()
        {
            this.Text = "ElectroX - User Management";
            this.Size = new Size(1050, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.WhiteSmoke;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            Color blue = Color.FromArgb(25, 59, 117);

            Label lblTitle = new Label();
            lblTitle.Text = "User Management";
            lblTitle.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            lblTitle.ForeColor = blue;
            lblTitle.Location = new Point(25, 20);
            lblTitle.AutoSize = true;
            Controls.Add(lblTitle);

            Label lblSearch = new Label();
            lblSearch.Text = "Search by name or email:";
            lblSearch.Location = new Point(25, 78);
            lblSearch.AutoSize = true;
            Controls.Add(lblSearch);

            txtSearch = new TextBox();
            txtSearch.Name = "txtSearch";
            txtSearch.Location = new Point(25, 105);
            txtSearch.Size = new Size(350, 30);
            txtSearch.Font = new Font("Segoe UI", 11);
            Controls.Add(txtSearch);

            cmbRole = new ComboBox();
            cmbRole.Name = "cmbRole";
            cmbRole.Location = new Point(395, 105);
            cmbRole.Size = new Size(180, 30);
            cmbRole.Font = new Font("Segoe UI", 11);
            cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;

            cmbRole.Items.AddRange(new object[]
            {
                "All Roles",
                "SuperAdmin",
                "Admin",
                "Customer"
            });

            cmbRole.SelectedIndex = 0;
            Controls.Add(cmbRole);

            Button btnSearch = CreateButton(
                "Search", 595, 100, blue);

            btnSearch.Click += (s, e) => LoadUsers();

            dgvUsers = new DataGridView();
            dgvUsers.Name = "dgvUsers";
            dgvUsers.Location = new Point(25, 155);
            dgvUsers.Size = new Size(970, 365);
            dgvUsers.BackgroundColor = Color.White;
            dgvUsers.ReadOnly = true;
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.AllowUserToDeleteRows = false;
            dgvUsers.MultiSelect = false;
            dgvUsers.RowHeadersVisible = false;

            dgvUsers.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvUsers.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            Controls.Add(dgvUsers);

            Button btnApprove = CreateButton(
                "Approve", 25, 540, Color.SeaGreen);

            Button btnSuspend = CreateButton(
                "Suspend", 180, 540, Color.Firebrick);

            Button btnRefresh = CreateButton(
                "Refresh", 335, 540, blue);

            Button btnClose = CreateButton(
                "Close", 850, 540, Color.DimGray);

            btnApprove.Click += (s, e) =>
                ChangeStatus("Active");

            btnSuspend.Click += (s, e) =>
                ChangeStatus("Suspended");

            btnRefresh.Click += (s, e) =>
            {
                txtSearch.Clear();
                cmbRole.SelectedIndex = 0;
                LoadUsers();
            };

            btnClose.Click += (s, e) => Close();
        }

        private Button CreateButton(
            string text, int x, int y, Color color)
        {
            Button button = new Button();

            button.Text = text;
            button.Location = new Point(x, y);
            button.Size = new Size(140, 42);
            button.BackColor = color;
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;

            button.Font = new Font(
                "Segoe UI", 11, FontStyle.Bold);

            button.Cursor = Cursors.Hand;

            Controls.Add(button);

            return button;
        }

        private void LoadUsers()
        {
            if (Session.Role != "SuperAdmin")
                return;

            try
            {
                using (SqlConnection con =
                    Database.GetConnection())
                {
                    string query = @"
                        SELECT UserID, FullName,
                               Username, Email, Role,
                               Status, BusinessID
                        FROM dbo.Users
                        WHERE
                        (
                            FullName LIKE '%' + @Search + '%'
                            OR Email LIKE '%' + @Search + '%'
                            OR Username LIKE '%' + @Search + '%'
                        )
                        AND
                        (
                            @Role = 'All Roles'
                            OR Role = @Role
                        )
                        ORDER BY UserID";

                    using (SqlCommand cmd =
                        new SqlCommand(query, con))
                    {
                        cmd.Parameters.Add(
                            "@Search", SqlDbType.NVarChar, 100)
                            .Value = txtSearch.Text.Trim();

                        cmd.Parameters.Add(
                            "@Role", SqlDbType.NVarChar, 20)
                            .Value = cmbRole.Text;

                        SqlDataAdapter adapter =
                            new SqlDataAdapter(cmd);

                        DataTable table = new DataTable();

                        adapter.Fill(table);

                        dgvUsers.DataSource = table;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void ChangeStatus(string newStatus)
        {
            if (Session.Role != "SuperAdmin")
                return;

            if (dgvUsers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a user.");
                return;
            }

            DataGridViewRow row =
                dgvUsers.SelectedRows[0];

            int userID =
                Convert.ToInt32(row.Cells["UserID"].Value);

            string role =
                row.Cells["Role"].Value.ToString();

            string currentStatus =
                row.Cells["Status"].Value.ToString();

            if (role == "SuperAdmin" ||
                userID == Session.UserID)
            {
                MessageBox.Show(
                    "Super Admin account cannot be modified.");

                return;
            }

            if (currentStatus == newStatus)
            {
                MessageBox.Show(
                    "The account already has this status.");

                return;
            }

            DialogResult result = MessageBox.Show(
                "Change account status to " + newStatus + "?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection con =
                    Database.GetConnection())
                {
                    string query = @"
                        UPDATE dbo.Users
                        SET Status = @Status
                        WHERE UserID = @UserID
                        AND Role IN ('Admin', 'Customer')
                        AND Status = @OldStatus";

                    using (SqlCommand cmd =
                        new SqlCommand(query, con))
                    {
                        cmd.Parameters.Add(
                            "@Status", SqlDbType.NVarChar, 20)
                            .Value = newStatus;

                        cmd.Parameters.Add(
                            "@UserID", SqlDbType.Int)
                            .Value = userID;

                        cmd.Parameters.Add(
                            "@OldStatus", SqlDbType.NVarChar, 20)
                            .Value = currentStatus;

                        con.Open();

                        int changed = cmd.ExecuteNonQuery();

                        MessageBox.Show(changed == 1
                            ? "Account status updated successfully."
                            : "Account changed or is unavailable.");
                    }
                }

                LoadUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}