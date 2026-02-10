using System;

namespace KhachSan.Models
{
    public class RoomCleaningConfirmation
    {
        public int MaXacNhanDonPhong { get; set; }
        public int MaPhong { get; set; }
        public int MaNhanPhong { get; set; }
        public int MaNhanVien { get; set; } // Nhân viên kiểm phòng
        public DateTime NgayGioDonPhong { get; set; }
        public string TrangThaiSachSe { get; set; } // Sạch sẽ (Clean), Có vấn đề (Issue), Cần dọn lại (Needs Cleaning)
        public string GhiChu { get; set; }
        public DateTime NgayXacNhan { get; set; }
        public DateTime? NgayCapNhat { get; set; }

        public virtual Phong Phong { get; set; }
        public virtual NhanPhong NhanPhong { get; set; }
        public virtual NhanVien NhanVien { get; set; }
    }
}
