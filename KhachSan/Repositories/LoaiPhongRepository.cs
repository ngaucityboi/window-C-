using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using KhachSan.Models;
using KhachSan.Data;

namespace KhachSan.Repositories
{
    public class LoaiPhongRepository
    {
        private DatabaseConnection _connection;

        public LoaiPhongRepository(DatabaseConnection connection)
        {
            _connection = connection;
        }

        public List<LoaiPhong> GetAll()
        {
            List<LoaiPhong> loaiPhongs = new List<LoaiPhong>();
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT MaLoai, TenLoai, GiaGio, GiaNgay, GiaDem, MucPhuPhiQuaGio, MoTa FROM LOAIPHONG",
                    conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    loaiPhongs.Add(new LoaiPhong
                    {
                        MaLoai = (int)reader["MaLoai"],
                        TenLoai = (string)reader["TenLoai"],
                        GiaGio = (decimal)reader["GiaGio"],
                        GiaNgay = (decimal)reader["GiaNgay"],
                        GiaDem = (decimal)reader["GiaDem"],
                        MucPhuPhiQuaGio = (decimal)reader["MucPhuPhiQuaGio"],
                        MoTa = reader["MoTa"] != DBNull.Value ? (string)reader["MoTa"] : ""
                    });
                }
            }
            return loaiPhongs;
        }

        public LoaiPhong GetById(int maLoai)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT MaLoai, TenLoai, GiaGio, GiaNgay, GiaDem, MucPhuPhiQuaGio, MoTa FROM LOAIPHONG WHERE MaLoai = @MaLoai",
                    conn);
                cmd.Parameters.AddWithValue("@MaLoai", maLoai);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new LoaiPhong
                    {
                        MaLoai = (int)reader["MaLoai"],
                        TenLoai = (string)reader["TenLoai"],
                        GiaGio = (decimal)reader["GiaGio"],
                        GiaNgay = (decimal)reader["GiaNgay"],
                        GiaDem = (decimal)reader["GiaDem"],
                        MucPhuPhiQuaGio = (decimal)reader["MucPhuPhiQuaGio"],
                        MoTa = reader["MoTa"] != DBNull.Value ? (string)reader["MoTa"] : ""
                    };
                }
            }
            return null;
        }

        public bool Add(LoaiPhong loaiPhong)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO LOAIPHONG (TenLoai, GiaGio, GiaNgay, GiaDem, MucPhuPhiQuaGio, MoTa) " +
                    "VALUES (@TenLoai, @GiaGio, @GiaNgay, @GiaDem, @MucPhuPhiQuaGio, @MoTa)",
                    conn);
                cmd.Parameters.AddWithValue("@TenLoai", loaiPhong.TenLoai);
                cmd.Parameters.AddWithValue("@GiaGio", loaiPhong.GiaGio);
                cmd.Parameters.AddWithValue("@GiaNgay", loaiPhong.GiaNgay);
                cmd.Parameters.AddWithValue("@GiaDem", loaiPhong.GiaDem);
                cmd.Parameters.AddWithValue("@MucPhuPhiQuaGio", loaiPhong.MucPhuPhiQuaGio);
                cmd.Parameters.AddWithValue("@MoTa", loaiPhong.MoTa ?? "");
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Update(LoaiPhong loaiPhong)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "UPDATE LOAIPHONG SET TenLoai = @TenLoai, GiaGio = @GiaGio, GiaNgay = @GiaNgay, " +
                    "GiaDem = @GiaDem, MucPhuPhiQuaGio = @MucPhuPhiQuaGio, MoTa = @MoTa WHERE MaLoai = @MaLoai",
                    conn);
                cmd.Parameters.AddWithValue("@TenLoai", loaiPhong.TenLoai);
                cmd.Parameters.AddWithValue("@GiaGio", loaiPhong.GiaGio);
                cmd.Parameters.AddWithValue("@GiaNgay", loaiPhong.GiaNgay);
                cmd.Parameters.AddWithValue("@GiaDem", loaiPhong.GiaDem);
                cmd.Parameters.AddWithValue("@MucPhuPhiQuaGio", loaiPhong.MucPhuPhiQuaGio);
                cmd.Parameters.AddWithValue("@MoTa", loaiPhong.MoTa ?? "");
                cmd.Parameters.AddWithValue("@MaLoai", loaiPhong.MaLoai);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(int maLoai)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM LOAIPHONG WHERE MaLoai = @MaLoai", conn);
                cmd.Parameters.AddWithValue("@MaLoai", maLoai);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
