using System;
using System.Collections.Generic;

namespace KhachSan.Models
{
    public class PhuPhi
    {
        public int MaPhuPhi { get; set; }
        public string TenPhuPhi { get; set; }
        public decimal DonGia { get; set; }

        public virtual ICollection<ChiTietPhuPhi> DanhSachChiTietPhuPhi { get; set; } = new List<ChiTietPhuPhi>();
    }
}
