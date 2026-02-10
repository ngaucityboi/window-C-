using System;
using System.Collections.Generic;

namespace KhachSan.Models
{
    public class DatPhong
    {
        public int MaDatPhong { get; set; }
        public int MaKH { get; set; }
        public int MaPhong { get; set; }
        public DateTime NgayDen { get; set; }
        public TimeSpan GioDen { get; set; }
        public DateTime NgayDi { get; set; }
        public TimeSpan GioDi { get; set; }
        public string LoaiThue { get; set; } // Theo giờ, theo ngày, theo đêm
        public int? SoGioDat { get; set; }
        public int? SoDemDat { get; set; }
        public decimal TienCoc { get; set; }
        public string TrangThaiDat { get; set; } // Đã đặt, Đã hủy, Đã nhận phòng
        public string LoaiDat { get; set; }
        public DateTime NgayGioTao { get; set; }

        public virtual KhachHang KhachHang { get; set; }
        public virtual Phong Phong { get; set; }
        public virtual ICollection<NhanPhong> DanhSachNhanPhong { get; set; } = new List<NhanPhong>();
    }
}
