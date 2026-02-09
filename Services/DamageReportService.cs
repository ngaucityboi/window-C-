using System;
using System.Collections.Generic;
using System.Linq;
using KhachSan.Models;
using KhachSan.Repositories;
using KhachSan.Data;

namespace KhachSan.Services
{
    public class DamageReportService
    {
        private DamageReportRepository _repository;
        private PhongRepository _phongRepository;
        private NhanVienRepository _nhanVienRepository;
        private LichSuRepository _lichSuRepository;

        public DamageReportService(DatabaseConnection connection)
        {
            _repository = new DamageReportRepository(connection);
            _phongRepository = new PhongRepository(connection);
            _nhanVienRepository = new NhanVienRepository(connection);
            _lichSuRepository = new LichSuRepository(connection);
        }

        /// <summary>
        /// Lấy danh sách tất cả báo cáo hư hỏng
        /// </summary>
        public List<DamageReport> GetAllDamageReports()
        {
            return _repository.GetAll();
        }

        /// <summary>
        /// Lấy báo cáo hư hỏng theo ID
        /// </summary>
        public DamageReport GetDamageReportById(int maBaoCaoHuHong)
        {
            return _repository.GetById(maBaoCaoHuHong);
        }

        /// <summary>
        /// Lấy danh sách báo cáo hư hỏng theo phòng
        /// </summary>
        public List<DamageReport> GetDamageReportsByPhong(int maPhong)
        {
            return _repository.GetByMaPhong(maPhong);
        }

        /// <summary>
        /// Thêm báo cáo hư hỏng mới
        /// </summary>
        public bool AddDamageReport(DamageReport report)
        {
            Phong phong = _phongRepository.GetById(report.MaPhong);
            if (phong == null)
                throw new ArgumentException("Phòng không tồn tại");

            NhanVien nhanVien = _nhanVienRepository.GetById(report.MaNhanVienBaoCao);
            if (nhanVien == null)
                throw new ArgumentException("Nhân viên không tồn tại");

            report.NgayBaoCao = DateTime.Now;
            report.TrangThai = report.TrangThai ?? "Chưa sửa";

            bool result = _repository.Add(report);

            // Ghi lịch sử
            if (result)
            {
                _lichSuRepository.Add(new LichSu
                {
                    LoaiGiaoDich = "Báo cáo hư hỏng",
                    NoiDung = $"Báo cáo hư hỏng phòng {phong.SoPhong}: {report.NoiDungHuHong}",
                    ThoiGian = DateTime.Now,
                    MaPhong = report.MaPhong
                });
            }

            return result;
        }

        /// <summary>
        /// Cập nhật báo cáo hư hỏng
        /// </summary>
        public bool UpdateDamageReport(DamageReport report)
        {
            DamageReport existing = _repository.GetById(report.MaBaoCaoHuHong);
            if (existing == null)
                throw new ArgumentException("Báo cáo không tồn tại");

            return _repository.Update(report);
        }

        /// <summary>
        /// Xóa báo cáo hư hỏng
        /// </summary>
        public bool DeleteDamageReport(int maBaoCaoHuHong)
        {
            DamageReport existing = _repository.GetById(maBaoCaoHuHong);
            if (existing == null)
                throw new ArgumentException("Báo cáo không tồn tại");

            return _repository.Delete(maBaoCaoHuHong);
        }

        /// <summary>
        /// Tính tổng chi phí hư hỏng của phòng
        /// </summary>
        public decimal GetTongChiPhiHuHongPhong(int maPhong)
        {
            List<DamageReport> reports = _repository.GetByMaPhong(maPhong);
            return reports.Where(r => r.TrangThai == "Đã sửa").Sum(r => r.ChiPhiSuaChua);
        }

        /// <summary>
        /// Lấy danh sách báo cáo chưa sửa
        /// </summary>
        public List<DamageReport> GetUnresolvedDamageReports()
        {
            List<DamageReport> allReports = _repository.GetAll();
            return allReports.FindAll(r => r.TrangThai != "Đã sửa");
        }
    }
}
