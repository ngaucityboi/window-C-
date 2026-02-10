using System;
using KhachSan.Data;
using System.Collections.Generic;
using System.Data.SqlClient;
using KhachSan.Models;

namespace KhachSan.Repositories
{
    public class MinibarRepository
    {
        private DatabaseConnection _connection;

        public MinibarRepository(DatabaseConnection connection)
        {
            _connection = connection;
        }

        public List<Minibar> GetAll()
        {
            List<Minibar> minibars = new List<Minibar>();
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT MaMinibar, MaPhong, TenMinibar, NgayTao, NgayCapNhat FROM MINIBAR",
                    conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    minibars.Add(MapToMinibar(reader));
                }
            }
            return minibars;
        }

        public Minibar GetById(int maMinibar)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT MaMinibar, MaPhong, TenMinibar, NgayTao, NgayCapNhat FROM MINIBAR WHERE MaMinibar = @MaMinibar",
                    conn);
                cmd.Parameters.AddWithValue("@MaMinibar", maMinibar);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return MapToMinibar(reader);
                }
            }
            return null;
        }

        public Minibar GetByMaPhong(int maPhong)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT MaMinibar, MaPhong, TenMinibar, NgayTao, NgayCapNhat FROM MINIBAR WHERE MaPhong = @MaPhong",
                    conn);
                cmd.Parameters.AddWithValue("@MaPhong", maPhong);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return MapToMinibar(reader);
                }
            }
            return null;
        }

        public bool Add(Minibar minibar)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO MINIBAR (MaPhong, TenMinibar, NgayTao) VALUES (@MaPhong, @TenMinibar, @NgayTao)",
                    conn);
                
                cmd.Parameters.AddWithValue("@MaPhong", minibar.MaPhong);
                cmd.Parameters.AddWithValue("@TenMinibar", minibar.TenMinibar ?? "");
                cmd.Parameters.AddWithValue("@NgayTao", DateTime.Now);

                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        public bool Update(Minibar minibar)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "UPDATE MINIBAR SET TenMinibar = @TenMinibar, NgayCapNhat = @NgayCapNhat WHERE MaMinibar = @MaMinibar",
                    conn);
                
                cmd.Parameters.AddWithValue("@MaMinibar", minibar.MaMinibar);
                cmd.Parameters.AddWithValue("@TenMinibar", minibar.TenMinibar ?? "");
                cmd.Parameters.AddWithValue("@NgayCapNhat", DateTime.Now);

                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        public bool Delete(int maMinibar)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM MINIBAR WHERE MaMinibar = @MaMinibar", conn);
                cmd.Parameters.AddWithValue("@MaMinibar", maMinibar);

                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        private Minibar MapToMinibar(SqlDataReader reader)
        {
            return new Minibar
            {
                MaMinibar = (int)reader["MaMinibar"],
                MaPhong = (int)reader["MaPhong"],
                TenMinibar = (string)reader["TenMinibar"],
                NgayTao = (DateTime)reader["NgayTao"],
                NgayCapNhat = reader["NgayCapNhat"] != System.DBNull.Value ? (DateTime?)reader["NgayCapNhat"] : null
            };
        }
    }
}

