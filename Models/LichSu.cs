using System;

namespace KhachSan.Models
{
    public class LichSu
    {
        public int MaLS { get; set; }
        public string LoaiGiaoDich { get; set; }
        public string NoiDung { get; set; }
        public DateTime ThoiGian { get; set; }
        public int? MaPhong { get; set; }
        public int? MaKH { get; set; }

        public virtual Phong Phong { get; set; }
        public virtual KhachHang KhachHang { get; set; }
    }
}
