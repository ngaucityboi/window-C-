using System;
using KhachSan.Data;
using System.Collections.Generic;
using System.Data.SqlClient;
using KhachSan.Models;

namespace KhachSan.Repositories
{
    public class RoomCleaningConfirmationRepository
    {
        private DatabaseConnection _connection;

        public RoomCleaningConfirmationRepository(DatabaseConnection connection)
        {
            _connection = connection;
        }

        public List<RoomCleaningConfirmation> GetAll()
        {
            List<RoomCleaningConfirmation> confirmations = new List<RoomCleaningConfirmation>();
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT MaXacNhanDonPhong, MaPhong, MaNhanPhong, MaNhanVien, NgayGioDonPhong, TrangThaiSachSe, GhiChu, NgayXacNhan, NgayCapNhat FROM XACNHANDONPHONG",
                    conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    confirmations.Add(MapToRoomCleaningConfirmation(reader));
                }
            }
            return confirmations;
        }

        public RoomCleaningConfirmation GetById(int maXacNhanDonPhong)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT MaXacNhanDonPhong, MaPhong, MaNhanPhong, MaNhanVien, NgayGioDonPhong, TrangThaiSachSe, GhiChu, NgayXacNhan, NgayCapNhat FROM XACNHANDONPHONG WHERE MaXacNhanDonPhong = @MaXacNhanDonPhong",
                    conn);
                cmd.Parameters.AddWithValue("@MaXacNhanDonPhong", maXacNhanDonPhong);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return MapToRoomCleaningConfirmation(reader);
                }
            }
            return null;
        }

        public List<RoomCleaningConfirmation> GetByMaPhong(int maPhong)
        {
            List<RoomCleaningConfirmation> confirmations = new List<RoomCleaningConfirmation>();
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT MaXacNhanDonPhong, MaPhong, MaNhanPhong, MaNhanVien, NgayGioDonPhong, TrangThaiSachSe, GhiChu, NgayXacNhan, NgayCapNhat FROM XACNHANDONPHONG WHERE MaPhong = @MaPhong ORDER BY NgayXacNhan DESC",
                    conn);
                cmd.Parameters.AddWithValue("@MaPhong", maPhong);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    confirmations.Add(MapToRoomCleaningConfirmation(reader));
                }
            }
            return confirmations;
        }

        public bool Add(RoomCleaningConfirmation confirmation)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO XACNHANDONPHONG (MaPhong, MaNhanPhong, MaNhanVien, NgayGioDonPhong, TrangThaiSachSe, GhiChu, NgayXacNhan) " +
                    "VALUES (@MaPhong, @MaNhanPhong, @MaNhanVien, @NgayGioDonPhong, @TrangThaiSachSe, @GhiChu, @NgayXacNhan)",
                    conn);
                
                cmd.Parameters.AddWithValue("@MaPhong", confirmation.MaPhong);
                cmd.Parameters.AddWithValue("@MaNhanPhong", confirmation.MaNhanPhong);
                cmd.Parameters.AddWithValue("@MaNhanVien", confirmation.MaNhanVien);
                cmd.Parameters.AddWithValue("@NgayGioDonPhong", confirmation.NgayGioDonPhong);
                cmd.Parameters.AddWithValue("@TrangThaiSachSe", confirmation.TrangThaiSachSe ?? "");
                cmd.Parameters.AddWithValue("@GhiChu", confirmation.GhiChu ?? "");
                cmd.Parameters.AddWithValue("@NgayXacNhan", DateTime.Now);

                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        public bool Update(RoomCleaningConfirmation confirmation)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "UPDATE XACNHANDONPHONG SET TrangThaiSachSe = @TrangThaiSachSe, GhiChu = @GhiChu, NgayCapNhat = @NgayCapNhat WHERE MaXacNhanDonPhong = @MaXacNhanDonPhong",
                    conn);
                
                cmd.Parameters.AddWithValue("@MaXacNhanDonPhong", confirmation.MaXacNhanDonPhong);
                cmd.Parameters.AddWithValue("@TrangThaiSachSe", confirmation.TrangThaiSachSe ?? "");
                cmd.Parameters.AddWithValue("@GhiChu", confirmation.GhiChu ?? "");
                cmd.Parameters.AddWithValue("@NgayCapNhat", DateTime.Now);

                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        public bool Delete(int maXacNhanDonPhong)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM XACNHANDONPHONG WHERE MaXacNhanDonPhong = @MaXacNhanDonPhong", conn);
                cmd.Parameters.AddWithValue("@MaXacNhanDonPhong", maXacNhanDonPhong);

                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        private RoomCleaningConfirmation MapToRoomCleaningConfirmation(SqlDataReader reader)
        {
            return new RoomCleaningConfirmation
            {
                MaXacNhanDonPhong = (int)reader["MaXacNhanDonPhong"],
                MaPhong = (int)reader["MaPhong"],
                MaNhanPhong = (int)reader["MaNhanPhong"],
                MaNhanVien = (int)reader["MaNhanVien"],
                NgayGioDonPhong = (DateTime)reader["NgayGioDonPhong"],
                TrangThaiSachSe = (string)reader["TrangThaiSachSe"],
                GhiChu = reader["GhiChu"] != System.DBNull.Value ? (string)reader["GhiChu"] : "",
                NgayXacNhan = (DateTime)reader["NgayXacNhan"],
                NgayCapNhat = reader["NgayCapNhat"] != System.DBNull.Value ? (DateTime?)reader["NgayCapNhat"] : null
            };
        }
    }
}

