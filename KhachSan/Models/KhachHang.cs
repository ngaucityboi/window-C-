using System;
using System.Collections.Generic;

namespace KhachSan.Models
{
    public class KhachHang
    {
        public int MaKH { get; set; }
        public string TenKH { get; set; }
        public string SDT { get; set; }

        public virtual ICollection<DatPhong> DanhSachDatPhong { get; set; } = new List<DatPhong>();
        public virtual ICollection<NhanPhong> DanhSachNhanPhong { get; set; } = new List<NhanPhong>();
        public virtual ICollection<LichSu> DanhSachLichSu { get; set; } = new List<LichSu>();
    }
}
