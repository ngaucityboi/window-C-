using System;
using System.Collections.Generic;
using System.Linq;
using KhachSan.Models;
using KhachSan.Repositories;
using KhachSan.Data;

namespace KhachSan.Services
{
    public class PhongService
    {
        private PhongRepository _repository;
        private LoaiPhongRepository _loaiPhongRepository;
        private LichSuRepository _lichSuRepository;

        public PhongService(DatabaseConnection connection)
        {
            _repository = new PhongRepository(connection);
            _loaiPhongRepository = new LoaiPhongRepository(connection);
            _lichSuRepository = new LichSuRepository(connection);
        }

        /// <summary>
        /// Lấy danh sách tất cả phòng
        /// </summary>
        public List<Phong> GetAllPhong()
        {
            return _repository.GetAll();
        }

        /// <summary>
        /// Lấy thông tin phòng theo ID
        /// </summary>
        public Phong GetPhongById(int maPhong)
        {
            return _repository.GetById(maPhong);
        }

        /// <summary>
        /// Lấy danh sách phòng theo loại
        /// </summary>
        public List<Phong> GetPhongByLoai(int maLoai)
        {
            return _repository.GetByLoai(maLoai);
        }

        /// <summary>
        /// Lấy danh sách phòng trống
        /// </summary>
        public List<Phong> GetPhongTrong()
        {
            return _repository.GetByTrangThai("Trống");
        }

        /// <summary>
        /// Lấy danh sách phòng đang sử dụng
        /// </summary>
        public List<Phong> GetPhongDangSuDung()
        {
            return _repository.GetByTrangThai("Đang sử dụng");
        }

        /// <summary>
        /// Thêm phòng mới
        /// </summary>
        public bool AddPhong(Phong phong)
        {
            if (string.IsNullOrEmpty(phong.SoPhong))
            {
                throw new ArgumentException("Số phòng không được để trống");
            }

            // Kiểm tra xem loại phòng có tồn tại không
            LoaiPhong loai = _loaiPhongRepository.GetById(phong.MaLoai);
            if (loai == null)
            {
                throw new ArgumentException("Loại phòng không tồn tại");
            }

            phong.TrangThai = "Trống";
            bool result = _repository.Add(phong);
            if (result)
            {
                _lichSuRepository.Add(new LichSu
                {
                    LoaiGiaoDich = "Thêm phòng",
                    NoiDung = $"Thêm phòng mới: {phong.SoPhong}",
                    ThoiGian = DateTime.Now,
                    MaPhong = phong.MaPhong
                });
            }
            return result;
        }

        /// <summary>
        /// Cập nhật thông tin phòng
        /// </summary>
        public bool UpdatePhong(Phong phong)
        {
            if (string.IsNullOrEmpty(phong.SoPhong))
            {
                throw new ArgumentException("Số phòng không được để trống");
            }

            return _repository.Update(phong);
        }

        /// <summary>
        /// Cập nhật trạng thái phòng
        /// </summary>
        public bool UpdateTrangThaiPhong(int maPhong, string trangThai)
        {
            string[] validTrangThai = { "Trống", "Đang sử dụng", "Bảo trì" };
            if (!validTrangThai.Contains(trangThai))
            {
                throw new ArgumentException("Trạng thái phòng không hợp lệ");
            }

            return _repository.UpdateTrangThai(maPhong, trangThai);
        }

        /// <summary>
        /// Xóa phòng
        /// </summary>
        public bool DeletePhong(int maPhong)
        {
            Phong phong = GetPhongById(maPhong);
            bool result = _repository.Delete(maPhong);
            if (result && phong != null)
            {
                _lichSuRepository.Add(new LichSu
                {
                    LoaiGiaoDich = "Xóa phòng",
                    NoiDung = $"Xóa phòng: {phong.SoPhong}",
                    ThoiGian = DateTime.Now,
                    MaPhong = maPhong
                });
            }
            return result;
        }

        /// <summary>
        /// Lấy số lượng phòng trống
        /// </summary>
        public int GetSoLuongPhongTrong()
        {
            return GetPhongTrong().Count;
        }

        /// <summary>
        /// Lấy tỷ lệ phòng trống
        /// </summary>
        public double GetTyLePhongTrong()
        {
            List<Phong> allPhong = GetAllPhong();
            if (allPhong.Count == 0) return 0;
            return (double)GetSoLuongPhongTrong() / allPhong.Count * 100;
        }
    }
}
