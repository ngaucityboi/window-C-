using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using KhachSan.Models;
using KhachSan.Data;

namespace KhachSan.Repositories
{
    public class KhachHangRepository
    {
        private DatabaseConnection _connection;

        public KhachHangRepository(DatabaseConnection connection)
        {
            _connection = connection;
        }

        public List<KhachHang> GetAll()
        {
            List<KhachHang> khachHangs = new List<KhachHang>();
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("SELECT MaKH, TenKH, SDT FROM KHACHHANG", conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    khachHangs.Add(new KhachHang
                    {
                        MaKH = (int)reader["MaKH"],
                        TenKH = (string)reader["TenKH"],
                        SDT = (string)reader["SDT"]
                    });
                }
            }
            return khachHangs;
        }

        public KhachHang GetById(int maKH)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("SELECT MaKH, TenKH, SDT FROM KHACHHANG WHERE MaKH = @MaKH", conn);
                cmd.Parameters.AddWithValue("@MaKH", maKH);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new KhachHang
                    {
                        MaKH = (int)reader["MaKH"],
                        TenKH = (string)reader["TenKH"],
                        SDT = (string)reader["SDT"]
                    };
                }
            }
            return null;
        }

        public bool Add(KhachHang khachHang)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO KHACHHANG (TenKH, SDT) VALUES (@TenKH, @SDT)",
                    conn);
                cmd.Parameters.AddWithValue("@TenKH", khachHang.TenKH);
                cmd.Parameters.AddWithValue("@SDT", khachHang.SDT);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Update(KhachHang khachHang)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "UPDATE KHACHHANG SET TenKH = @TenKH, SDT = @SDT WHERE MaKH = @MaKH",
                    conn);
                cmd.Parameters.AddWithValue("@TenKH", khachHang.TenKH);
                cmd.Parameters.AddWithValue("@SDT", khachHang.SDT);
                cmd.Parameters.AddWithValue("@MaKH", khachHang.MaKH);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(int maKH)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM KHACHHANG WHERE MaKH = @MaKH", conn);
                cmd.Parameters.AddWithValue("@MaKH", maKH);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
