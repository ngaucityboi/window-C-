using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using KhachSan.Models;
using KhachSan.Data;

namespace KhachSan.Repositories
{
    public class TraPhongRepository
    {
        private DatabaseConnection _connection;

        public TraPhongRepository(DatabaseConnection connection)
        {
            _connection = connection;
        }

        public List<TraPhong> GetAll()
        {
            List<TraPhong> traPhongs = new List<TraPhong>();
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT MaTraPhong, MaNhanPhong, NgayGioTra, NgayGioInHoaDon, SoDem, TienPhong, " +
                    "TongPhuPhi, TienCocDaTru, SoGioQuaHan, TienPhuPhiQuaHan, TongThanhToan FROM TRAPHONG",
                    conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    traPhongs.Add(MapToTraPhong(reader));
                }
            }
            return traPhongs;
        }

        public TraPhong GetById(int maTraPhong)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT MaTraPhong, MaNhanPhong, NgayGioTra, NgayGioInHoaDon, SoDem, TienPhong, " +
                    "TongPhuPhi, TienCocDaTru, SoGioQuaHan, TienPhuPhiQuaHan, TongThanhToan FROM TRAPHONG WHERE MaTraPhong = @MaTraPhong",
                    conn);
                cmd.Parameters.AddWithValue("@MaTraPhong", maTraPhong);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return MapToTraPhong(reader);
                }
            }
            return null;
        }

        public bool Add(TraPhong traPhong)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO TRAPHONG (MaNhanPhong, NgayGioTra, NgayGioInHoaDon, SoDem, TienPhong, " +
                    "TongPhuPhi, TienCocDaTru, SoGioQuaHan, TienPhuPhiQuaHan, TongThanhToan) " +
                    "VALUES (@MaNhanPhong, @NgayGioTra, @NgayGioInHoaDon, @SoDem, @TienPhong, " +
                    "@TongPhuPhi, @TienCocDaTru, @SoGioQuaHan, @TienPhuPhiQuaHan, @TongThanhToan)",
                    conn);
                
                cmd.Parameters.AddWithValue("@MaNhanPhong", traPhong.MaNhanPhong);
                cmd.Parameters.AddWithValue("@NgayGioTra", traPhong.NgayGioTra);
                cmd.Parameters.AddWithValue("@NgayGioInHoaDon", traPhong.NgayGioInHoaDon);
                cmd.Parameters.AddWithValue("@SoDem", traPhong.SoDem);
                cmd.Parameters.AddWithValue("@TienPhong", traPhong.TienPhong);
                cmd.Parameters.AddWithValue("@TongPhuPhi", traPhong.TongPhuPhi);
                cmd.Parameters.AddWithValue("@TienCocDaTru", traPhong.TienCocDaTru);
                cmd.Parameters.AddWithValue("@SoGioQuaHan", traPhong.SoGioQuaHan ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@TienPhuPhiQuaHan", traPhong.TienPhuPhiQuaHan ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@TongThanhToan", traPhong.TongThanhToan);
                
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Update(TraPhong traPhong)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "UPDATE TRAPHONG SET MaNhanPhong = @MaNhanPhong, NgayGioTra = @NgayGioTra, " +
                    "NgayGioInHoaDon = @NgayGioInHoaDon, SoDem = @SoDem, TienPhong = @TienPhong, " +
                    "TongPhuPhi = @TongPhuPhi, TienCocDaTru = @TienCocDaTru, SoGioQuaHan = @SoGioQuaHan, " +
                    "TienPhuPhiQuaHan = @TienPhuPhiQuaHan, TongThanhToan = @TongThanhToan WHERE MaTraPhong = @MaTraPhong",
                    conn);
                
                cmd.Parameters.AddWithValue("@MaNhanPhong", traPhong.MaNhanPhong);
                cmd.Parameters.AddWithValue("@NgayGioTra", traPhong.NgayGioTra);
                cmd.Parameters.AddWithValue("@NgayGioInHoaDon", traPhong.NgayGioInHoaDon);
                cmd.Parameters.AddWithValue("@SoDem", traPhong.SoDem);
                cmd.Parameters.AddWithValue("@TienPhong", traPhong.TienPhong);
                cmd.Parameters.AddWithValue("@TongPhuPhi", traPhong.TongPhuPhi);
                cmd.Parameters.AddWithValue("@TienCocDaTru", traPhong.TienCocDaTru);
                cmd.Parameters.AddWithValue("@SoGioQuaHan", traPhong.SoGioQuaHan ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@TienPhuPhiQuaHan", traPhong.TienPhuPhiQuaHan ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@TongThanhToan", traPhong.TongThanhToan);
                cmd.Parameters.AddWithValue("@MaTraPhong", traPhong.MaTraPhong);
                
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(int maTraPhong)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM TRAPHONG WHERE MaTraPhong = @MaTraPhong", conn);
                cmd.Parameters.AddWithValue("@MaTraPhong", maTraPhong);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        private TraPhong MapToTraPhong(SqlDataReader reader)
        {
            return new TraPhong
            {
                MaTraPhong = (int)reader["MaTraPhong"],
                MaNhanPhong = (int)reader["MaNhanPhong"],
                NgayGioTra = (DateTime)reader["NgayGioTra"],
                NgayGioInHoaDon = (DateTime)reader["NgayGioInHoaDon"],
                SoDem = (int)reader["SoDem"],
                TienPhong = (decimal)reader["TienPhong"],
                TongPhuPhi = (decimal)reader["TongPhuPhi"],
                TienCocDaTru = (decimal)reader["TienCocDaTru"],
                SoGioQuaHan = reader["SoGioQuaHan"] != DBNull.Value ? (int?)reader["SoGioQuaHan"] : null,
                TienPhuPhiQuaHan = reader["TienPhuPhiQuaHan"] != DBNull.Value ? (decimal?)reader["TienPhuPhiQuaHan"] : null,
                TongThanhToan = (decimal)reader["TongThanhToan"]
            };
        }
    }
}
