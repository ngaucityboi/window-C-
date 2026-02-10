using System;
using KhachSan.Data;
using System.Collections.Generic;
using System.Data.SqlClient;
using KhachSan.Models;

namespace KhachSan.Repositories
{
    public class NhanVienRepository
    {
        private DatabaseConnection _connection;

        public NhanVienRepository(DatabaseConnection connection)
        {
            _connection = connection;
        }

        public List<NhanVien> GetAll()
        {
            List<NhanVien> nhanViens = new List<NhanVien>();
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT MaNhanVien, HoTen, Chucvu, SDT, Email, LuongCoBan, NgayVaoLam, TrangThai, NgayTao, NgayCapNhat FROM NHANVIEN ORDER BY NgayVaoLam DESC",
                    conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    nhanViens.Add(MapToNhanVien(reader));
                }
            }
            return nhanViens;
        }

        public NhanVien GetById(int maNhanVien)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT MaNhanVien, HoTen, Chucvu, SDT, Email, LuongCoBan, NgayVaoLam, TrangThai, NgayTao, NgayCapNhat FROM NHANVIEN WHERE MaNhanVien = @MaNhanVien",
                    conn);
                cmd.Parameters.AddWithValue("@MaNhanVien", maNhanVien);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return MapToNhanVien(reader);
                }
            }
            return null;
        }

        public List<NhanVien> GetByChucVu(string chucVu)
        {
            List<NhanVien> nhanViens = new List<NhanVien>();
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT MaNhanVien, HoTen, Chucvu, SDT, Email, LuongCoBan, NgayVaoLam, TrangThai, NgayTao, NgayCapNhat FROM NHANVIEN WHERE Chucvu = @Chucvu AND TrangThai = 'Đang làm'",
                    conn);
                cmd.Parameters.AddWithValue("@Chucvu", chucVu);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    nhanViens.Add(MapToNhanVien(reader));
                }
            }
            return nhanViens;
        }

        public bool Add(NhanVien nhanVien)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO NHANVIEN (HoTen, Chucvu, SDT, Email, LuongCoBan, NgayVaoLam, TrangThai, NgayTao) " +
                    "VALUES (@HoTen, @Chucvu, @SDT, @Email, @LuongCoBan, @NgayVaoLam, @TrangThai, @NgayTao)",
                    conn);
                
                cmd.Parameters.AddWithValue("@HoTen", nhanVien.HoTen ?? "");
                cmd.Parameters.AddWithValue("@Chucvu", nhanVien.Chucvu ?? "");
                cmd.Parameters.AddWithValue("@SDT", nhanVien.SDT ?? "");
                cmd.Parameters.AddWithValue("@Email", nhanVien.Email ?? "");
                cmd.Parameters.AddWithValue("@LuongCoBan", nhanVien.LuongCoBan);
                cmd.Parameters.AddWithValue("@NgayVaoLam", nhanVien.NgayVaoLam);
                cmd.Parameters.AddWithValue("@TrangThai", nhanVien.TrangThai ?? "Đang làm");
                cmd.Parameters.AddWithValue("@NgayTao", DateTime.Now);

                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        public bool Update(NhanVien nhanVien)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "UPDATE NHANVIEN SET HoTen = @HoTen, Chucvu = @Chucvu, SDT = @SDT, Email = @Email, " +
                    "LuongCoBan = @LuongCoBan, TrangThai = @TrangThai, NgayCapNhat = @NgayCapNhat WHERE MaNhanVien = @MaNhanVien",
                    conn);
                
                cmd.Parameters.AddWithValue("@MaNhanVien", nhanVien.MaNhanVien);
                cmd.Parameters.AddWithValue("@HoTen", nhanVien.HoTen ?? "");
                cmd.Parameters.AddWithValue("@Chucvu", nhanVien.Chucvu ?? "");
                cmd.Parameters.AddWithValue("@SDT", nhanVien.SDT ?? "");
                cmd.Parameters.AddWithValue("@Email", nhanVien.Email ?? "");
                cmd.Parameters.AddWithValue("@LuongCoBan", nhanVien.LuongCoBan);
                cmd.Parameters.AddWithValue("@TrangThai", nhanVien.TrangThai ?? "Đang làm");
                cmd.Parameters.AddWithValue("@NgayCapNhat", DateTime.Now);

                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        public bool Delete(int maNhanVien)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "UPDATE NHANVIEN SET TrangThai = 'Nghỉ việc', NgayCapNhat = @NgayCapNhat WHERE MaNhanVien = @MaNhanVien",
                    conn);
                cmd.Parameters.AddWithValue("@MaNhanVien", maNhanVien);
                cmd.Parameters.AddWithValue("@NgayCapNhat", DateTime.Now);

                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        private NhanVien MapToNhanVien(SqlDataReader reader)
        {
            return new NhanVien
            {
                MaNhanVien = (int)reader["MaNhanVien"],
                HoTen = (string)reader["HoTen"],
                Chucvu = (string)reader["Chucvu"],
                SDT = reader["SDT"] != System.DBNull.Value ? (string)reader["SDT"] : "",
                Email = reader["Email"] != System.DBNull.Value ? (string)reader["Email"] : "",
                LuongCoBan = (decimal)reader["LuongCoBan"],
                NgayVaoLam = (DateTime)reader["NgayVaoLam"],
                TrangThai = (string)reader["TrangThai"],
                NgayTao = (DateTime)reader["NgayTao"],
                NgayCapNhat = reader["NgayCapNhat"] != System.DBNull.Value ? (DateTime?)reader["NgayCapNhat"] : null
            };
        }
    }
}

