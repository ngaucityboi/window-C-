using System;
using System.Collections.Generic;
using System.Linq;
using KhachSan.Models;
using KhachSan.Repositories;
using KhachSan.Data;

namespace KhachSan.Services
{
    public class NhanPhongService
    {
        private NhanPhongRepository _repository;
        private PhongRepository _phongRepository;
        private DatPhongRepository _datPhongRepository;
        private LichSuRepository _lichSuRepository;

        public NhanPhongService(DatabaseConnection connection)
        {
            _repository = new NhanPhongRepository(connection);
            _phongRepository = new PhongRepository(connection);
            _datPhongRepository = new DatPhongRepository(connection);
            _lichSuRepository = new LichSuRepository(connection);
        }

        /// <summary>
        /// Lấy danh sách tất cả nhân phòng
        /// </summary>
        public List<NhanPhong> GetAllNhanPhong()
        {
            return _repository.GetAll();
        }

        /// <summary>
        /// Lấy thông tin nhân phòng theo ID
        /// </summary>
        public NhanPhong GetNhanPhongById(int maNhanPhong)
        {
            return _repository.GetById(maNhanPhong);
        }

        /// <summary>
        /// Nhận phòng cho khách hàng
        /// </summary>
        public bool NhanPhong(NhanPhong nhanPhong)
        {
            // Kiểm tra phòng tồn tại và trống
            Phong phong = _phongRepository.GetById(nhanPhong.MaPhong);
            if (phong == null)
            {
                throw new ArgumentException("Phòng không tồn tại");
            }

            if (phong.TrangThai != "Trống")
            {
                throw new ArgumentException("Phòng không còn trống");
            }

            nhanPhong.NgayGioNhan = DateTime.Now;
            
            // Tính ngày giờ dự kiến trả
            if (nhanPhong.LoaiThue.ToLower() == "theo giờ" && nhanPhong.SoGio.HasValue)
            {
                nhanPhong.NgayGioDuKienTra = nhanPhong.NgayGioNhan.AddHours(nhanPhong.SoGio.Value);
            }
            else if (nhanPhong.LoaiThue.ToLower() == "theo ngày")
            {
                nhanPhong.NgayGioDuKienTra = nhanPhong.NgayGioNhan.AddDays(1);
            }
            else if (nhanPhong.LoaiThue.ToLower() == "theo đêm" && nhanPhong.SoDem.HasValue)
            {
                nhanPhong.NgayGioDuKienTra = nhanPhong.NgayGioNhan.AddDays(nhanPhong.SoDem.Value);
            }

            bool result = _repository.Add(nhanPhong);
            if (result)
            {
                // Cập nhật trạng thái phòng
                _phongRepository.UpdateTrangThai(nhanPhong.MaPhong, "Đang sử dụng");

                // Ghi lịch sử
                _lichSuRepository.Add(new LichSu
                {
                    LoaiGiaoDich = "Nhận phòng",
                    NoiDung = $"Khách hàng {nhanPhong.MaKH} nhận phòng {phong.SoPhong}",
                    ThoiGian = DateTime.Now,
                    MaPhong = nhanPhong.MaPhong,
                    MaKH = nhanPhong.MaKH
                });
            }
            return result;
        }

        /// <summary>
        /// Lấy danh sách nhân phòng của khách hàng
        /// </summary>
        public List<NhanPhong> GetNhanPhongByKhachHang(int maKH)
        {
            return _repository.GetByKhachHang(maKH);
        }

        /// <summary>
        /// Cập nhật thông tin nhân phòng
        /// </summary>
        public bool UpdateNhanPhong(NhanPhong nhanPhong)
        {
            return _repository.Update(nhanPhong);
        }

        /// <summary>
        /// Xóa nhân phòng
        /// </summary>
        public bool DeleteNhanPhong(int maNhanPhong)
        {
            return _repository.Delete(maNhanPhong);
        }
    }
}
