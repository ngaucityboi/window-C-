using System;
using System.Data.SqlClient;
using KhachSan.Models;

namespace KhachSan.Data
{
    public class DatabaseConnection
    {
        private string _connectionString;

        // Constructor tự động dùng config mặc định: SQL Server Local
        public DatabaseConnection()
        {
            // Dùng SQL Server Local (.\SQLEXPRESS) với database concak
            _connectionString = @"Server=.\SQLEXPRESS;Database=concak;Integrated Security=true;";
        }

        // Constructor có tham số (nếu cần override)
        public DatabaseConnection(string server, string database, string userId, string password)
        {
            if (string.IsNullOrEmpty(password))
            {
                _connectionString = $@"Server={server};Database={database};User Id={userId};";
            }
            else
            {
                _connectionString = $@"Server={server};Database={database};User Id={userId};Password={password};";
            }
        }

        public string ConnectionString
        {
            get { return _connectionString; }
        }

        public SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }

        public bool TestConnection()
        {
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Connection Error: " + ex.Message);
                return false;
            }
        }
    }
}
