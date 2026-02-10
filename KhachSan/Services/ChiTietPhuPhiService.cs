using System;
using System.Collections.Generic;
using KhachSan.Models;
using KhachSan.Repositories;
using KhachSan.Data;

namespace KhachSan.Services
{
    public class ChiTietPhuPhiService
    {
        private ChiTietPhuPhiRepository _repository;
        private PhuPhiRepository _phuPhiRepository;
        private TraPhongRepository _traPhongRepository;

        public ChiTietPhuPhiService(DatabaseConnection connection)
        {
            _repository = new ChiTietPhuPhiRepository(connection);
            _phuPhiRepository = new PhuPhiRepository(connection);
            _traPhongRepository = new TraPhongRepository(connection);
        }

        /// <summary>
        /// Lấy danh sách chi tiết phụ phí theo hóa đơn trả phòng
        /// </summary>
        public List<ChiTietPhuPhi> GetChiTietPhuPhiByTraPhong(int maTraPhong)
        {
            return _repository.GetByTraPhong(maTraPhong);
        }

        /// <summary>
        /// Thêm chi tiết phụ phí
        /// </summary>
        public bool AddChiTietPhuPhi(ChiTietPhuPhi chiTietPhuPhi)
        {
            // Kiểm tra hóa đơn trả phòng tồn tại
            TraPhong traPhong = _traPhongRepository.GetById(chiTietPhuPhi.MaTraPhong);
            if (traPhong == null)
            {
                throw new ArgumentException("Hóa đơn trả phòng không tồn tại");
            }

            // Kiểm tra phụ phí tồn tại
            PhuPhi phuPhi = _phuPhiRepository.GetById(chiTietPhuPhi.MaPhuPhi);
            if (phuPhi == null)
            {
                throw new ArgumentException("Phụ phí không tồn tại");
            }

            if (chiTietPhuPhi.SoLuong <= 0)
            {
                throw new ArgumentException("Số lượng phải lớn hơn 0");
            }

            // Tính thành tiền
            chiTietPhuPhi.ThanhTien = phuPhi.DonGia * chiTietPhuPhi.SoLuong;
            chiTietPhuPhi.NgayGioTao = DateTime.Now;

            return _repository.Add(chiTietPhuPhi);
        }

        /// <summary>
        /// Cập nhật chi tiết phụ phí
        /// </summary>
        public bool UpdateChiTietPhuPhi(ChiTietPhuPhi chiTietPhuPhi)
        {
            if (chiTietPhuPhi.SoLuong <= 0)
            {
                throw new ArgumentException("Số lượng phải lớn hơn 0");
            }

            PhuPhi phuPhi = _phuPhiRepository.GetById(chiTietPhuPhi.MaPhuPhi);
            if (phuPhi == null)
            {
                throw new ArgumentException("Phụ phí không tồn tại");
            }

            // Tính lại thành tiền
            chiTietPhuPhi.ThanhTien = phuPhi.DonGia * chiTietPhuPhi.SoLuong;

            return _repository.Update(chiTietPhuPhi);
        }

        /// <summary>
        /// Xóa chi tiết phụ phí
        /// </summary>
        public bool DeleteChiTietPhuPhi(int maCTPP)
        {
            return _repository.Delete(maCTPP);
        }

        /// <summary>
        /// Tính tổng phụ phí
        /// </summary>
        public decimal TinhTongPhuPhi(int maTraPhong)
        {
            List<ChiTietPhuPhi> list = GetChiTietPhuPhiByTraPhong(maTraPhong);
            decimal total = 0;
            foreach (var item in list)
            {
                total += item.ThanhTien;
            }
            return total;
        }
    }
}
