namespace Lab_09__Assignment
{
    public static class Session
    {
        public static User CurrentUser
        {
            get;
            private set;
        }

        public static int UserID
        {
            get
            {
                return CurrentUser == null
                    ? 0 : CurrentUser.UserID;
            }
        }

        public static string FullName
        {
            get
            {
                return CurrentUser == null
                    ? null : CurrentUser.FullName;
            }
        }

        public static string Email
        {
            get
            {
                return CurrentUser == null
                    ? null : CurrentUser.Email;
            }
        }

        public static string Role
        {
            get
            {
                return CurrentUser == null
                    ? null : CurrentUser.Role;
            }
        }

        public static void Start(User user)
        {
            CurrentUser = user;
        }

        public static void Clear()
        {
            CurrentUser = null;
        }
    }
}