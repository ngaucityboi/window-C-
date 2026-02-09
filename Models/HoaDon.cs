using System;
using System.Collections.Generic;

namespace KhachSan.Models
{
    public class HoaDon
    {
        public int MaHoaDon { get; set; }
        public int MaTraPhong { get; set; }
        public int MaKH { get; set; }
        public DateTime NgayLapHoaDon { get; set; }
        public string TenKhachHang { get; set; }
        public string DiaChiKhachHang { get; set; }
        public string SDTKhachHang { get; set; }
        
        // Chi tiết hóa đơn
        public int MaPhong { get; set; }
        public string SoPhong { get; set; }
        public DateTime NgayNhan { get; set; }
        public DateTime NgayTra { get; set; }
        public string LoaiThue { get; set; } // Theo giờ, Theo ngày, Theo đêm
        public decimal TienPhong { get; set; }
        public decimal TongPhuPhi { get; set; }
        public decimal TongMinibar { get; set; }
        public decimal ChiPhiHuHong { get; set; }
        public decimal TienCocDaTru { get; set; }
        public decimal TongThanhToan { get; set; }
        public decimal SoTienCanThanhToan { get; set; }
        
        // Trạng thái
        public string TrangThai { get; set; } // Chưa thanh toán, Đã thanh toán, Hủy
        public DateTime NgayCanTraTienQuaHan { get; set; }
        public DateTime NgayTao { get; set; }
        public DateTime? NgayCapNhat { get; set; }

        public virtual TraPhong TraPhong { get; set; }
        public virtual KhachHang KhachHang { get; set; }
        public virtual Phong Phong { get; set; }
    }
}
