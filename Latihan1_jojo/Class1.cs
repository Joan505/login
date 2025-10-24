using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using Microsoft.Data.SqlClient;

namespace Latihan1_jojo
{
    internal class Class1
    {
        private const string ConnectionString = @"Data Source=mypcpro\sqlexpress;Initial Catalog=db_loginApp_jojo;Integrated Security=True;TrustServerCertificate=True";
        public  SqlConnection GetSqlConnection()
        {
            SqlConnection sqlConnection = new SqlConnection(ConnectionString);
            return sqlConnection;
        }
    }
}
