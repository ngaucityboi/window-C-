using System;
using System.Collections.Generic;

namespace KhachSan.Models
{
    public class NhanPhong
    {
        public int MaNhanPhong { get; set; }
        public int MaPhong { get; set; }
        public int MaKH { get; set; }
        public DateTime NgayGioNhan { get; set; }
        public DateTime NgayGioDuKienTra { get; set; }
        public string LoaiNhanPhong { get; set; }
        public string LoaiThue { get; set; } // Theo giờ, theo ngày, theo đêm
        public int? SoGio { get; set; }
        public int? SoDem { get; set; }
        public int? MaDatPhong { get; set; }

        public virtual Phong Phong { get; set; }
        public virtual KhachHang KhachHang { get; set; }
        public virtual DatPhong DatPhong { get; set; }
        public virtual ICollection<TraPhong> DanhSachTraPhong { get; set; } = new List<TraPhong>();
    }
}
