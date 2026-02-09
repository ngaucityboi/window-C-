using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using KhachSan.Models;
using KhachSan.Data;

namespace KhachSan.Repositories
{
    public class UserRoleRepository
    {
        private DatabaseConnection _connection;

        public UserRoleRepository(DatabaseConnection connection)
        {
            _connection = connection;
        }

        public UserRole GetByUser(int maUser, string loaiUser)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT MaUserRole, MaUser, LoaiUser, MaRole, NgayGan FROM USER_ROLE WHERE MaUser = @MaUser AND LoaiUser = @LoaiUser",
                    conn);
                cmd.Parameters.AddWithValue("@MaUser", maUser);
                cmd.Parameters.AddWithValue("@LoaiUser", loaiUser);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new UserRole
                    {
                        MaUserRole = (int)reader["MaUserRole"],
                        MaUser = (int)reader["MaUser"],
                        LoaiUser = (string)reader["LoaiUser"],
                        MaRole = (int)reader["MaRole"],
                        NgayGan = (DateTime)reader["NgayGan"]
                    };
                }
            }
            return null;
        }

        public bool Add(UserRole userRole)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO USER_ROLE (MaUser, LoaiUser, MaRole, NgayGan) VALUES (@MaUser, @LoaiUser, @MaRole, @NgayGan)",
                    conn);
                cmd.Parameters.AddWithValue("@MaUser", userRole.MaUser);
                cmd.Parameters.AddWithValue("@LoaiUser", userRole.LoaiUser);
                cmd.Parameters.AddWithValue("@MaRole", userRole.MaRole);
                cmd.Parameters.AddWithValue("@NgayGan", DateTime.Now);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Update(UserRole userRole)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "UPDATE USER_ROLE SET MaRole = @MaRole WHERE MaUser = @MaUser AND LoaiUser = @LoaiUser",
                    conn);
                cmd.Parameters.AddWithValue("@MaRole", userRole.MaRole);
                cmd.Parameters.AddWithValue("@MaUser", userRole.MaUser);
                cmd.Parameters.AddWithValue("@LoaiUser", userRole.LoaiUser);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(int maUserRole)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM USER_ROLE WHERE MaUserRole = @MaUserRole", conn);
                cmd.Parameters.AddWithValue("@MaUserRole", maUserRole);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
