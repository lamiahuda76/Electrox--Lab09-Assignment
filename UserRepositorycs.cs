using System;
using System.Data;
using System.Data.SqlClient;

namespace Lab_09__Assignment
{
    public class UserRepository
    {
        public User Authenticate(string login, string password)
        {
            if (string.IsNullOrWhiteSpace(login) ||
                string.IsNullOrEmpty(password) ||
                login.Length > 100 ||
                password.Length > 100)
            {
                return null;
            }

            using (SqlConnection con =
                Database.GetConnection())
            {
                string query = @"
                    SELECT UserID, FullName, Username,
                           Email, Role, Status, BusinessID
                    FROM dbo.Users
                    WHERE
                    (
                        Email = @Login
                        OR Username = @Login
                    )
                    AND PasswordHash = HASHBYTES(
                        'SHA2_256',
                        PasswordSalt +
                        CONVERT(VARBINARY(MAX), @Password)
                    )";

                using (SqlCommand cmd =
                    new SqlCommand(query, con))
                {
                    cmd.Parameters.Add(
                        "@Login", SqlDbType.NVarChar, 100)
                        .Value = login;

                    cmd.Parameters.Add(
                        "@Password", SqlDbType.VarChar, 100)
                        .Value = password;

                    con.Open();

                    using (SqlDataReader reader =
                        cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                            return null;

                        User user;

                        string role =
                            reader["Role"].ToString();

                        switch (role)
                        {
                            case "Admin":
                                user = new AdminUser();
                                break;

                            case "Customer":
                                user = new CustomerUser();
                                break;

                            case "SuperAdmin":
                                user = new SuperAdminUser();
                                break;

                            default:
                                return null;
                        }

                        user.UserID =
                            Convert.ToInt32(reader["UserID"]);

                        user.FullName =
                            reader["FullName"].ToString();

                        user.Username =
                            reader["Username"].ToString();

                        user.Email =
                            reader["Email"].ToString();

                        user.Status =
                            reader["Status"].ToString();

                        user.BusinessID =
                            reader["BusinessID"] == DBNull.Value
                            ? (int?)null
                            : Convert.ToInt32(
                                reader["BusinessID"]);

                        return user;
                    }
                }
            }
        }
    }
}