using System.Configuration;
using System.Data.SqlClient;

namespace HotelManagement.Models.DataAccessLayer
{
    public static class DALHelper
    {
        private static readonly string connectionString = ConfigurationManager.ConnectionStrings["myConStr"].ConnectionString;

        public static SqlConnection Connection => new SqlConnection(connectionString);
    }
}
