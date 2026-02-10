using System;
using KhachSan.Data;
using System.Collections.Generic;
using System.Data.SqlClient;
using KhachSan.Models;

namespace KhachSan.Repositories
{
    public class DamageReportRepository
    {
        private DatabaseConnection _connection;

        public DamageReportRepository(DatabaseConnection connection)
        {
            _connection = connection;
        }

        public List<DamageReport> GetAll()
        {
            List<DamageReport> reports = new List<DamageReport>();
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT MaBaoCaoHuHong, MaPhong, MaNhanPhong, NoiDungHuHong, MucDo, ChiPhiSuaChua, NgayBaoCao, MaNhanVienBaoCao, TrangThai, NgayCapNhat FROM BAOCAOHUHONG",
                    conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    reports.Add(MapToDamageReport(reader));
                }
            }
            return reports;
        }

        public DamageReport GetById(int maBaoCaoHuHong)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT MaBaoCaoHuHong, MaPhong, MaNhanPhong, NoiDungHuHong, MucDo, ChiPhiSuaChua, NgayBaoCao, MaNhanVienBaoCao, TrangThai, NgayCapNhat FROM BAOCAOHUHONG WHERE MaBaoCaoHuHong = @MaBaoCaoHuHong",
                    conn);
                cmd.Parameters.AddWithValue("@MaBaoCaoHuHong", maBaoCaoHuHong);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return MapToDamageReport(reader);
                }
            }
            return null;
        }

        public List<DamageReport> GetByMaPhong(int maPhong)
        {
            List<DamageReport> reports = new List<DamageReport>();
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT MaBaoCaoHuHong, MaPhong, MaNhanPhong, NoiDungHuHong, MucDo, ChiPhiSuaChua, NgayBaoCao, MaNhanVienBaoCao, TrangThai, NgayCapNhat FROM BAOCAOHUHONG WHERE MaPhong = @MaPhong ORDER BY NgayBaoCao DESC",
                    conn);
                cmd.Parameters.AddWithValue("@MaPhong", maPhong);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    reports.Add(MapToDamageReport(reader));
                }
            }
            return reports;
        }

        public bool Add(DamageReport report)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO BAOCAOHUHONG (MaPhong, MaNhanPhong, NoiDungHuHong, MucDo, ChiPhiSuaChua, NgayBaoCao, MaNhanVienBaoCao, TrangThai) " +
                    "VALUES (@MaPhong, @MaNhanPhong, @NoiDungHuHong, @MucDo, @ChiPhiSuaChua, @NgayBaoCao, @MaNhanVienBaoCao, @TrangThai)",
                    conn);
                
                cmd.Parameters.AddWithValue("@MaPhong", report.MaPhong);
                cmd.Parameters.AddWithValue("@MaNhanPhong", report.MaNhanPhong);
                cmd.Parameters.AddWithValue("@NoiDungHuHong", report.NoiDungHuHong ?? "");
                cmd.Parameters.AddWithValue("@MucDo", report.MucDo ?? "");
                cmd.Parameters.AddWithValue("@ChiPhiSuaChua", report.ChiPhiSuaChua);
                cmd.Parameters.AddWithValue("@NgayBaoCao", report.NgayBaoCao);
                cmd.Parameters.AddWithValue("@MaNhanVienBaoCao", report.MaNhanVienBaoCao);
                cmd.Parameters.AddWithValue("@TrangThai", report.TrangThai ?? "Chưa sửa");

                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        public bool Update(DamageReport report)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "UPDATE BAOCAOHUHONG SET TrangThai = @TrangThai, ChiPhiSuaChua = @ChiPhiSuaChua, NgayCapNhat = @NgayCapNhat WHERE MaBaoCaoHuHong = @MaBaoCaoHuHong",
                    conn);
                
                cmd.Parameters.AddWithValue("@MaBaoCaoHuHong", report.MaBaoCaoHuHong);
                cmd.Parameters.AddWithValue("@TrangThai", report.TrangThai ?? "Chưa sửa");
                cmd.Parameters.AddWithValue("@ChiPhiSuaChua", report.ChiPhiSuaChua);
                cmd.Parameters.AddWithValue("@NgayCapNhat", DateTime.Now);

                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        public bool Delete(int maBaoCaoHuHong)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM BAOCAOHUHONG WHERE MaBaoCaoHuHong = @MaBaoCaoHuHong", conn);
                cmd.Parameters.AddWithValue("@MaBaoCaoHuHong", maBaoCaoHuHong);

                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        private DamageReport MapToDamageReport(SqlDataReader reader)
        {
            return new DamageReport
            {
                MaBaoCaoHuHong = (int)reader["MaBaoCaoHuHong"],
                MaPhong = (int)reader["MaPhong"],
                MaNhanPhong = (int)reader["MaNhanPhong"],
                NoiDungHuHong = (string)reader["NoiDungHuHong"],
                MucDo = (string)reader["MucDo"],
                ChiPhiSuaChua = (decimal)reader["ChiPhiSuaChua"],
                NgayBaoCao = (DateTime)reader["NgayBaoCao"],
                MaNhanVienBaoCao = (int)reader["MaNhanVienBaoCao"],
                TrangThai = (string)reader["TrangThai"],
                NgayCapNhat = reader["NgayCapNhat"] != System.DBNull.Value ? (DateTime?)reader["NgayCapNhat"] : null
            };
        }
    }
}

