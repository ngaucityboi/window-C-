using System;

namespace KhachSan.Models
{
    public class ChiTietPhuPhi
    {
        public int MaCTPP { get; set; }
        public int MaTraPhong { get; set; }
        public int MaPhuPhi { get; set; }
        public int SoLuong { get; set; }
        public decimal ThanhTien { get; set; }
        public DateTime NgayGioTao { get; set; }

        public virtual TraPhong TraPhong { get; set; }
        public virtual PhuPhi PhuPhi { get; set; }
    }
}
