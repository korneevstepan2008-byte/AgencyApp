using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.Data.SqlClient;

namespace RealEstateAgencyApp
{
    public static class DatabaseHelper
    {
        private static string connectionString =
            @"Server=STEFMALY;Database=RealEstateAgency;Trusted_Connection=True;TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}