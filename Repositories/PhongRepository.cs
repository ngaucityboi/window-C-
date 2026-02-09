using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using KhachSan.Models;
using KhachSan.Data;

namespace KhachSan.Repositories
{
    public class PhongRepository
    {
        private DatabaseConnection _connection;

        public PhongRepository(DatabaseConnection connection)
        {
            _connection = connection;
        }

        public List<Phong> GetAll()
        {
            List<Phong> phongs = new List<Phong>();
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT MaPhong, SoPhong, MaLoai, TrangThai FROM PHONG",
                    conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    phongs.Add(new Phong
                    {
                        MaPhong = (int)reader["MaPhong"],
                        SoPhong = (string)reader["SoPhong"],
                        MaLoai = (int)reader["MaLoai"],
                        TrangThai = (string)reader["TrangThai"]
                    });
                }
            }
            return phongs;
        }

        public Phong GetById(int maPhong)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT MaPhong, SoPhong, MaLoai, TrangThai FROM PHONG WHERE MaPhong = @MaPhong",
                    conn);
                cmd.Parameters.AddWithValue("@MaPhong", maPhong);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new Phong
                    {
                        MaPhong = (int)reader["MaPhong"],
                        SoPhong = (string)reader["SoPhong"],
                        MaLoai = (int)reader["MaLoai"],
                        TrangThai = (string)reader["TrangThai"]
                    };
                }
            }
            return null;
        }

        public List<Phong> GetByLoai(int maLoai)
        {
            List<Phong> phongs = new List<Phong>();
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT MaPhong, SoPhong, MaLoai, TrangThai FROM PHONG WHERE MaLoai = @MaLoai",
                    conn);
                cmd.Parameters.AddWithValue("@MaLoai", maLoai);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    phongs.Add(new Phong
                    {
                        MaPhong = (int)reader["MaPhong"],
                        SoPhong = (string)reader["SoPhong"],
                        MaLoai = (int)reader["MaLoai"],
                        TrangThai = (string)reader["TrangThai"]
                    });
                }
            }
            return phongs;
        }

        public List<Phong> GetByTrangThai(string trangThai)
        {
            List<Phong> phongs = new List<Phong>();
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT MaPhong, SoPhong, MaLoai, TrangThai FROM PHONG WHERE TrangThai = @TrangThai",
                    conn);
                cmd.Parameters.AddWithValue("@TrangThai", trangThai);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    phongs.Add(new Phong
                    {
                        MaPhong = (int)reader["MaPhong"],
                        SoPhong = (string)reader["SoPhong"],
                        MaLoai = (int)reader["MaLoai"],
                        TrangThai = (string)reader["TrangThai"]
                    });
                }
            }
            return phongs;
        }

        public bool Add(Phong phong)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO PHONG (SoPhong, MaLoai, TrangThai) VALUES (@SoPhong, @MaLoai, @TrangThai)",
                    conn);
                cmd.Parameters.AddWithValue("@SoPhong", phong.SoPhong);
                cmd.Parameters.AddWithValue("@MaLoai", phong.MaLoai);
                cmd.Parameters.AddWithValue("@TrangThai", phong.TrangThai);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Update(Phong phong)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "UPDATE PHONG SET SoPhong = @SoPhong, MaLoai = @MaLoai, TrangThai = @TrangThai WHERE MaPhong = @MaPhong",
                    conn);
                cmd.Parameters.AddWithValue("@SoPhong", phong.SoPhong);
                cmd.Parameters.AddWithValue("@MaLoai", phong.MaLoai);
                cmd.Parameters.AddWithValue("@TrangThai", phong.TrangThai);
                cmd.Parameters.AddWithValue("@MaPhong", phong.MaPhong);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool UpdateTrangThai(int maPhong, string trangThai)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "UPDATE PHONG SET TrangThai = @TrangThai WHERE MaPhong = @MaPhong",
                    conn);
                cmd.Parameters.AddWithValue("@TrangThai", trangThai);
                cmd.Parameters.AddWithValue("@MaPhong", maPhong);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(int maPhong)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM PHONG WHERE MaPhong = @MaPhong", conn);
                cmd.Parameters.AddWithValue("@MaPhong", maPhong);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
