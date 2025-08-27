using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class SqlConnectionData
    {
        public static SqlConnection Connect()
        {
            string strcon = @"Data Source=NGUYENNTTD01427\SQLEXPRESS;Initial Catalog=GiaTienSport;Integrated Security=True;TrustServerCertificate=True";
            //string strcon = ConfigurationManager.ConnectionStrings["MyDB"].ConnectionString;
            SqlConnection conn = new SqlConnection(strcon);
            return conn;
        }
    }
}
