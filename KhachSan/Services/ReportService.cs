using System;
using System.Collections.Generic;
using System.Linq;
using KhachSan.Models;
using KhachSan.Data;
using KhachSan.Repositories;

namespace KhachSan.Services
{
    public class ReportService
    {
        private TraPhongRepository _traPhongRepository;
        private HoaDonRepository _hoaDonRepository;
        private NhanVienRepository _nhanVienRepository;
        private LichSuRepository _lichSuRepository;

        public ReportService(DatabaseConnection connection)
        {
            _traPhongRepository = new TraPhongRepository(connection);
            _hoaDonRepository = new HoaDonRepository(connection);
            _nhanVienRepository = new NhanVienRepository(connection);
            _lichSuRepository = new LichSuRepository(connection);
        }

        /// <summary>
        /// Lấy báo cáo doanh thu theo ngày
        /// </summary>
        public decimal GetDoanhThuTheoNgay(DateTime ngay)
        {
            List<HoaDon> hoaDons = _hoaDonRepository.GetAll();
            return hoaDons
                .Where(hd => hd.NgayLapHoaDon.Date == ngay.Date && hd.TrangThai == "Đã thanh toán")
                .Sum(hd => hd.TongThanhToan);
        }

        /// <summary>
        /// Lấy báo cáo doanh thu theo tháng
        /// </summary>
        public decimal GetDoanhThuTheoThang(int thang, int nam)
        {
            List<HoaDon> hoaDons = _hoaDonRepository.GetAll();
            return hoaDons
                .Where(hd => hd.NgayLapHoaDon.Month == thang && hd.NgayLapHoaDon.Year == nam && hd.TrangThai == "Đã thanh toán")
                .Sum(hd => hd.TongThanhToan);
        }

        /// <summary>
        /// Lấy báo cáo doanh thu trong khoảng thời gian
        /// </summary>
        public decimal GetDoanhThuTheoNgayRange(DateTime fromDate, DateTime toDate)
        {
            List<HoaDon> hoaDons = _hoaDonRepository.GetAll();
            return hoaDons
                .Where(hd => hd.NgayLapHoaDon.Date >= fromDate.Date && hd.NgayLapHoaDon.Date <= toDate.Date && hd.TrangThai == "Đã thanh toán")
                .Sum(hd => hd.TongThanhToan);
        }

        /// <summary>
        /// Lấy danh sách chi tiết hóa đơn đã thanh toán trong khoảng thời gian
        /// </summary>
        public List<HoaDon> GetHoaDonTheoNgayRange(DateTime fromDate, DateTime toDate)
        {
            List<HoaDon> hoaDons = _hoaDonRepository.GetAll();
            return hoaDons
                .Where(hd => hd.NgayLapHoaDon.Date >= fromDate.Date && hd.NgayLapHoaDon.Date <= toDate.Date && hd.TrangThai == "Đã thanh toán")
                .OrderByDescending(hd => hd.NgayLapHoaDon)
                .ToList();
        }

        /// <summary>
        /// Lấy báo cáo số lượng phòng được cho thuê
        /// </summary>
        public int GetSoLuongPhongChoThue(DateTime fromDate, DateTime toDate)
        {
            List<TraPhong> traPhongs = _traPhongRepository.GetAll();
            return traPhongs
                .Count(tp => tp.NgayGioTra.Date >= fromDate.Date && tp.NgayGioTra.Date <= toDate.Date);
        }

        /// <summary>
        /// Lấy báo cáo doanh thu trung bình mỗi phòng
        /// </summary>
        public decimal GetDoanhThuTrungBinh(DateTime fromDate, DateTime toDate)
        {
            int soPhongChoThue = GetSoLuongPhongChoThue(fromDate, toDate);
            decimal tongDoanhThu = GetDoanhThuTheoNgayRange(fromDate, toDate);

            if (soPhongChoThue == 0)
                return 0;

            return tongDoanhThu / soPhongChoThue;
        }

        /// <summary>
        /// Lấy báo cáo hóa đơn chưa thanh toán
        /// </summary>
        public List<HoaDon> GetHoaDonChuaThanhToan()
        {
            List<HoaDon> hoaDons = _hoaDonRepository.GetAll();
            return hoaDons
                .Where(hd => hd.TrangThai != "Đã thanh toán")
                .OrderByDescending(hd => hd.NgayLapHoaDon)
                .ToList();
        }

        /// <summary>
        /// Lấy tổng tiền chưa thu được
        /// </summary>
        public decimal GetTongTienChuaThu()
        {
            return GetHoaDonChuaThanhToan().Sum(hd => hd.SoTienCanThanhToan);
        }

        /// <summary>
        /// Lấy báo cáo nhân viên
        /// </summary>
        public List<NhanVien> GetBaoCaoNhanVien()
        {
            return _nhanVienRepository.GetAll();
        }

        /// <summary>
        /// Lấy báo cáo lịch sử giao dịch
        /// </summary>
        public List<LichSu> GetBaoCaoLichSu(DateTime fromDate, DateTime toDate)
        {
            List<LichSu> lichSus = _lichSuRepository.GetAll();
            return lichSus
                .Where(ls => ls.ThoiGian.Date >= fromDate.Date && ls.ThoiGian.Date <= toDate.Date)
                .OrderByDescending(ls => ls.ThoiGian)
                .ToList();
        }
    }
}
