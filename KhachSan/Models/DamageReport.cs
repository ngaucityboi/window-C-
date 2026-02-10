using System;

namespace KhachSan.Models
{
    public class DamageReport
    {
        public int MaBaoCaoHuHong { get; set; }
        public int MaPhong { get; set; }
        public int MaNhanPhong { get; set; }
        public string NoiDungHuHong { get; set; }
        public string MucDo { get; set; } // Nhẹ (Light), Trung bình (Medium), Nặng (Severe)
        public decimal ChiPhiSuaChua { get; set; }
        public DateTime NgayBaoCao { get; set; }
        public int MaNhanVienBaoCao { get; set; }
        public string TrangThai { get; set; } // Chưa sửa, Đang sửa, Đã sửa
        public DateTime? NgayCapNhat { get; set; }

        public virtual Phong Phong { get; set; }
        public virtual NhanPhong NhanPhong { get; set; }
        public virtual NhanVien NhanVienBaoCao { get; set; }
    }
}
