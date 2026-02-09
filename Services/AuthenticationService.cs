using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using KhachSan.Models;
using KhachSan.Data;

namespace KhachSan.Services
{
    public class AuthenticationService
    {
        private DatabaseConnection _connection;
        private AuthorizationService _authorizationService;

        public AuthenticationService(DatabaseConnection connection)
        {
            _connection = connection;
            _authorizationService = new AuthorizationService(connection);
        }

        /// <summary>
        /// Đăng nhập với tài khoản Admin
        /// </summary>
        public AdminTK LoginAdmin(string username, string password)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT MaAdmin, Username, HoTen, DienThoai, NgayTao FROM ADMIN_TK WHERE Username = @Username AND Password = @Password",
                    conn);
                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@Password", password); // Nên mã hóa password trong thực tế

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new AdminTK
                    {
                        MaAdmin = (int)reader["MaAdmin"],
                        Username = (string)reader["Username"],
                        HoTen = (string)reader["HoTen"],
                        DienThoai = reader["DienThoai"] != System.DBNull.Value ? (string)reader["DienThoai"] : "",
                        NgayTao = (DateTime)reader["NgayTao"]
                    };
                }
            }
            return null;
        }

        /// <summary>
        /// Đăng nhập với tài khoản Lễ tân
        /// </summary>
        public LeTanTK LoginLeTan(string username, string password)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT MaLeTan, Username, HoTen, DienThoai, NgayTao FROM LETAN_TK WHERE Username = @Username AND Password = @Password",
                    conn);
                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@Password", password);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new LeTanTK
                    {
                        MaLeTan = (int)reader["MaLeTan"],
                        Username = (string)reader["Username"],
                        HoTen = (string)reader["HoTen"],
                        DienThoai = reader["DienThoai"] != System.DBNull.Value ? (string)reader["DienThoai"] : "",
                        NgayTao = (DateTime)reader["NgayTao"]
                    };
                }
            }
            return null;
        }

        /// <summary>
        /// Đăng nhập với tài khoản Kiểm phòng
        /// </summary>
        public KiemPhongTK LoginKiemPhong(string username, string password)
        {
            using (SqlConnection conn = _connection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT MaKiemPhong, Username, HoTen, DienThoai, NgayTao FROM KIEMPHONG_TK WHERE Username = @Username AND Password = @Password",
                    conn);
                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@Password", password);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new KiemPhongTK
                    {
                        MaKiemPhong = (int)reader["MaKiemPhong"],
                        Username = (string)reader["Username"],
                        HoTen = (string)reader["HoTen"],
                        DienThoai = reader["DienThoai"] != System.DBNull.Value ? (string)reader["DienThoai"] : "",
                        NgayTao = (DateTime)reader["NgayTao"]
                    };
                }
            }
            return null;
        }

        /// <summary>
        /// Đăng ký tài khoản Admin mới (với phân quyền)
        /// </summary>
        public bool RegisterAdmin(AdminTK admin, string password)
        {
            try
            {
                using (SqlConnection conn = _connection.GetConnection())
                {
                    SqlCommand cmd = new SqlCommand(
                        "INSERT INTO ADMIN_TK (Username, Password, HoTen, DienThoai, NgayTao) " +
                        "VALUES (@Username, @Password, @HoTen, @DienThoai, @NgayTao)",
                        conn);
                    
                    cmd.Parameters.AddWithValue("@Username", admin.Username);
                    cmd.Parameters.AddWithValue("@Password", password);
                    cmd.Parameters.AddWithValue("@HoTen", admin.HoTen ?? "");
                    cmd.Parameters.AddWithValue("@DienThoai", admin.DienThoai ?? "");
                    cmd.Parameters.AddWithValue("@NgayTao", DateTime.Now);

                    conn.Open();
                    int result = cmd.ExecuteNonQuery();
                    
                    if (result > 0)
                    {
                        // Lấy ID của admin vừa tạo
                        SqlCommand getIdCmd = new SqlCommand(
                            "SELECT MaAdmin FROM ADMIN_TK WHERE Username = @Username",
                            conn);
                        getIdCmd.Parameters.AddWithValue("@Username", admin.Username);
                        int maAdmin = (int)getIdCmd.ExecuteScalar();

                        // Gán vai trò Admin mặc định
                        _authorizationService.AssignRoleToUser(maAdmin, "Admin", 
                            _authorizationService.GetDefaultRoleForUserType("Admin"));

                        return true;
                    }
                    return false;
                }
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Đăng ký tài khoản Lễ tân mới (với phân quyền)
        /// </summary>
        public bool RegisterLeTan(LeTanTK leTan, string password)
        {
            try
            {
                using (SqlConnection conn = _connection.GetConnection())
                {
                    SqlCommand cmd = new SqlCommand(
                        "INSERT INTO LETAN_TK (Username, Password, HoTen, DienThoai, NgayTao) " +
                        "VALUES (@Username, @Password, @HoTen, @DienThoai, @NgayTao)",
                        conn);
                    
                    cmd.Parameters.AddWithValue("@Username", leTan.Username);
                    cmd.Parameters.AddWithValue("@Password", password);
                    cmd.Parameters.AddWithValue("@HoTen", leTan.HoTen ?? "");
                    cmd.Parameters.AddWithValue("@DienThoai", leTan.DienThoai ?? "");
                    cmd.Parameters.AddWithValue("@NgayTao", DateTime.Now);

                    conn.Open();
                    int result = cmd.ExecuteNonQuery();
                    
                    if (result > 0)
                    {
                        // Lấy ID của lễ tân vừa tạo
                        SqlCommand getIdCmd = new SqlCommand(
                            "SELECT MaLeTan FROM LETAN_TK WHERE Username = @Username",
                            conn);
                        getIdCmd.Parameters.AddWithValue("@Username", leTan.Username);
                        int maLeTan = (int)getIdCmd.ExecuteScalar();

                        // Gán vai trò LeTan mặc định
                        _authorizationService.AssignRoleToUser(maLeTan, "LeTan", 
                            _authorizationService.GetDefaultRoleForUserType("LeTan"));

                        return true;
                    }
                    return false;
                }
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Đăng ký tài khoản Kiểm phòng mới (với phân quyền)
        /// </summary>
        public bool RegisterKiemPhong(KiemPhongTK kiemPhong, string password)
        {
            try
            {
                using (SqlConnection conn = _connection.GetConnection())
                {
                    SqlCommand cmd = new SqlCommand(
                        "INSERT INTO KIEMPHONG_TK (Username, Password, HoTen, DienThoai, NgayTao) " +
                        "VALUES (@Username, @Password, @HoTen, @DienThoai, @NgayTao)",
                        conn);
                    
                    cmd.Parameters.AddWithValue("@Username", kiemPhong.Username);
                    cmd.Parameters.AddWithValue("@Password", password);
                    cmd.Parameters.AddWithValue("@HoTen", kiemPhong.HoTen ?? "");
                    cmd.Parameters.AddWithValue("@DienThoai", kiemPhong.DienThoai ?? "");
                    cmd.Parameters.AddWithValue("@NgayTao", DateTime.Now);

                    conn.Open();
                    int result = cmd.ExecuteNonQuery();
                    
                    if (result > 0)
                    {
                        // Lấy ID của kiểm phòng vừa tạo
                        SqlCommand getIdCmd = new SqlCommand(
                            "SELECT MaKiemPhong FROM KIEMPHONG_TK WHERE Username = @Username",
                            conn);
                        getIdCmd.Parameters.AddWithValue("@Username", kiemPhong.Username);
                        int maKiemPhong = (int)getIdCmd.ExecuteScalar();

                        // Gán vai trò KiemPhong mặc định
                        _authorizationService.AssignRoleToUser(maKiemPhong, "KiemPhong", 
                            _authorizationService.GetDefaultRoleForUserType("KiemPhong"));

                        return true;
                    }
                    return false;
                }
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Thay đổi mật khẩu
        /// </summary>
        public bool ChangePassword(string username, string oldPassword, string newPassword, string userType)
        {
            try
            {
                using (SqlConnection conn = _connection.GetConnection())
                {
                    string table = "";
                    switch (userType.ToLower())
                    {
                        case "admin":
                            table = "ADMIN_TK";
                            break;
                        case "letan":
                            table = "LETAN_TK";
                            break;
                        case "kiemphong":
                            table = "KIEMPHONG_TK";
                            break;
                        default:
                            return false;
                    }

                    // Kiểm tra mật khẩu cũ
                    SqlCommand checkCmd = new SqlCommand(
                        $"SELECT COUNT(*) FROM {table} WHERE Username = @Username AND Password = @OldPassword",
                        conn);
                    checkCmd.Parameters.AddWithValue("@Username", username);
                    checkCmd.Parameters.AddWithValue("@OldPassword", oldPassword);

                    conn.Open();
                    int count = (int)checkCmd.ExecuteScalar();
                    
                    if (count == 0)
                    {
                        return false; // Mật khẩu cũ không đúng
                    }

                    // Cập nhật mật khẩu mới
                    SqlCommand updateCmd = new SqlCommand(
                        $"UPDATE {table} SET Password = @NewPassword WHERE Username = @Username",
                        conn);
                    updateCmd.Parameters.AddWithValue("@NewPassword", newPassword);
                    updateCmd.Parameters.AddWithValue("@Username", username);

                    return updateCmd.ExecuteNonQuery() > 0;
                }
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Kiểm tra quyền hạn người dùng (sau khi đăng nhập)
        /// </summary>
        public bool HasPermission(int userId, string userType, string module, string action)
        {
            return _authorizationService.HasPermission(userId, userType, module, action);
        }

        /// <summary>
        /// Lấy danh sách quyền của người dùng
        /// </summary>
        public List<Permission> GetUserPermissions(int userId, string userType)
        {
            return _authorizationService.GetUserPermissions(userId, userType);
        }

        /// <summary>
        /// Lấy vai trò của người dùng
        /// </summary>
        public Role GetUserRole(int userId, string userType)
        {
            return _authorizationService.GetUserRole(userId, userType);
        }
    }
}
