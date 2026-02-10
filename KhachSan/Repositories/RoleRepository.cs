using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using KhachSan.Models;
using KhachSan.Data;

namespace KhachSan.Repositories
{
    public class RoleRepository
    {
        private DatabaseConnection _connection;

        public RoleRepository(DatabaseConnection connection)
        {
            _connection = connection;
        }

        public List<Role> GetAll()
        {
            List<Role> roles = new List<Role>();
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT MaRole, TenRole, MoTa, KichHoat, NgayTao FROM ROLE ORDER BY TenRole",
                    conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    roles.Add(new Role
                    {
                        MaRole = (int)reader["MaRole"],
                        TenRole = (string)reader["TenRole"],
                        MoTa = reader["MoTa"] != DBNull.Value ? (string)reader["MoTa"] : "",
                        KichHoat = (bool)reader["KichHoat"],
                        NgayTao = (DateTime)reader["NgayTao"]
                    });
                }
            }
            return roles;
        }

        public Role GetById(int maRole)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT MaRole, TenRole, MoTa, KichHoat, NgayTao FROM ROLE WHERE MaRole = @MaRole",
                    conn);
                cmd.Parameters.AddWithValue("@MaRole", maRole);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new Role
                    {
                        MaRole = (int)reader["MaRole"],
                        TenRole = (string)reader["TenRole"],
                        MoTa = reader["MoTa"] != DBNull.Value ? (string)reader["MoTa"] : "",
                        KichHoat = (bool)reader["KichHoat"],
                        NgayTao = (DateTime)reader["NgayTao"]
                    };
                }
            }
            return null;
        }

        public List<Permission> GetPermissionsByRole(int maRole)
        {
            List<Permission> permissions = new List<Permission>();
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT p.MaPermission, p.TenPermission, p.MoTa, p.Module, p.Action FROM PERMISSION p " +
                    "INNER JOIN ROLE_PERMISSION rp ON p.MaPermission = rp.MaPermission " +
                    "WHERE rp.MaRole = @MaRole",
                    conn);
                cmd.Parameters.AddWithValue("@MaRole", maRole);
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
                        Action = (string)reader["Action"]
                    });
                }
            }
            return permissions;
        }

        public bool Add(Role role)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO ROLE (TenRole, MoTa, KichHoat, NgayTao) VALUES (@TenRole, @MoTa, @KichHoat, @NgayTao)",
                    conn);
                cmd.Parameters.AddWithValue("@TenRole", role.TenRole);
                cmd.Parameters.AddWithValue("@MoTa", role.MoTa ?? "");
                cmd.Parameters.AddWithValue("@KichHoat", role.KichHoat);
                cmd.Parameters.AddWithValue("@NgayTao", DateTime.Now);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Update(Role role)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "UPDATE ROLE SET TenRole = @TenRole, MoTa = @MoTa, KichHoat = @KichHoat WHERE MaRole = @MaRole",
                    conn);
                cmd.Parameters.AddWithValue("@TenRole", role.TenRole);
                cmd.Parameters.AddWithValue("@MoTa", role.MoTa ?? "");
                cmd.Parameters.AddWithValue("@KichHoat", role.KichHoat);
                cmd.Parameters.AddWithValue("@MaRole", role.MaRole);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(int maRole)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM ROLE WHERE MaRole = @MaRole", conn);
                cmd.Parameters.AddWithValue("@MaRole", maRole);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
