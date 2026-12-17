using System.Windows.Forms;

namespace Lab_09__Assignment
{
    public abstract class User
    {
        public int UserID { get; set; }
        public string FullName { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string Status { get; set; }
        public int? BusinessID { get; set; }

        public abstract string Role { get; }

        public abstract Form CreateDashboard();
    }

    public class AdminUser : User
    {
        public override string Role
        {
            get { return "Admin"; }
        }

        public override Form CreateDashboard()
        {
            return new AdminDashboard();
        }
    }

    public class CustomerUser : User
    {
        public override string Role
        {
            get { return "Customer"; }
        }

        public override Form CreateDashboard()
        {
            return new CustomerDashboard();
        }
    }

    public class SuperAdminUser : User
    {
        public override string Role
        {
            get { return "SuperAdmin"; }
        }

        public override Form CreateDashboard()
        {
            return new SuperAdminDashboard();
        }
    }
}