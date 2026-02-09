using System;
using System.Collections.Generic;

namespace KhachSan.Models
{
    public class Phong
    {
        public int MaPhong { get; set; }
        public string SoPhong { get; set; }
        public int MaLoai { get; set; }
        public string TrangThai { get; set; } // Trống, Đang sử dụng, Bảo trì

        public virtual LoaiPhong LoaiPhong { get; set; }
        public virtual ICollection<DatPhong> DanhSachDatPhong { get; set; } = new List<DatPhong>();
        public virtual ICollection<NhanPhong> DanhSachNhanPhong { get; set; } = new List<NhanPhong>();
        public virtual ICollection<LichSu> DanhSachLichSu { get; set; } = new List<LichSu>();
    }
}
