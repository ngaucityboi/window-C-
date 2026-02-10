using System;
using System.Collections.Generic;
using KhachSan.Models;
using KhachSan.Repositories;
using KhachSan.Data;

namespace KhachSan.Services
{
    public class LoaiPhongService
    {
        private LoaiPhongRepository _repository;

        public LoaiPhongService(DatabaseConnection connection)
        {
            _repository = new LoaiPhongRepository(connection);
        }

        /// <summary>
        /// Lấy danh sách tất cả loại phòng
        /// </summary>
        public List<LoaiPhong> GetAllLoaiPhong()
        {
            return _repository.GetAll();
        }

        /// <summary>
        /// Lấy thông tin loại phòng theo ID
        /// </summary>
        public LoaiPhong GetLoaiPhongById(int maLoai)
        {
            return _repository.GetById(maLoai);
        }

        /// <summary>
        /// Thêm loại phòng mới
        /// </summary>
        public bool AddLoaiPhong(LoaiPhong loaiPhong)
        {
            if (string.IsNullOrEmpty(loaiPhong.TenLoai))
            {
                throw new ArgumentException("Tên loại phòng không được để trống");
            }

            if (loaiPhong.GiaGio <= 0 || loaiPhong.GiaNgay <= 0 || loaiPhong.GiaDem <= 0)
            {
                throw new ArgumentException("Giá phòng phải lớn hơn 0");
            }

            return _repository.Add(loaiPhong);
        }

        /// <summary>
        /// Cập nhật loại phòng
        /// </summary>
        public bool UpdateLoaiPhong(LoaiPhong loaiPhong)
        {
            if (string.IsNullOrEmpty(loaiPhong.TenLoai))
            {
                throw new ArgumentException("Tên loại phòng không được để trống");
            }

            if (loaiPhong.GiaGio <= 0 || loaiPhong.GiaNgay <= 0 || loaiPhong.GiaDem <= 0)
            {
                throw new ArgumentException("Giá phòng phải lớn hơn 0");
            }

            return _repository.Update(loaiPhong);
        }

        /// <summary>
        /// Xóa loại phòng
        /// </summary>
        public bool DeleteLoaiPhong(int maLoai)
        {
            return _repository.Delete(maLoai);
        }
    }
}
