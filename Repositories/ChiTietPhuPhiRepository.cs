using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using KhachSan.Models;
using KhachSan.Data;

namespace KhachSan.Repositories
{
    public class ChiTietPhuPhiRepository
    {
        private DatabaseConnection _connection;

        public ChiTietPhuPhiRepository(DatabaseConnection connection)
        {
            _connection = connection;
        }

        public List<ChiTietPhuPhi> GetAll()
        {
            List<ChiTietPhuPhi> chiTietPhuPhis = new List<ChiTietPhuPhi>();
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT MaCTPP, MaTraPhong, MaPhuPhi, SoLuong, ThanhTien, NgayGioTao FROM CHITIET_PHUPHI",
                    conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    chiTietPhuPhis.Add(MapToChiTietPhuPhi(reader));
                }
            }
            return chiTietPhuPhis;
        }

        public ChiTietPhuPhi GetById(int maCTPP)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT MaCTPP, MaTraPhong, MaPhuPhi, SoLuong, ThanhTien, NgayGioTao FROM CHITIET_PHUPHI WHERE MaCTPP = @MaCTPP",
                    conn);
                cmd.Parameters.AddWithValue("@MaCTPP", maCTPP);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return MapToChiTietPhuPhi(reader);
                }
            }
            return null;
        }

        public List<ChiTietPhuPhi> GetByTraPhong(int maTraPhong)
        {
            List<ChiTietPhuPhi> chiTietPhuPhis = new List<ChiTietPhuPhi>();
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT MaCTPP, MaTraPhong, MaPhuPhi, SoLuong, ThanhTien, NgayGioTao FROM CHITIET_PHUPHI WHERE MaTraPhong = @MaTraPhong",
                    conn);
                cmd.Parameters.AddWithValue("@MaTraPhong", maTraPhong);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    chiTietPhuPhis.Add(MapToChiTietPhuPhi(reader));
                }
            }
            return chiTietPhuPhis;
        }

        public bool Add(ChiTietPhuPhi chiTietPhuPhi)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO CHITIET_PHUPHI (MaTraPhong, MaPhuPhi, SoLuong, ThanhTien, NgayGioTao) " +
                    "VALUES (@MaTraPhong, @MaPhuPhi, @SoLuong, @ThanhTien, @NgayGioTao)",
                    conn);
                
                cmd.Parameters.AddWithValue("@MaTraPhong", chiTietPhuPhi.MaTraPhong);
                cmd.Parameters.AddWithValue("@MaPhuPhi", chiTietPhuPhi.MaPhuPhi);
                cmd.Parameters.AddWithValue("@SoLuong", chiTietPhuPhi.SoLuong);
                cmd.Parameters.AddWithValue("@ThanhTien", chiTietPhuPhi.ThanhTien);
                cmd.Parameters.AddWithValue("@NgayGioTao", chiTietPhuPhi.NgayGioTao);
                
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Update(ChiTietPhuPhi chiTietPhuPhi)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "UPDATE CHITIET_PHUPHI SET MaTraPhong = @MaTraPhong, MaPhuPhi = @MaPhuPhi, " +
                    "SoLuong = @SoLuong, ThanhTien = @ThanhTien WHERE MaCTPP = @MaCTPP",
                    conn);
                
                cmd.Parameters.AddWithValue("@MaTraPhong", chiTietPhuPhi.MaTraPhong);
                cmd.Parameters.AddWithValue("@MaPhuPhi", chiTietPhuPhi.MaPhuPhi);
                cmd.Parameters.AddWithValue("@SoLuong", chiTietPhuPhi.SoLuong);
                cmd.Parameters.AddWithValue("@ThanhTien", chiTietPhuPhi.ThanhTien);
                cmd.Parameters.AddWithValue("@MaCTPP", chiTietPhuPhi.MaCTPP);
                
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(int maCTPP)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM CHITIET_PHUPHI WHERE MaCTPP = @MaCTPP", conn);
                cmd.Parameters.AddWithValue("@MaCTPP", maCTPP);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        private ChiTietPhuPhi MapToChiTietPhuPhi(SqlDataReader reader)
        {
            return new ChiTietPhuPhi
            {
                MaCTPP = (int)reader["MaCTPP"],
                MaTraPhong = (int)reader["MaTraPhong"],
                MaPhuPhi = (int)reader["MaPhuPhi"],
                SoLuong = (int)reader["SoLuong"],
                ThanhTien = (decimal)reader["ThanhTien"],
                NgayGioTao = (DateTime)reader["NgayGioTao"]
            };
        }
    }
}
