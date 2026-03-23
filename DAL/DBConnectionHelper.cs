using System.Data.SqlClient;

namespace EmployeeManagement.DAL
{
    public class DBConnectionHelper
    {
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(
                @"Data Source=localhost\MSSQLSERVER01;
                  Initial Catalog=CUTM;
                  Integrated Security=True;
                  TrustServerCertificate=True");
        }
    }
}