using System;

namespace KhachSan.Models
{
    public class NhanVien
    {
        public int MaNhanVien { get; set; }
        public string HoTen { get; set; }
        public string Chucvu { get; set; } // Lễ tân, Kiểm phòng, Cleaning staff, etc.
        public string SDT { get; set; }
        public string Email { get; set; }
        public decimal LuongCoBan { get; set; }
        public DateTime NgayVaoLam { get; set; }
        public string TrangThai { get; set; } // Đang làm, Nghỉ việc, Tạm dừng
        public DateTime NgayTao { get; set; }
        public DateTime? NgayCapNhat { get; set; }
    }
}
