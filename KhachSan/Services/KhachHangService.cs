using System;
using System.Collections.Generic;
using KhachSan.Models;
using KhachSan.Repositories;
using KhachSan.Data;

namespace KhachSan.Services
{
    public class KhachHangService
    {
        private KhachHangRepository _repository;
        private LichSuRepository _lichSuRepository;

        public KhachHangService(DatabaseConnection connection)
        {
            _repository = new KhachHangRepository(connection);
            _lichSuRepository = new LichSuRepository(connection);
        }

        /// <summary>
        /// Lấy danh sách tất cả khách hàng
        /// </summary>
        public List<KhachHang> GetAllKhachHang()
        {
            return _repository.GetAll();
        }

        /// <summary>
        /// Lấy thông tin khách hàng theo ID
        /// </summary>
        public KhachHang GetKhachHangById(int maKH)
        {
            return _repository.GetById(maKH);
        }

        /// <summary>
        /// Thêm khách hàng mới
        /// </summary>
        public bool AddKhachHang(KhachHang khachHang)
        {
            if (string.IsNullOrEmpty(khachHang.TenKH) || string.IsNullOrEmpty(khachHang.SDT))
            {
                throw new ArgumentException("Tên khách hàng và số điện thoại không được để trống");
            }

            bool result = _repository.Add(khachHang);
            if (result)
            {
                _lichSuRepository.Add(new LichSu
                {
                    LoaiGiaoDich = "Thêm khách hàng",
                    NoiDung = $"Thêm khách hàng mới: {khachHang.TenKH}",
                    ThoiGian = DateTime.Now,
                    MaKH = khachHang.MaKH
                });
            }
            return result;
        }

        /// <summary>
        /// Cập nhật thông tin khách hàng
        /// </summary>
        public bool UpdateKhachHang(KhachHang khachHang)
        {
            if (string.IsNullOrEmpty(khachHang.TenKH) || string.IsNullOrEmpty(khachHang.SDT))
            {
                throw new ArgumentException("Tên khách hàng và số điện thoại không được để trống");
            }

            return _repository.Update(khachHang);
        }

        /// <summary>
        /// Xóa khách hàng
        /// </summary>
        public bool DeleteKhachHang(int maKH)
        {
            KhachHang kh = GetKhachHangById(maKH);
            bool result = _repository.Delete(maKH);
            if (result && kh != null)
            {
                _lichSuRepository.Add(new LichSu
                {
                    LoaiGiaoDich = "Xóa khách hàng",
                    NoiDung = $"Xóa khách hàng: {kh.TenKH}",
                    ThoiGian = DateTime.Now,
                    MaKH = maKH
                });
            }
            return result;
        }
    }
}
