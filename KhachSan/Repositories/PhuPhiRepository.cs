using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using KhachSan.Models;
using KhachSan.Data;

namespace KhachSan.Repositories
{
    public class PhuPhiRepository
    {
        private DatabaseConnection _connection;

        public PhuPhiRepository(DatabaseConnection connection)
        {
            _connection = connection;
        }

        public List<PhuPhi> GetAll()
        {
            List<PhuPhi> phuPhis = new List<PhuPhi>();
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT MaPhuPhi, TenPhuPhi, DonGia FROM PHUPHI",
                    conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    phuPhis.Add(new PhuPhi
                    {
                        MaPhuPhi = (int)reader["MaPhuPhi"],
                        TenPhuPhi = (string)reader["TenPhuPhi"],
                        DonGia = (decimal)reader["DonGia"]
                    });
                }
            }
            return phuPhis;
        }

        public PhuPhi GetById(int maPhuPhi)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT MaPhuPhi, TenPhuPhi, DonGia FROM PHUPHI WHERE MaPhuPhi = @MaPhuPhi",
                    conn);
                cmd.Parameters.AddWithValue("@MaPhuPhi", maPhuPhi);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new PhuPhi
                    {
                        MaPhuPhi = (int)reader["MaPhuPhi"],
                        TenPhuPhi = (string)reader["TenPhuPhi"],
                        DonGia = (decimal)reader["DonGia"]
                    };
                }
            }
            return null;
        }

        public bool Add(PhuPhi phuPhi)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO PHUPHI (TenPhuPhi, DonGia) VALUES (@TenPhuPhi, @DonGia)",
                    conn);
                cmd.Parameters.AddWithValue("@TenPhuPhi", phuPhi.TenPhuPhi);
                cmd.Parameters.AddWithValue("@DonGia", phuPhi.DonGia);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Update(PhuPhi phuPhi)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "UPDATE PHUPHI SET TenPhuPhi = @TenPhuPhi, DonGia = @DonGia WHERE MaPhuPhi = @MaPhuPhi",
                    conn);
                cmd.Parameters.AddWithValue("@TenPhuPhi", phuPhi.TenPhuPhi);
                cmd.Parameters.AddWithValue("@DonGia", phuPhi.DonGia);
                cmd.Parameters.AddWithValue("@MaPhuPhi", phuPhi.MaPhuPhi);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(int maPhuPhi)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM PHUPHI WHERE MaPhuPhi = @MaPhuPhi", conn);
                cmd.Parameters.AddWithValue("@MaPhuPhi", maPhuPhi);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
