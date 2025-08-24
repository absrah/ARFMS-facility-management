using System.Configuration;
using System.Data.SqlClient;

namespace StudentRole
{
    public static class DB
    {
        public static SqlConnection Open()
        {
            var cs = ConfigurationManager.ConnectionStrings["CS"].ConnectionString;
            var cn = new SqlConnection(cs);
            cn.Open();
            return cn;
        }
    }
}