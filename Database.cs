using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.Data.SqlClient;

namespace Lab_09__Assignment
{
    internal class Database
    {
        public static SqlConnection GetConnection()
        {
            string connectionString =
                ConfigurationManager.ConnectionStrings
                ["ElectroXConnection"].ConnectionString;

            return new SqlConnection(connectionString);
        }
    }
}
