using System;
using System.Collections.Generic;
using KhachSan.Models;
using KhachSan.Repositories;
using KhachSan.Data;

namespace KhachSan.Services
{
    public class NhanVienService
    {
        private NhanVienRepository _repository;
        private LichSuRepository _lichSuRepository;

        public NhanVienService(DatabaseConnection connection)
        {
            _repository = new NhanVienRepository(connection);
            _lichSuRepository = new LichSuRepository(connection);
        }

        /// <summary>
        /// Lấy danh sách tất cả nhân viên
        /// </summary>
        public List<NhanVien> GetAllNhanVien()
        {
            return _repository.GetAll();
        }

        /// <summary>
        /// Lấy nhân viên theo ID
        /// </summary>
        public NhanVien GetNhanVienById(int maNhanVien)
        {
            return _repository.GetById(maNhanVien);
        }

        /// <summary>
        /// Lấy danh sách nhân viên theo chức vụ
        /// </summary>
        public List<NhanVien> GetNhanVienByChucVu(string chucVu)
        {
            return _repository.GetByChucVu(chucVu);
        }

        /// <summary>
        /// Thêm nhân viên mới
        /// </summary>
        public bool AddNhanVien(NhanVien nhanVien)
        {
            if (string.IsNullOrWhiteSpace(nhanVien.HoTen))
                throw new ArgumentException("Họ tên không được để trống");

            nhanVien.NgayTao = DateTime.Now;
            nhanVien.TrangThai = nhanVien.TrangThai ?? "Đang làm";

            return _repository.Add(nhanVien);
        }

        /// <summary>
        /// Cập nhật thông tin nhân viên
        /// </summary>
        public bool UpdateNhanVien(NhanVien nhanVien)
        {
            NhanVien existing = _repository.GetById(nhanVien.MaNhanVien);
            if (existing == null)
                throw new ArgumentException("Nhân viên không tồn tại");

            return _repository.Update(nhanVien);
        }

        /// <summary>
        /// Xóa nhân viên (đánh dấu là "Nghỉ việc")
        /// </summary>
        public bool DeleteNhanVien(int maNhanVien)
        {
            NhanVien existing = _repository.GetById(maNhanVien);
            if (existing == null)
                throw new ArgumentException("Nhân viên không tồn tại");

            return _repository.Delete(maNhanVien);
        }

        /// <summary>
        /// Lấy danh sách nhân viên đang hoạt động
        /// </summary>
        public List<NhanVien> GetAllActiveNhanVien()
        {
            List<NhanVien> allNhanVien = _repository.GetAll();
            return allNhanVien.FindAll(nv => nv.TrangThai == "Đang làm");
        }
    }
}
