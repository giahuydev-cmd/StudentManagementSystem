using System;
using System.Configuration;
using System.Data.SqlClient;

namespace StudentManagementSystem.Database
{
    internal static class DbConnection
    {
        private static readonly string ConnectionString = GetConnectionString();

        private static string GetConnectionString()
        {
            var setting = ConfigurationManager.ConnectionStrings["StudentManagementSystemDb"];
            if (setting != null && !string.IsNullOrWhiteSpace(setting.ConnectionString))
            {
                return setting.ConnectionString;
            }

            return @"Data Source=.\SQLEXPRESS;Initial Catalog=StudentManagementSystemDB;Integrated Security=True;TrustServerCertificate=True;";
        }

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}
