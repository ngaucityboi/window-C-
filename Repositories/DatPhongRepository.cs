using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using KhachSan.Models;
using KhachSan.Data;

namespace KhachSan.Repositories
{
    public class DatPhongRepository
    {
        private DatabaseConnection _connection;

        public DatPhongRepository(DatabaseConnection connection)
        {
            _connection = connection;
        }

        public List<DatPhong> GetAll()
        {
            List<DatPhong> datPhongs = new List<DatPhong>();
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT MaDatPhong, MaKH, MaPhong, NgayDen, GioDen, NgayDi, GioDi, LoaiThue, " +
                    "SoGioDat, SoDemDat, TienCoc, TrangThaiDat, LoaiDat, NgayGioTao FROM DATPHONG",
                    conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    datPhongs.Add(MapToDatPhong(reader));
                }
            }
            return datPhongs;
        }

        public DatPhong GetById(int maDatPhong)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT MaDatPhong, MaKH, MaPhong, NgayDen, GioDen, NgayDi, GioDi, LoaiThue, " +
                    "SoGioDat, SoDemDat, TienCoc, TrangThaiDat, LoaiDat, NgayGioTao FROM DATPHONG WHERE MaDatPhong = @MaDatPhong",
                    conn);
                cmd.Parameters.AddWithValue("@MaDatPhong", maDatPhong);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return MapToDatPhong(reader);
                }
            }
            return null;
        }

        public List<DatPhong> GetByKhachHang(int maKH)
        {
            List<DatPhong> datPhongs = new List<DatPhong>();
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT MaDatPhong, MaKH, MaPhong, NgayDen, GioDen, NgayDi, GioDi, LoaiThue, " +
                    "SoGioDat, SoDemDat, TienCoc, TrangThaiDat, LoaiDat, NgayGioTao FROM DATPHONG WHERE MaKH = @MaKH",
                    conn);
                cmd.Parameters.AddWithValue("@MaKH", maKH);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    datPhongs.Add(MapToDatPhong(reader));
                }
            }
            return datPhongs;
        }

        public bool Add(DatPhong datPhong)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO DATPHONG (MaKH, MaPhong, NgayDen, GioDen, NgayDi, GioDi, LoaiThue, " +
                    "SoGioDat, SoDemDat, TienCoc, TrangThaiDat, LoaiDat, NgayGioTao) " +
                    "VALUES (@MaKH, @MaPhong, @NgayDen, @GioDen, @NgayDi, @GioDi, @LoaiThue, " +
                    "@SoGioDat, @SoDemDat, @TienCoc, @TrangThaiDat, @LoaiDat, @NgayGioTao)",
                    conn);
                
                cmd.Parameters.AddWithValue("@MaKH", datPhong.MaKH);
                cmd.Parameters.AddWithValue("@MaPhong", datPhong.MaPhong);
                cmd.Parameters.AddWithValue("@NgayDen", datPhong.NgayDen);
                cmd.Parameters.AddWithValue("@GioDen", datPhong.GioDen);
                cmd.Parameters.AddWithValue("@NgayDi", datPhong.NgayDi);
                cmd.Parameters.AddWithValue("@GioDi", datPhong.GioDi);
                cmd.Parameters.AddWithValue("@LoaiThue", datPhong.LoaiThue);
                cmd.Parameters.AddWithValue("@SoGioDat", datPhong.SoGioDat ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@SoDemDat", datPhong.SoDemDat ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@TienCoc", datPhong.TienCoc);
                cmd.Parameters.AddWithValue("@TrangThaiDat", datPhong.TrangThaiDat);
                cmd.Parameters.AddWithValue("@LoaiDat", datPhong.LoaiDat);
                cmd.Parameters.AddWithValue("@NgayGioTao", datPhong.NgayGioTao);
                
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Update(DatPhong datPhong)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "UPDATE DATPHONG SET MaKH = @MaKH, MaPhong = @MaPhong, NgayDen = @NgayDen, " +
                    "GioDen = @GioDen, NgayDi = @NgayDi, GioDi = @GioDi, LoaiThue = @LoaiThue, " +
                    "SoGioDat = @SoGioDat, SoDemDat = @SoDemDat, TienCoc = @TienCoc, " +
                    "TrangThaiDat = @TrangThaiDat, LoaiDat = @LoaiDat WHERE MaDatPhong = @MaDatPhong",
                    conn);
                
                cmd.Parameters.AddWithValue("@MaKH", datPhong.MaKH);
                cmd.Parameters.AddWithValue("@MaPhong", datPhong.MaPhong);
                cmd.Parameters.AddWithValue("@NgayDen", datPhong.NgayDen);
                cmd.Parameters.AddWithValue("@GioDen", datPhong.GioDen);
                cmd.Parameters.AddWithValue("@NgayDi", datPhong.NgayDi);
                cmd.Parameters.AddWithValue("@GioDi", datPhong.GioDi);
                cmd.Parameters.AddWithValue("@LoaiThue", datPhong.LoaiThue);
                cmd.Parameters.AddWithValue("@SoGioDat", datPhong.SoGioDat ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@SoDemDat", datPhong.SoDemDat ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@TienCoc", datPhong.TienCoc);
                cmd.Parameters.AddWithValue("@TrangThaiDat", datPhong.TrangThaiDat);
                cmd.Parameters.AddWithValue("@LoaiDat", datPhong.LoaiDat);
                cmd.Parameters.AddWithValue("@MaDatPhong", datPhong.MaDatPhong);
                
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(int maDatPhong)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM DATPHONG WHERE MaDatPhong = @MaDatPhong", conn);
                cmd.Parameters.AddWithValue("@MaDatPhong", maDatPhong);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        private DatPhong MapToDatPhong(SqlDataReader reader)
        {
            return new DatPhong
            {
                MaDatPhong = (int)reader["MaDatPhong"],
                MaKH = (int)reader["MaKH"],
                MaPhong = (int)reader["MaPhong"],
                NgayDen = (DateTime)reader["NgayDen"],
                GioDen = (TimeSpan)reader["GioDen"],
                NgayDi = (DateTime)reader["NgayDi"],
                GioDi = (TimeSpan)reader["GioDi"],
                LoaiThue = (string)reader["LoaiThue"],
                SoGioDat = reader["SoGioDat"] != DBNull.Value ? (int?)reader["SoGioDat"] : null,
                SoDemDat = reader["SoDemDat"] != DBNull.Value ? (int?)reader["SoDemDat"] : null,
                TienCoc = (decimal)reader["TienCoc"],
                TrangThaiDat = (string)reader["TrangThaiDat"],
                LoaiDat = (string)reader["LoaiDat"],
                NgayGioTao = (DateTime)reader["NgayGioTao"]
            };
        }
    }
}
