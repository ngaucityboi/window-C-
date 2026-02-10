using System;
using System.Collections.Generic;

namespace KhachSan.Models
{
    public class LoaiPhong
    {
        public int MaLoai { get; set; }
        public string TenLoai { get; set; }
        public decimal GiaGio { get; set; }
        public decimal GiaNgay { get; set; }
        public decimal GiaDem { get; set; }
        public decimal MucPhuPhiQuaGio { get; set; }
        public string MoTa { get; set; }

        public virtual ICollection<Phong> DanhSachPhong { get; set; } = new List<Phong>();
    }
}
