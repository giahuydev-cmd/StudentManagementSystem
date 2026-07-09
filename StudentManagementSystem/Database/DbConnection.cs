using System;
using System.Configuration;
using System.Data.SqlClient;

namespace StudentManagementSystem.Database
{
    /// <summary>
    /// Quan ly connection string va tao SqlConnection toi SQL Server.
    /// Connection string doc tu App.config (connectionStrings), neu khong co se dung gia tri mac dinh.
    /// LUU Y: day la file dung chung cho toan bo team - neu thanh vien khac da implement roi
    /// thi giu nguyen ban cua ho, tranh conflict khi merge.
    /// </summary>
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

            // Gia tri mac dinh khi chay tren may local voi SQL Server Express
            return @"Data Source=.\SQLEXPRESS;Initial Catalog=StudentManagementSystemDB;Integrated Security=True;TrustServerCertificate=True;";
        }

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}
