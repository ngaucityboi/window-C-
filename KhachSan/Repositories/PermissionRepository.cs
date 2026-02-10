using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using KhachSan.Models;
using KhachSan.Data;

namespace KhachSan.Repositories
{
    public class PermissionRepository
    {
        private DatabaseConnection _connection;

        public PermissionRepository(DatabaseConnection connection)
        {
            _connection = connection;
        }

        public List<Permission> GetAll()
        {
            List<Permission> permissions = new List<Permission>();
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT MaPermission, TenPermission, MoTa, Module, Action, NgayTao FROM PERMISSION ORDER BY Module, Action",
                    conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    permissions.Add(new Permission
                    {
                        MaPermission = (int)reader["MaPermission"],
                        TenPermission = (string)reader["TenPermission"],
                        MoTa = reader["MoTa"] != DBNull.Value ? (string)reader["MoTa"] : "",
                        Module = (string)reader["Module"],
                        Action = (string)reader["Action"],
                        NgayTao = (DateTime)reader["NgayTao"]
                    });
                }
            }
            return permissions;
        }

        public Permission GetById(int maPermission)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT MaPermission, TenPermission, MoTa, Module, Action, NgayTao FROM PERMISSION WHERE MaPermission = @MaPermission",
                    conn);
                cmd.Parameters.AddWithValue("@MaPermission", maPermission);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new Permission
                    {
                        MaPermission = (int)reader["MaPermission"],
                        TenPermission = (string)reader["TenPermission"],
                        MoTa = reader["MoTa"] != DBNull.Value ? (string)reader["MoTa"] : "",
                        Module = (string)reader["Module"],
                        Action = (string)reader["Action"],
                        NgayTao = (DateTime)reader["NgayTao"]
                    };
                }
            }
            return null;
        }

        public bool Add(Permission permission)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO PERMISSION (TenPermission, MoTa, Module, Action, NgayTao) VALUES (@TenPermission, @MoTa, @Module, @Action, @NgayTao)",
                    conn);
                cmd.Parameters.AddWithValue("@TenPermission", permission.TenPermission);
                cmd.Parameters.AddWithValue("@MoTa", permission.MoTa ?? "");
                cmd.Parameters.AddWithValue("@Module", permission.Module);
                cmd.Parameters.AddWithValue("@Action", permission.Action);
                cmd.Parameters.AddWithValue("@NgayTao", DateTime.Now);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Update(Permission permission)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "UPDATE PERMISSION SET TenPermission = @TenPermission, MoTa = @MoTa, Module = @Module, Action = @Action WHERE MaPermission = @MaPermission",
                    conn);
                cmd.Parameters.AddWithValue("@TenPermission", permission.TenPermission);
                cmd.Parameters.AddWithValue("@MoTa", permission.MoTa ?? "");
                cmd.Parameters.AddWithValue("@Module", permission.Module);
                cmd.Parameters.AddWithValue("@Action", permission.Action);
                cmd.Parameters.AddWithValue("@MaPermission", permission.MaPermission);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(int maPermission)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM PERMISSION WHERE MaPermission = @MaPermission", conn);
                cmd.Parameters.AddWithValue("@MaPermission", maPermission);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
