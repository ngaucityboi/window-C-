using System;
using System.Collections.Generic;
using System.Linq;
using KhachSan.Models;
using KhachSan.Repositories;
using KhachSan.Data;

namespace KhachSan.Services
{
    public class DatPhongService
    {
        private DatPhongRepository _repository;
        private PhongRepository _phongRepository;
        private KhachHangRepository _khachHangRepository;
        private LichSuRepository _lichSuRepository;

        public DatPhongService(DatabaseConnection connection)
        {
            _repository = new DatPhongRepository(connection);
            _phongRepository = new PhongRepository(connection);
            _khachHangRepository = new KhachHangRepository(connection);
            _lichSuRepository = new LichSuRepository(connection);
        }

        /// <summary>
        /// Lấy danh sách tất cả đơn đặt phòng
        /// </summary>
        public List<DatPhong> GetAllDatPhong()
        {
            return _repository.GetAll();
        }

        /// <summary>
        /// Lấy thông tin đặt phòng theo ID
        /// </summary>
        public DatPhong GetDatPhongById(int maDatPhong)
        {
            return _repository.GetById(maDatPhong);
        }

        /// <summary>
        /// Lấy danh sách đặt phòng của khách hàng
        /// </summary>
        public List<DatPhong> GetDatPhongByKhachHang(int maKH)
        {
            return _repository.GetByKhachHang(maKH);
        }

        /// <summary>
        /// Đặt phòng mới
        /// </summary>
        public bool DatPhongMoi(DatPhong datPhong)
        {
            // Kiểm tra khách hàng tồn tại
            KhachHang kh = _khachHangRepository.GetById(datPhong.MaKH);
            if (kh == null)
            {
                throw new ArgumentException("Khách hàng không tồn tại");
            }

            // Kiểm tra phòng tồn tại
            Phong phong = _phongRepository.GetById(datPhong.MaPhong);
            if (phong == null)
            {
                throw new ArgumentException("Phòng không tồn tại");
            }

            // Kiểm tra phòng trống
            if (phong.TrangThai != "Trống")
            {
                throw new ArgumentException("Phòng không còn trống");
            }

            // Kiểm tra ngày giờ hợp lệ
            if (datPhong.NgayDen >= datPhong.NgayDi)
            {
                throw new ArgumentException("Ngày nhận phải trước ngày trả");
            }

            datPhong.TrangThaiDat = "Đã đặt";
            datPhong.NgayGioTao = DateTime.Now;

            bool result = _repository.Add(datPhong);
            if (result)
            {
                _lichSuRepository.Add(new LichSu
                {
                    LoaiGiaoDich = "Đặt phòng",
                    NoiDung = $"Khách hàng {kh.TenKH} đặt phòng {phong.SoPhong} từ {datPhong.NgayDen} đến {datPhong.NgayDi}",
                    ThoiGian = DateTime.Now,
                    MaPhong = datPhong.MaPhong,
                    MaKH = datPhong.MaKH
                });
            }
            return result;
        }

        /// <summary>
        /// Hủy đặt phòng
        /// </summary>
        public bool HuyDatPhong(int maDatPhong)
        {
            DatPhong datPhong = GetDatPhongById(maDatPhong);
            if (datPhong == null)
            {
                throw new ArgumentException("Đơn đặt phòng không tồn tại");
            }

            if (datPhong.TrangThaiDat != "Đã đặt")
            {
                throw new ArgumentException("Chỉ có thể hủy đơn đặt phòng ở trạng thái 'Đã đặt'");
            }

            datPhong.TrangThaiDat = "Đã hủy";
            bool result = _repository.Update(datPhong);
            if (result)
            {
                KhachHang kh = _khachHangRepository.GetById(datPhong.MaKH);
                _lichSuRepository.Add(new LichSu
                {
                    LoaiGiaoDich = "Hủy đặt phòng",
                    NoiDung = $"Hủy đơn đặt phòng của khách {kh?.TenKH}",
                    ThoiGian = DateTime.Now,
                    MaPhong = datPhong.MaPhong,
                    MaKH = datPhong.MaKH
                });
            }
            return result;
        }

        /// <summary>
        /// Xác nhận đặt phòng (chuẩn bị nhận phòng)
        /// </summary>
        public bool XacNhanDatPhong(int maDatPhong)
        {
            DatPhong datPhong = GetDatPhongById(maDatPhong);
            if (datPhong == null)
            {
                throw new ArgumentException("Đơn đặt phòng không tồn tại");
            }

            datPhong.TrangThaiDat = "Đã nhận phòng";
            return _repository.Update(datPhong);
        }

        /// <summary>
        /// Tính tiền đặt cọc
        /// </summary>
        public decimal TinhTienCoc(int maPhong, string loaiThue, int? soGio = null, int? soDem = null)
        {
            Phong phong = _phongRepository.GetById(maPhong);
            if (phong == null)
                throw new ArgumentException("Phòng không tồn tại");

            var loaiPhong = phong.LoaiPhong ?? new LoaiPhongRepository(null).GetById(phong.MaLoai);
            if (loaiPhong == null)
                throw new ArgumentException("Loại phòng không tồn tại");

            decimal tien = 0;
            switch (loaiThue.ToLower())
            {
                case "theo giờ":
                    if (soGio.HasValue)
                        tien = loaiPhong.GiaGio * soGio.Value * 0.5m; // Cọc 50%
                    break;
                case "theo ngày":
                    tien = loaiPhong.GiaNgay * 0.5m; // Cọc 50%
                    break;
                case "theo đêm":
                    if (soDem.HasValue)
                        tien = loaiPhong.GiaDem * soDem.Value * 0.5m; // Cọc 50%
                    break;
            }

            return tien;
        }
    }
}
