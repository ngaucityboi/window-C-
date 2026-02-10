using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using KhachSan.Models;
using KhachSan.Data;

namespace KhachSan.Repositories
{
    public class RolePermissionRepository
    {
        private DatabaseConnection _connection;

        public RolePermissionRepository(DatabaseConnection connection)
        {
            _connection = connection;
        }

        public List<RolePermission> GetByRole(int maRole)
        {
            List<RolePermission> list = new List<RolePermission>();
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT MaRolePermission, MaRole, MaPermission, NgayTao FROM ROLE_PERMISSION WHERE MaRole = @MaRole",
                    conn);
                cmd.Parameters.AddWithValue("@MaRole", maRole);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new RolePermission
                    {
                        MaRolePermission = (int)reader["MaRolePermission"],
                        MaRole = (int)reader["MaRole"],
                        MaPermission = (int)reader["MaPermission"],
                        NgayTao = (DateTime)reader["NgayTao"]
                    });
                }
            }
            return list;
        }

        public bool Add(RolePermission rolePermission)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO ROLE_PERMISSION (MaRole, MaPermission, NgayTao) VALUES (@MaRole, @MaPermission, @NgayTao)",
                    conn);
                cmd.Parameters.AddWithValue("@MaRole", rolePermission.MaRole);
                cmd.Parameters.AddWithValue("@MaPermission", rolePermission.MaPermission);
                cmd.Parameters.AddWithValue("@NgayTao", DateTime.Now);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(int maRolePermission)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM ROLE_PERMISSION WHERE MaRolePermission = @MaRolePermission", conn);
                cmd.Parameters.AddWithValue("@MaRolePermission", maRolePermission);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool DeleteByRoleAndPermission(int maRole, int maPermission)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM ROLE_PERMISSION WHERE MaRole = @MaRole AND MaPermission = @MaPermission",
                    conn);
                cmd.Parameters.AddWithValue("@MaRole", maRole);
                cmd.Parameters.AddWithValue("@MaPermission", maPermission);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
