using System;
using System.Collections.Generic;
using System.Linq;
using KhachSan.Models;
using KhachSan.Repositories;
using KhachSan.Data;

namespace KhachSan.Services
{
    public class HoaDonService
    {
        private HoaDonRepository _repository;
        private TraPhongRepository _traPhongRepository;
        private NhanPhongRepository _nhanPhongRepository;
        private KhachHangRepository _khachHangRepository;
        private PhongRepository _phongRepository;
        private ChiTietMinibarRepository _chiTietMinibarRepository;
        private DamageReportRepository _damageReportRepository;
        private MinibarRepository _minibarRepository;

        public HoaDonService(DatabaseConnection connection)
        {
            _repository = new HoaDonRepository(connection);
            _traPhongRepository = new TraPhongRepository(connection);
            _nhanPhongRepository = new NhanPhongRepository(connection);
            _khachHangRepository = new KhachHangRepository(connection);
            _phongRepository = new PhongRepository(connection);
            _chiTietMinibarRepository = new ChiTietMinibarRepository(connection);
            _damageReportRepository = new DamageReportRepository(connection);
            _minibarRepository = new MinibarRepository(connection);
        }

        /// <summary>
        /// Lấy danh sách tất cả hóa đơn
        /// </summary>
        public List<HoaDon> GetAllHoaDon()
        {
            return _repository.GetAll();
        }

        /// <summary>
        /// Lấy hóa đơn theo ID
        /// </summary>
        public HoaDon GetHoaDonById(int maHoaDon)
        {
            return _repository.GetById(maHoaDon);
        }

        /// <summary>
        /// Lấy hóa đơn theo mã trả phòng
        /// </summary>
        public HoaDon GetHoaDonByMaTraPhong(int maTraPhong)
        {
            return _repository.GetByMaTraPhong(maTraPhong);
        }

        /// <summary>
        /// Lấy danh sách hóa đơn theo khách hàng
        /// </summary>
        public List<HoaDon> GetHoaDonByKhachHang(int maKH)
        {
            return _repository.GetByMaKH(maKH);
        }

        /// <summary>
        /// Tạo hóa đơn từ thông tin trả phòng
        /// </summary>
        public HoaDon TaoHoaDon(int maTraPhong)
        {
            TraPhong traPhong = _traPhongRepository.GetById(maTraPhong);
            if (traPhong == null)
                throw new ArgumentException("Trả phòng không tồn tại");

            NhanPhong nhanPhong = _nhanPhongRepository.GetById(traPhong.MaNhanPhong);
            if (nhanPhong == null)
                throw new ArgumentException("Nhân phòng không tồn tại");

            KhachHang khachHang = _khachHangRepository.GetById(nhanPhong.MaKH);
            if (khachHang == null)
                throw new ArgumentException("Khách hàng không tồn tại");

            Phong phong = _phongRepository.GetById(nhanPhong.MaPhong);
            if (phong == null)
                throw new ArgumentException("Phòng không tồn tại");

            // Tính tổng minibar
            decimal tongMinibar = _chiTietMinibarRepository.GetByMaNhanPhong(traPhong.MaNhanPhong).Sum(ct => ct.ThanhTien);

            // Tính chi phí hư hỏng
            decimal chiPhiHuHong = _damageReportRepository.GetByMaPhong(nhanPhong.MaPhong)
                .Where(r => r.TrangThai == "Đã sửa")
                .Sum(r => r.ChiPhiSuaChua);

            // Tính tổng tiền
            decimal tongThanhToan = traPhong.TienPhong + traPhong.TongPhuPhi + (traPhong.TienPhuPhiQuaHan ?? 0) + tongMinibar + chiPhiHuHong;
            decimal soTienCanThanhToan = tongThanhToan > 0 ? tongThanhToan : 0;

            HoaDon hoaDon = new HoaDon
            {
                MaTraPhong = maTraPhong,
                MaKH = nhanPhong.MaKH,
                NgayLapHoaDon = DateTime.Now,
                TenKhachHang = khachHang.TenKH,
                DiaChiKhachHang = "",
                SDTKhachHang = khachHang.SDT,
                MaPhong = nhanPhong.MaPhong,
                SoPhong = phong.SoPhong,
                NgayNhan = nhanPhong.NgayGioNhan,
                NgayTra = traPhong.NgayGioTra,
                LoaiThue = nhanPhong.LoaiThue,
                TienPhong = traPhong.TienPhong,
                TongPhuPhi = traPhong.TongPhuPhi,
                TongMinibar = tongMinibar,
                ChiPhiHuHong = chiPhiHuHong,
                TienCocDaTru = 0,
                TongThanhToan = tongThanhToan,
                SoTienCanThanhToan = soTienCanThanhToan,
                TrangThai = "Chưa thanh toán",
                NgayCanTraTienQuaHan = DateTime.Now.AddDays(7)
            };

            return hoaDon;
        }

        /// <summary>
        /// Lưu hóa đơn vào database
        /// </summary>
        public bool SaveHoaDon(HoaDon hoaDon)
        {
            // Kiểm tra hóa đơn cho trả phòng này đã tồn tại chưa
            HoaDon existing = _repository.GetByMaTraPhong(hoaDon.MaTraPhong);
            if (existing != null)
                throw new ArgumentException("Hóa đơn cho trả phòng này đã được tạo");

            return _repository.Add(hoaDon);
        }

        /// <summary>
        /// Cập nhật hóa đơn (thanh toán, etc.)
        /// </summary>
        public bool UpdateHoaDon(HoaDon hoaDon)
        {
            HoaDon existing = _repository.GetById(hoaDon.MaHoaDon);
            if (existing == null)
                throw new ArgumentException("Hóa đơn không tồn tại");

            return _repository.Update(hoaDon);
        }

        /// <summary>
        /// Xác nhận thanh toán hóa đơn
        /// </summary>
        public bool MarkAsPaid(int maHoaDon)
        {
            HoaDon hoaDon = _repository.GetById(maHoaDon);
            if (hoaDon == null)
                throw new ArgumentException("Hóa đơn không tồn tại");

            hoaDon.TrangThai = "Đã thanh toán";
            return _repository.Update(hoaDon);
        }

        /// <summary>
        /// Lấy danh sách hóa đơn chưa thanh toán
        /// </summary>
        public List<HoaDon> GetUnpaidInvoices()
        {
            List<HoaDon> allHoaDons = _repository.GetAll();
            return allHoaDons.FindAll(hd => hd.TrangThai != "Đã thanh toán");
        }

        /// <summary>
        /// Xóa hóa đơn
        /// </summary>
        public bool DeleteHoaDon(int maHoaDon)
        {
            HoaDon existing = _repository.GetById(maHoaDon);
            if (existing == null)
                throw new ArgumentException("Hóa đơn không tồn tại");

            return _repository.Delete(maHoaDon);
        }
    }
}
