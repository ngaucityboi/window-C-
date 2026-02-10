using System;
using System.Collections.Generic;
using KhachSan.Models;
using KhachSan.Repositories;
using KhachSan.Data;

namespace KhachSan.Services
{
    public class PhuPhiService
    {
        private PhuPhiRepository _repository;

        public PhuPhiService(DatabaseConnection connection)
        {
            _repository = new PhuPhiRepository(connection);
        }

        /// <summary>
        /// Lấy danh sách tất cả phụ phí
        /// </summary>
        public List<PhuPhi> GetAllPhuPhi()
        {
            return _repository.GetAll();
        }

        /// <summary>
        /// Lấy thông tin phụ phí theo ID
        /// </summary>
        public PhuPhi GetPhuPhiById(int maPhuPhi)
        {
            return _repository.GetById(maPhuPhi);
        }

        /// <summary>
        /// Thêm phụ phí mới
        /// </summary>
        public bool AddPhuPhi(PhuPhi phuPhi)
        {
            if (string.IsNullOrEmpty(phuPhi.TenPhuPhi))
            {
                throw new ArgumentException("Tên phụ phí không được để trống");
            }

            if (phuPhi.DonGia <= 0)
            {
                throw new ArgumentException("Đơn giá phụ phí phải lớn hơn 0");
            }

            return _repository.Add(phuPhi);
        }

        /// <summary>
        /// Cập nhật phụ phí
        /// </summary>
        public bool UpdatePhuPhi(PhuPhi phuPhi)
        {
            if (string.IsNullOrEmpty(phuPhi.TenPhuPhi))
            {
                throw new ArgumentException("Tên phụ phí không được để trống");
            }

            if (phuPhi.DonGia <= 0)
            {
                throw new ArgumentException("Đơn giá phụ phí phải lớn hơn 0");
            }

            return _repository.Update(phuPhi);
        }

        /// <summary>
        /// Xóa phụ phí
        /// </summary>
        public bool DeletePhuPhi(int maPhuPhi)
        {
            return _repository.Delete(maPhuPhi);
        }
    }
}
