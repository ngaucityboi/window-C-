using System;

namespace KhachSan.Models
{
    public class ChiTietMinibar
    {
        public int MaChiTietMinibar { get; set; }
        public int MaMinibar { get; set; }
        public int MaNhanPhong { get; set; }
        public string TenHangHoa { get; set; } // Tên đồ uống/ăn
        public int SoLuong { get; set; }
        public decimal Gia { get; set; }
        public decimal ThanhTien { get; set; }
        public DateTime NgayLapBan { get; set; } // Ngày tính tiền minibar
        public DateTime NgayTao { get; set; }

        public virtual Minibar Minibar { get; set; }
        public virtual NhanPhong NhanPhong { get; set; }
    }
}
