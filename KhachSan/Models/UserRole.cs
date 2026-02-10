using System;

namespace KhachSan.Models
{
    public class UserRole
    {
        public int MaUserRole { get; set; }
        public int MaUser { get; set; }
        public string LoaiUser { get; set; } // Admin, LeTan, KiemPhong
        public int MaRole { get; set; }
        public DateTime NgayGan { get; set; }

        public virtual Role Role { get; set; }
    }
}
