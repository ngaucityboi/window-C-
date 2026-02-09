using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using KhachSan.Models;
using KhachSan.Data;

namespace KhachSan.Repositories
{
    public class LichSuRepository
    {
        private DatabaseConnection _connection;

        public LichSuRepository(DatabaseConnection connection)
        {
            _connection = connection;
        }

        public List<LichSu> GetAll()
        {
            List<LichSu> lichSus = new List<LichSu>();
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT MaLS, LoaiGiaoDich, NoiDung, ThoiGian, MaPhong, MaKH FROM LICHSU ORDER BY ThoiGian DESC",
                    conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lichSus.Add(MapToLichSu(reader));
                }
            }
            return lichSus;
        }

        public List<LichSu> GetByKhachHang(int maKH)
        {
            List<LichSu> lichSus = new List<LichSu>();
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT MaLS, LoaiGiaoDich, NoiDung, ThoiGian, MaPhong, MaKH FROM LICHSU WHERE MaKH = @MaKH ORDER BY ThoiGian DESC",
                    conn);
                cmd.Parameters.AddWithValue("@MaKH", maKH);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lichSus.Add(MapToLichSu(reader));
                }
            }
            return lichSus;
        }

        public List<LichSu> GetByPhong(int maPhong)
        {
            List<LichSu> lichSus = new List<LichSu>();
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT MaLS, LoaiGiaoDich, NoiDung, ThoiGian, MaPhong, MaKH FROM LICHSU WHERE MaPhong = @MaPhong ORDER BY ThoiGian DESC",
                    conn);
                cmd.Parameters.AddWithValue("@MaPhong", maPhong);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lichSus.Add(MapToLichSu(reader));
                }
            }
            return lichSus;
        }

        public bool Add(LichSu lichSu)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO LICHSU (LoaiGiaoDich, NoiDung, ThoiGian, MaPhong, MaKH) " +
                    "VALUES (@LoaiGiaoDich, @NoiDung, @ThoiGian, @MaPhong, @MaKH)",
                    conn);
                
                cmd.Parameters.AddWithValue("@LoaiGiaoDich", lichSu.LoaiGiaoDich);
                cmd.Parameters.AddWithValue("@NoiDung", lichSu.NoiDung);
                cmd.Parameters.AddWithValue("@ThoiGian", lichSu.ThoiGian);
                cmd.Parameters.AddWithValue("@MaPhong", lichSu.MaPhong ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@MaKH", lichSu.MaKH ?? (object)DBNull.Value);
                
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(int maLS)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM LICHSU WHERE MaLS = @MaLS", conn);
                cmd.Parameters.AddWithValue("@MaLS", maLS);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        private LichSu MapToLichSu(SqlDataReader reader)
        {
            return new LichSu
            {
                MaLS = (int)reader["MaLS"],
                LoaiGiaoDich = (string)reader["LoaiGiaoDich"],
                NoiDung = (string)reader["NoiDung"],
                ThoiGian = (DateTime)reader["ThoiGian"],
                MaPhong = reader["MaPhong"] != DBNull.Value ? (int?)reader["MaPhong"] : null,
                MaKH = reader["MaKH"] != DBNull.Value ? (int?)reader["MaKH"] : null
            };
        }
    }
}
