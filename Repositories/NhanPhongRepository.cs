using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using KhachSan.Models;
using KhachSan.Data;

namespace KhachSan.Repositories
{
    public class NhanPhongRepository
    {
        private DatabaseConnection _connection;

        public NhanPhongRepository(DatabaseConnection connection)
        {
            _connection = connection;
        }

        public List<NhanPhong> GetAll()
        {
            List<NhanPhong> nhanPhongs = new List<NhanPhong>();
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT MaNhanPhong, MaPhong, MaKH, NgayGioNhan, NgayGioDuKienTra, " +
                    "LoaiNhanPhong, LoaiThue, SoGio, SoDem, MaDatPhong FROM NHANPHONG",
                    conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    nhanPhongs.Add(MapToNhanPhong(reader));
                }
            }
            return nhanPhongs;
        }

        public NhanPhong GetById(int maNhanPhong)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT MaNhanPhong, MaPhong, MaKH, NgayGioNhan, NgayGioDuKienTra, " +
                    "LoaiNhanPhong, LoaiThue, SoGio, SoDem, MaDatPhong FROM NHANPHONG WHERE MaNhanPhong = @MaNhanPhong",
                    conn);
                cmd.Parameters.AddWithValue("@MaNhanPhong", maNhanPhong);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return MapToNhanPhong(reader);
                }
            }
            return null;
        }

        public List<NhanPhong> GetByKhachHang(int maKH)
        {
            List<NhanPhong> nhanPhongs = new List<NhanPhong>();
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT MaNhanPhong, MaPhong, MaKH, NgayGioNhan, NgayGioDuKienTra, " +
                    "LoaiNhanPhong, LoaiThue, SoGio, SoDem, MaDatPhong FROM NHANPHONG WHERE MaKH = @MaKH",
                    conn);
                cmd.Parameters.AddWithValue("@MaKH", maKH);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    nhanPhongs.Add(MapToNhanPhong(reader));
                }
            }
            return nhanPhongs;
        }

        public bool Add(NhanPhong nhanPhong)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO NHANPHONG (MaPhong, MaKH, NgayGioNhan, NgayGioDuKienTra, " +
                    "LoaiNhanPhong, LoaiThue, SoGio, SoDem, MaDatPhong) " +
                    "VALUES (@MaPhong, @MaKH, @NgayGioNhan, @NgayGioDuKienTra, @LoaiNhanPhong, " +
                    "@LoaiThue, @SoGio, @SoDem, @MaDatPhong)",
                    conn);
                
                cmd.Parameters.AddWithValue("@MaPhong", nhanPhong.MaPhong);
                cmd.Parameters.AddWithValue("@MaKH", nhanPhong.MaKH);
                cmd.Parameters.AddWithValue("@NgayGioNhan", nhanPhong.NgayGioNhan);
                cmd.Parameters.AddWithValue("@NgayGioDuKienTra", nhanPhong.NgayGioDuKienTra);
                cmd.Parameters.AddWithValue("@LoaiNhanPhong", nhanPhong.LoaiNhanPhong);
                cmd.Parameters.AddWithValue("@LoaiThue", nhanPhong.LoaiThue);
                cmd.Parameters.AddWithValue("@SoGio", nhanPhong.SoGio ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@SoDem", nhanPhong.SoDem ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@MaDatPhong", nhanPhong.MaDatPhong ?? (object)DBNull.Value);
                
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Update(NhanPhong nhanPhong)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "UPDATE NHANPHONG SET MaPhong = @MaPhong, MaKH = @MaKH, NgayGioNhan = @NgayGioNhan, " +
                    "NgayGioDuKienTra = @NgayGioDuKienTra, LoaiNhanPhong = @LoaiNhanPhong, LoaiThue = @LoaiThue, " +
                    "SoGio = @SoGio, SoDem = @SoDem, MaDatPhong = @MaDatPhong WHERE MaNhanPhong = @MaNhanPhong",
                    conn);
                
                cmd.Parameters.AddWithValue("@MaPhong", nhanPhong.MaPhong);
                cmd.Parameters.AddWithValue("@MaKH", nhanPhong.MaKH);
                cmd.Parameters.AddWithValue("@NgayGioNhan", nhanPhong.NgayGioNhan);
                cmd.Parameters.AddWithValue("@NgayGioDuKienTra", nhanPhong.NgayGioDuKienTra);
                cmd.Parameters.AddWithValue("@LoaiNhanPhong", nhanPhong.LoaiNhanPhong);
                cmd.Parameters.AddWithValue("@LoaiThue", nhanPhong.LoaiThue);
                cmd.Parameters.AddWithValue("@SoGio", nhanPhong.SoGio ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@SoDem", nhanPhong.SoDem ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@MaDatPhong", nhanPhong.MaDatPhong ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@MaNhanPhong", nhanPhong.MaNhanPhong);
                
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(int maNhanPhong)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM NHANPHONG WHERE MaNhanPhong = @MaNhanPhong", conn);
                cmd.Parameters.AddWithValue("@MaNhanPhong", maNhanPhong);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        private NhanPhong MapToNhanPhong(SqlDataReader reader)
        {
            return new NhanPhong
            {
                MaNhanPhong = (int)reader["MaNhanPhong"],
                MaPhong = (int)reader["MaPhong"],
                MaKH = (int)reader["MaKH"],
                NgayGioNhan = (DateTime)reader["NgayGioNhan"],
                NgayGioDuKienTra = (DateTime)reader["NgayGioDuKienTra"],
                LoaiNhanPhong = (string)reader["LoaiNhanPhong"],
                LoaiThue = (string)reader["LoaiThue"],
                SoGio = reader["SoGio"] != DBNull.Value ? (int?)reader["SoGio"] : null,
                SoDem = reader["SoDem"] != DBNull.Value ? (int?)reader["SoDem"] : null,
                MaDatPhong = reader["MaDatPhong"] != DBNull.Value ? (int?)reader["MaDatPhong"] : null
            };
        }
    }
}
