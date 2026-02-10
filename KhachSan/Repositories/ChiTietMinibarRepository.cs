using System;
using KhachSan.Data;
using System.Collections.Generic;
using System.Data.SqlClient;
using KhachSan.Models;

namespace KhachSan.Repositories
{
    public class ChiTietMinibarRepository
    {
        private DatabaseConnection _connection;

        public ChiTietMinibarRepository(DatabaseConnection connection)
        {
            _connection = connection;
        }

        public List<ChiTietMinibar> GetAll()
        {
            List<ChiTietMinibar> chiTiets = new List<ChiTietMinibar>();
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT MaChiTietMinibar, MaMinibar, MaNhanPhong, TenHangHoa, SoLuong, Gia, ThanhTien, NgayLapBan, NgayTao FROM CHITIETNINIBAR",
                    conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    chiTiets.Add(MapToChiTietMinibar(reader));
                }
            }
            return chiTiets;
        }

        public ChiTietMinibar GetById(int maChiTietMinibar)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT MaChiTietMinibar, MaMinibar, MaNhanPhong, TenHangHoa, SoLuong, Gia, ThanhTien, NgayLapBan, NgayTao FROM CHITIETNINIBAR WHERE MaChiTietMinibar = @MaChiTietMinibar",
                    conn);
                cmd.Parameters.AddWithValue("@MaChiTietMinibar", maChiTietMinibar);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return MapToChiTietMinibar(reader);
                }
            }
            return null;
        }

        public List<ChiTietMinibar> GetByMaNhanPhong(int maNhanPhong)
        {
            List<ChiTietMinibar> chiTiets = new List<ChiTietMinibar>();
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT MaChiTietMinibar, MaMinibar, MaNhanPhong, TenHangHoa, SoLuong, Gia, ThanhTien, NgayLapBan, NgayTao FROM CHITIETNINIBAR WHERE MaNhanPhong = @MaNhanPhong",
                    conn);
                cmd.Parameters.AddWithValue("@MaNhanPhong", maNhanPhong);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    chiTiets.Add(MapToChiTietMinibar(reader));
                }
            }
            return chiTiets;
        }

        public bool Add(ChiTietMinibar chiTiet)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO CHITIETNINIBAR (MaMinibar, MaNhanPhong, TenHangHoa, SoLuong, Gia, ThanhTien, NgayLapBan, NgayTao) " +
                    "VALUES (@MaMinibar, @MaNhanPhong, @TenHangHoa, @SoLuong, @Gia, @ThanhTien, @NgayLapBan, @NgayTao)",
                    conn);
                
                cmd.Parameters.AddWithValue("@MaMinibar", chiTiet.MaMinibar);
                cmd.Parameters.AddWithValue("@MaNhanPhong", chiTiet.MaNhanPhong);
                cmd.Parameters.AddWithValue("@TenHangHoa", chiTiet.TenHangHoa ?? "");
                cmd.Parameters.AddWithValue("@SoLuong", chiTiet.SoLuong);
                cmd.Parameters.AddWithValue("@Gia", chiTiet.Gia);
                cmd.Parameters.AddWithValue("@ThanhTien", chiTiet.ThanhTien);
                cmd.Parameters.AddWithValue("@NgayLapBan", chiTiet.NgayLapBan);
                cmd.Parameters.AddWithValue("@NgayTao", DateTime.Now);

                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        public bool Update(ChiTietMinibar chiTiet)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "UPDATE CHITIETNINIBAR SET TenHangHoa = @TenHangHoa, SoLuong = @SoLuong, Gia = @Gia, ThanhTien = @ThanhTien WHERE MaChiTietMinibar = @MaChiTietMinibar",
                    conn);
                
                cmd.Parameters.AddWithValue("@MaChiTietMinibar", chiTiet.MaChiTietMinibar);
                cmd.Parameters.AddWithValue("@TenHangHoa", chiTiet.TenHangHoa ?? "");
                cmd.Parameters.AddWithValue("@SoLuong", chiTiet.SoLuong);
                cmd.Parameters.AddWithValue("@Gia", chiTiet.Gia);
                cmd.Parameters.AddWithValue("@ThanhTien", chiTiet.ThanhTien);

                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        public bool Delete(int maChiTietMinibar)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM CHITIETNINIBAR WHERE MaChiTietMinibar = @MaChiTietMinibar", conn);
                cmd.Parameters.AddWithValue("@MaChiTietMinibar", maChiTietMinibar);

                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        private ChiTietMinibar MapToChiTietMinibar(SqlDataReader reader)
        {
            return new ChiTietMinibar
            {
                MaChiTietMinibar = (int)reader["MaChiTietMinibar"],
                MaMinibar = (int)reader["MaMinibar"],
                MaNhanPhong = (int)reader["MaNhanPhong"],
                TenHangHoa = (string)reader["TenHangHoa"],
                SoLuong = (int)reader["SoLuong"],
                Gia = (decimal)reader["Gia"],
                ThanhTien = (decimal)reader["ThanhTien"],
                NgayLapBan = (DateTime)reader["NgayLapBan"],
                NgayTao = (DateTime)reader["NgayTao"]
            };
        }
    }
}

