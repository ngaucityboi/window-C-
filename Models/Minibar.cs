using System;
using System.Collections.Generic;

namespace KhachSan.Models
{
    public class Minibar
    {
        public int MaMinibar { get; set; }
        public int MaPhong { get; set; }
        public string TenMinibar { get; set; }
        public DateTime NgayTao { get; set; }
        public DateTime? NgayCapNhat { get; set; }

        public virtual Phong Phong { get; set; }
        public virtual ICollection<ChiTietMinibar> DanhSachChiTietMinibar { get; set; } = new List<ChiTietMinibar>();
    }
}
