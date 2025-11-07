using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using System.Configuration;

namespace ShoeStoreManagement.Data
{
    public class DatabaseContext
    {
        private readonly string _connectionString;

        public DatabaseContext()
        {
            _connectionString = "Server=DESKTOP-A99OV28;Database=demo;Integrated Security=True;TrustServerCertificate=True;";
        }

        public SqlConnection GetConnection() 
        {
            return new SqlConnection(_connectionString); 
        }
    }
}
