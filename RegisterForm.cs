using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Net.Mail;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Lab_09__Assignment
{
    public partial class RegisterForm : Form
    {
        private TextBox txtFullName;
        private TextBox txtUsername;
        private TextBox txtEmail;
        private TextBox txtPhone;
        private TextBox txtPassword;
        private TextBox txtConfirmPassword;
        private TextBox txtBusinessName;

        private ComboBox cmbRole;
        private ErrorProvider errors;

        public RegisterForm()
        {
            InitializeComponent();
            SetupDesign();
        }

        private void SetupDesign()
        {
            this.Text = "ElectroX - Registration";
            this.ClientSize = new Size(700, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.WhiteSmoke;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            Color blue = Color.FromArgb(25, 59, 117);

            Label lblTitle = new Label();
            lblTitle.Text = "ELECTROX - Create Account";
            lblTitle.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            lblTitle.ForeColor = blue;
            lblTitle.Location = new Point(30, 20);
            lblTitle.AutoSize = true;

            Controls.Add(lblTitle);

            txtFullName = CreateField("Full Name", 30, 85, 100);
            txtUsername = CreateField("Username", 370, 85, 100);

            txtEmail = CreateField("Email", 30, 155, 100);
            txtPhone = CreateField("Phone", 370, 155, 20);

            txtPassword = CreateField("Password", 30, 225, 100);

            txtConfirmPassword = CreateField(
                "Confirm Password", 370, 225, 100);

            txtPassword.UseSystemPasswordChar = true;
            txtConfirmPassword.UseSystemPasswordChar = true;

            Label lblRole = new Label();
            lblRole.Text = "Account Type";
            lblRole.Location = new Point(30, 295);
            lblRole.AutoSize = true;

            Controls.Add(lblRole);

            cmbRole = new ComboBox();
            cmbRole.Location = new Point(30, 320);
            cmbRole.Size = new Size(290, 30);
            cmbRole.Font = new Font("Segoe UI", 11);

            cmbRole.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cmbRole.Items.Add("Customer");
            cmbRole.Items.Add("Business Owner");
            cmbRole.SelectedIndex = 0;

            Controls.Add(cmbRole);

            txtBusinessName = CreateField(
                "Business Name", 370, 295, 100);

            txtBusinessName.Enabled = false;

            cmbRole.SelectedIndexChanged += (s, e) =>
            {
                txtBusinessName.Enabled =
                    cmbRole.Text == "Business Owner";

                if (!txtBusinessName.Enabled)
                    txtBusinessName.Clear();
            };

            Button btnRegister = new Button();
            btnRegister.Text = "Register";
            btnRegister.Location = new Point(30, 410);
            btnRegister.Size = new Size(300, 45);
            btnRegister.BackColor = blue;
            btnRegister.ForeColor = Color.White;
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.Font = new Font(
                "Segoe UI", 12, FontStyle.Bold);

            btnRegister.Click += btnRegister_Click;

            Controls.Add(btnRegister);

            Button btnCancel = new Button();
            btnCancel.Text = "Cancel";
            btnCancel.Location = new Point(370, 410);
            btnCancel.Size = new Size(290, 45);
            btnCancel.BackColor = Color.DimGray;
            btnCancel.ForeColor = Color.White;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.FlatAppearance.BorderSize = 0;

            btnCancel.Click += (s, e) => Close();

            Controls.Add(btnCancel);

            errors = new ErrorProvider(this);
            errors.BlinkStyle = ErrorBlinkStyle.NeverBlink;

            this.FormClosed += (s, e) => errors.Dispose();

            this.AcceptButton = btnRegister;
            this.CancelButton = btnCancel;
        }

        private TextBox CreateField(
            string text, int x, int y, int maxLength)
        {
            Label label = new Label();
            label.Text = text;
            label.Location = new Point(x, y);
            label.AutoSize = true;
            label.Font = new Font("Segoe UI", 10);

            Controls.Add(label);

            TextBox box = new TextBox();
            box.Location = new Point(x, y + 25);
            box.Size = new Size(290, 30);
            box.Font = new Font("Segoe UI", 11);
            box.MaxLength = maxLength;

            Controls.Add(box);

            return box;
        }

        private bool ValidateForm()
        {
            errors.Clear();

            bool valid = true;

            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                errors.SetError(txtFullName,
                    "Full name is required.");

                valid = false;
            }

            if (!Regex.IsMatch(
                txtUsername.Text.Trim(),
                @"^[A-Za-z0-9_.-]{3,100}$"))
            {
                errors.SetError(txtUsername,
                    "Enter a valid username (minimum 3 characters).");

                valid = false;
            }

            try
            {
                string email = txtEmail.Text.Trim();
                MailAddress address = new MailAddress(email);

                if (address.Address != email)
                    throw new FormatException();
            }
            catch (FormatException)
            {
                errors.SetError(txtEmail,
                    "Enter a valid email address.");

                valid = false;
            }
            catch (ArgumentException)
            {
                errors.SetError(txtEmail,
                    "Email is required.");

                valid = false;
            }

            if (!Regex.IsMatch(
                txtPassword.Text, @"^[!-~]{8,100}$"))
            {
                errors.SetError(txtPassword,
                    "Use at least 8 printable English characters.");

                valid = false;
            }

            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                errors.SetError(txtConfirmPassword,
                    "Passwords do not match.");

                valid = false;
            }

            if (cmbRole.Text == "Business Owner" &&
                string.IsNullOrWhiteSpace(txtBusinessName.Text))
            {
                errors.SetError(txtBusinessName,
                    "Business name is required.");

                valid = false;
            }

            return valid;
        }

        private void btnRegister_Click(
            object sender, EventArgs e)
        {
            if (!ValidateForm())
                return;

            string role =
                cmbRole.Text == "Business Owner"
                ? "Admin" : "Customer";

            string status =
                role == "Admin" ? "Pending" : "Active";

            try
            {
                using (SqlConnection con =
                    Database.GetConnection())
                {
                    con.Open();

                    using (SqlTransaction transaction =
                        con.BeginTransaction())
                    {
                        string duplicateQuery = @"
                            SELECT COUNT(*)
                            FROM dbo.Users
                            WHERE Username = @Username
                               OR Email = @Email";

                        using (SqlCommand checkCmd =
                            new SqlCommand(
                                duplicateQuery, con, transaction))
                        {
                            checkCmd.Parameters.Add(
                                "@Username", SqlDbType.NVarChar, 100)
                                .Value = txtUsername.Text.Trim();

                            checkCmd.Parameters.Add(
                                "@Email", SqlDbType.NVarChar, 100)
                                .Value = txtEmail.Text.Trim();

                            int count = Convert.ToInt32(
                                checkCmd.ExecuteScalar());

                            if (count > 0)
                            {
                                errors.SetError(txtUsername,
                                    "Username or email already exists.");

                                errors.SetError(txtEmail,
                                    "Username or email already exists.");

                                return;
                            }
                        }

                        object businessID = DBNull.Value;

                        if (role == "Admin")
                        {
                            string businessQuery = @"
                                INSERT INTO dbo.Businesses
                                (BusinessName, Status)
                                OUTPUT INSERTED.BusinessID
                                VALUES (@Name, 'Active')";

                            using (SqlCommand businessCmd =
                                new SqlCommand(
                                    businessQuery, con, transaction))
                            {
                                businessCmd.Parameters.Add(
                                    "@Name", SqlDbType.NVarChar, 100)
                                    .Value = txtBusinessName.Text.Trim();

                                businessID =
                                    businessCmd.ExecuteScalar();
                            }
                        }

                        string insertQuery = @"
                            DECLARE @Salt VARBINARY(16)
                                = CRYPT_GEN_RANDOM(16);

                            INSERT INTO dbo.Users
                            (
                                FullName,
                                Username,
                                Email,
                                Phone,
                                PasswordHash,
                                PasswordSalt,
                                Role,
                                Status,
                                BusinessID
                            )
                            VALUES
                            (
                                @FullName,
                                @Username,
                                @Email,
                                @Phone,
                                HASHBYTES(
                                    'SHA2_256',
                                    @Salt + CONVERT(
                                        VARBINARY(MAX), @Password)
                                ),
                                @Salt,
                                @Role,
                                @Status,
                                @BusinessID
                            )";

                        using (SqlCommand cmd =
                            new SqlCommand(
                                insertQuery, con, transaction))
                        {
                            cmd.Parameters.Add(
                                "@FullName", SqlDbType.NVarChar, 100)
                                .Value = txtFullName.Text.Trim();

                            cmd.Parameters.Add(
                                "@Username", SqlDbType.NVarChar, 100)
                                .Value = txtUsername.Text.Trim();

                            cmd.Parameters.Add(
                                "@Email", SqlDbType.NVarChar, 100)
                                .Value = txtEmail.Text.Trim();

                            cmd.Parameters.Add(
                                "@Phone", SqlDbType.NVarChar, 20)
                                .Value = string.IsNullOrWhiteSpace(
                                    txtPhone.Text)
                                    ? (object)DBNull.Value
                                    : txtPhone.Text.Trim();

                            cmd.Parameters.Add(
                                "@Password", SqlDbType.VarChar, 100)
                                .Value = txtPassword.Text;

                            cmd.Parameters.Add(
                                "@Role", SqlDbType.NVarChar, 20)
                                .Value = role;

                            cmd.Parameters.Add(
                                "@Status", SqlDbType.NVarChar, 20)
                                .Value = status;

                            cmd.Parameters.Add(
                                "@BusinessID", SqlDbType.Int)
                                .Value = businessID;

                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit();
                    }
                }

                if (role == "Admin")
                {
                    MessageBox.Show(
                        "Registration successful. " +
                        "Wait for Super Admin approval.",
                        "Registration Successful");
                }
                else
                {
                    MessageBox.Show(
                        "Registration successful. You can now login.",
                        "Registration Successful");
                }

                Close();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2601 || ex.Number == 2627)
                {
                    MessageBox.Show(
                        "Username, email or business information already exists.");
                }
                else
                {
                    MessageBox.Show(ex.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}