using System;
using System.Collections.Generic;

namespace KhachSan.Models
{
    public class TraPhong
    {
        public int MaTraPhong { get; set; }
        public int MaNhanPhong { get; set; }
        public DateTime NgayGioTra { get; set; }
        public DateTime NgayGioInHoaDon { get; set; }
        public int SoDem { get; set; }
        public decimal TienPhong { get; set; }
        public decimal TongPhuPhi { get; set; }
        public decimal TienCocDaTru { get; set; }
        public int? SoGioQuaHan { get; set; }
        public decimal? TienPhuPhiQuaHan { get; set; }
        public decimal TongThanhToan { get; set; }

        public virtual NhanPhong NhanPhong { get; set; }
        public virtual ICollection<ChiTietPhuPhi> DanhSachChiTietPhuPhi { get; set; } = new List<ChiTietPhuPhi>();
    }
}
