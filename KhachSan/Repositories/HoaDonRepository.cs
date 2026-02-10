using System;
using KhachSan.Data;
using System.Collections.Generic;
using System.Data.SqlClient;
using KhachSan.Models;

namespace KhachSan.Repositories
{
    public class HoaDonRepository
    {
        private DatabaseConnection _connection;

        public HoaDonRepository(DatabaseConnection connection)
        {
            _connection = connection;
        }

        public List<HoaDon> GetAll()
        {
            List<HoaDon> hoaDons = new List<HoaDon>();
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT MaHoaDon, MaTraPhong, MaKH, NgayLapHoaDon, TenKhachHang, DiaChiKhachHang, SDTKhachHang, " +
                    "MaPhong, SoPhong, NgayNhan, NgayTra, LoaiThue, TienPhong, TongPhuPhi, TongMinibar, ChiPhiHuHong, " +
                    "TienCocDaTru, TongThanhToan, SoTienCanThanhToan, TrangThai, NgayCanTraTienQuaHan, NgayTao, NgayCapNhat FROM HOADON ORDER BY NgayLapHoaDon DESC",
                    conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    hoaDons.Add(MapToHoaDon(reader));
                }
            }
            return hoaDons;
        }

        public HoaDon GetById(int maHoaDon)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT MaHoaDon, MaTraPhong, MaKH, NgayLapHoaDon, TenKhachHang, DiaChiKhachHang, SDTKhachHang, " +
                    "MaPhong, SoPhong, NgayNhan, NgayTra, LoaiThue, TienPhong, TongPhuPhi, TongMinibar, ChiPhiHuHong, " +
                    "TienCocDaTru, TongThanhToan, SoTienCanThanhToan, TrangThai, NgayCanTraTienQuaHan, NgayTao, NgayCapNhat FROM HOADON WHERE MaHoaDon = @MaHoaDon",
                    conn);
                cmd.Parameters.AddWithValue("@MaHoaDon", maHoaDon);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return MapToHoaDon(reader);
                }
            }
            return null;
        }

        public HoaDon GetByMaTraPhong(int maTraPhong)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT MaHoaDon, MaTraPhong, MaKH, NgayLapHoaDon, TenKhachHang, DiaChiKhachHang, SDTKhachHang, " +
                    "MaPhong, SoPhong, NgayNhan, NgayTra, LoaiThue, TienPhong, TongPhuPhi, TongMinibar, ChiPhiHuHong, " +
                    "TienCocDaTru, TongThanhToan, SoTienCanThanhToan, TrangThai, NgayCanTraTienQuaHan, NgayTao, NgayCapNhat FROM HOADON WHERE MaTraPhong = @MaTraPhong",
                    conn);
                cmd.Parameters.AddWithValue("@MaTraPhong", maTraPhong);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return MapToHoaDon(reader);
                }
            }
            return null;
        }

        public List<HoaDon> GetByMaKH(int maKH)
        {
            List<HoaDon> hoaDons = new List<HoaDon>();
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT MaHoaDon, MaTraPhong, MaKH, NgayLapHoaDon, TenKhachHang, DiaChiKhachHang, SDTKhachHang, " +
                    "MaPhong, SoPhong, NgayNhan, NgayTra, LoaiThue, TienPhong, TongPhuPhi, TongMinibar, ChiPhiHuHong, " +
                    "TienCocDaTru, TongThanhToan, SoTienCanThanhToan, TrangThai, NgayCanTraTienQuaHan, NgayTao, NgayCapNhat FROM HOADON WHERE MaKH = @MaKH ORDER BY NgayLapHoaDon DESC",
                    conn);
                cmd.Parameters.AddWithValue("@MaKH", maKH);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    hoaDons.Add(MapToHoaDon(reader));
                }
            }
            return hoaDons;
        }

        public bool Add(HoaDon hoaDon)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO HOADON (MaTraPhong, MaKH, NgayLapHoaDon, TenKhachHang, DiaChiKhachHang, SDTKhachHang, " +
                    "MaPhong, SoPhong, NgayNhan, NgayTra, LoaiThue, TienPhong, TongPhuPhi, TongMinibar, ChiPhiHuHong, " +
                    "TienCocDaTru, TongThanhToan, SoTienCanThanhToan, TrangThai, NgayCanTraTienQuaHan, NgayTao) " +
                    "VALUES (@MaTraPhong, @MaKH, @NgayLapHoaDon, @TenKhachHang, @DiaChiKhachHang, @SDTKhachHang, " +
                    "@MaPhong, @SoPhong, @NgayNhan, @NgayTra, @LoaiThue, @TienPhong, @TongPhuPhi, @TongMinibar, @ChiPhiHuHong, " +
                    "@TienCocDaTru, @TongThanhToan, @SoTienCanThanhToan, @TrangThai, @NgayCanTraTienQuaHan, @NgayTao)",
                    conn);
                
                cmd.Parameters.AddWithValue("@MaTraPhong", hoaDon.MaTraPhong);
                cmd.Parameters.AddWithValue("@MaKH", hoaDon.MaKH);
                cmd.Parameters.AddWithValue("@NgayLapHoaDon", hoaDon.NgayLapHoaDon);
                cmd.Parameters.AddWithValue("@TenKhachHang", hoaDon.TenKhachHang ?? "");
                cmd.Parameters.AddWithValue("@DiaChiKhachHang", hoaDon.DiaChiKhachHang ?? "");
                cmd.Parameters.AddWithValue("@SDTKhachHang", hoaDon.SDTKhachHang ?? "");
                cmd.Parameters.AddWithValue("@MaPhong", hoaDon.MaPhong);
                cmd.Parameters.AddWithValue("@SoPhong", hoaDon.SoPhong ?? "");
                cmd.Parameters.AddWithValue("@NgayNhan", hoaDon.NgayNhan);
                cmd.Parameters.AddWithValue("@NgayTra", hoaDon.NgayTra);
                cmd.Parameters.AddWithValue("@LoaiThue", hoaDon.LoaiThue ?? "");
                cmd.Parameters.AddWithValue("@TienPhong", hoaDon.TienPhong);
                cmd.Parameters.AddWithValue("@TongPhuPhi", hoaDon.TongPhuPhi);
                cmd.Parameters.AddWithValue("@TongMinibar", hoaDon.TongMinibar);
                cmd.Parameters.AddWithValue("@ChiPhiHuHong", hoaDon.ChiPhiHuHong);
                cmd.Parameters.AddWithValue("@TienCocDaTru", hoaDon.TienCocDaTru);
                cmd.Parameters.AddWithValue("@TongThanhToan", hoaDon.TongThanhToan);
                cmd.Parameters.AddWithValue("@SoTienCanThanhToan", hoaDon.SoTienCanThanhToan);
                cmd.Parameters.AddWithValue("@TrangThai", hoaDon.TrangThai ?? "Chưa thanh toán");
                cmd.Parameters.AddWithValue("@NgayCanTraTienQuaHan", hoaDon.NgayCanTraTienQuaHan);
                cmd.Parameters.AddWithValue("@NgayTao", DateTime.Now);

                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        public bool Update(HoaDon hoaDon)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "UPDATE HOADON SET TrangThai = @TrangThai, TongMinibar = @TongMinibar, ChiPhiHuHong = @ChiPhiHuHong, " +
                    "TongThanhToan = @TongThanhToan, SoTienCanThanhToan = @SoTienCanThanhToan, NgayCapNhat = @NgayCapNhat WHERE MaHoaDon = @MaHoaDon",
                    conn);
                
                cmd.Parameters.AddWithValue("@MaHoaDon", hoaDon.MaHoaDon);
                cmd.Parameters.AddWithValue("@TrangThai", hoaDon.TrangThai ?? "Chưa thanh toán");
                cmd.Parameters.AddWithValue("@TongMinibar", hoaDon.TongMinibar);
                cmd.Parameters.AddWithValue("@ChiPhiHuHong", hoaDon.ChiPhiHuHong);
                cmd.Parameters.AddWithValue("@TongThanhToan", hoaDon.TongThanhToan);
                cmd.Parameters.AddWithValue("@SoTienCanThanhToan", hoaDon.SoTienCanThanhToan);
                cmd.Parameters.AddWithValue("@NgayCapNhat", DateTime.Now);

                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        public bool Delete(int maHoaDon)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM HOADON WHERE MaHoaDon = @MaHoaDon", conn);
                cmd.Parameters.AddWithValue("@MaHoaDon", maHoaDon);

                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        private HoaDon MapToHoaDon(SqlDataReader reader)
        {
            return new HoaDon
            {
                MaHoaDon = (int)reader["MaHoaDon"],
                MaTraPhong = (int)reader["MaTraPhong"],
                MaKH = (int)reader["MaKH"],
                NgayLapHoaDon = (DateTime)reader["NgayLapHoaDon"],
                TenKhachHang = (string)reader["TenKhachHang"],
                DiaChiKhachHang = reader["DiaChiKhachHang"] != System.DBNull.Value ? (string)reader["DiaChiKhachHang"] : "",
                SDTKhachHang = reader["SDTKhachHang"] != System.DBNull.Value ? (string)reader["SDTKhachHang"] : "",
                MaPhong = (int)reader["MaPhong"],
                SoPhong = (string)reader["SoPhong"],
                NgayNhan = (DateTime)reader["NgayNhan"],
                NgayTra = (DateTime)reader["NgayTra"],
                LoaiThue = (string)reader["LoaiThue"],
                TienPhong = (decimal)reader["TienPhong"],
                TongPhuPhi = (decimal)reader["TongPhuPhi"],
                TongMinibar = (decimal)reader["TongMinibar"],
                ChiPhiHuHong = (decimal)reader["ChiPhiHuHong"],
                TienCocDaTru = (decimal)reader["TienCocDaTru"],
                TongThanhToan = (decimal)reader["TongThanhToan"],
                SoTienCanThanhToan = (decimal)reader["SoTienCanThanhToan"],
                TrangThai = (string)reader["TrangThai"],
                NgayCanTraTienQuaHan = (DateTime)reader["NgayCanTraTienQuaHan"],
                NgayTao = (DateTime)reader["NgayTao"],
                NgayCapNhat = reader["NgayCapNhat"] != System.DBNull.Value ? (DateTime?)reader["NgayCapNhat"] : null
            };
        }
    }
}

