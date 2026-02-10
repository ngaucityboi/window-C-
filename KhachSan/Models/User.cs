using System;

namespace KhachSan.Models
{
    public abstract class User
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string HoTen { get; set; }
        public string DienThoai { get; set; }
        public DateTime NgayTao { get; set; }
    }

    public class AdminTK : User
    {
        public int MaAdmin { get; set; }
    }

    public class LeTanTK : User
    {
        public int MaLeTan { get; set; }
    }

    public class KiemPhongTK : User
    {
        public int MaKiemPhong { get; set; }
    }
}
