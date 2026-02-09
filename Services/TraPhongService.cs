using System;
using System.Collections.Generic;
using System.Linq;
using KhachSan.Models;
using KhachSan.Repositories;
using KhachSan.Data;

namespace KhachSan.Services
{
    public class TraPhongService
    {
        private TraPhongRepository _repository;
        private NhanPhongRepository _nhanPhongRepository;
        private PhongRepository _phongRepository;
        private LoaiPhongRepository _loaiPhongRepository;
        private ChiTietPhuPhiRepository _chiTietPhuPhiRepository;
        private PhuPhiRepository _phuPhiRepository;
        private LichSuRepository _lichSuRepository;

        public TraPhongService(DatabaseConnection connection)
        {
            _repository = new TraPhongRepository(connection);
            _nhanPhongRepository = new NhanPhongRepository(connection);
            _phongRepository = new PhongRepository(connection);
            _loaiPhongRepository = new LoaiPhongRepository(connection);
            _chiTietPhuPhiRepository = new ChiTietPhuPhiRepository(connection);
            _phuPhiRepository = new PhuPhiRepository(connection);
            _lichSuRepository = new LichSuRepository(connection);
        }

        /// <summary>
        /// Lấy danh sách tất cả trả phòng
        /// </summary>
        public List<TraPhong> GetAllTraPhong()
        {
            return _repository.GetAll();
        }

        /// <summary>
        /// Lấy thông tin trả phòng theo ID
        /// </summary>
        public TraPhong GetTraPhongById(int maTraPhong)
        {
            return _repository.GetById(maTraPhong);
        }

        /// <summary>
        /// Trả phòng và tính tiền
        /// </summary>
        public bool TraPhong(int maNhanPhong, List<ChiTietPhuPhi> chiTietPhuPhis = null)
        {
            NhanPhong nhanPhong = _nhanPhongRepository.GetById(maNhanPhong);
            if (nhanPhong == null)
            {
                throw new ArgumentException("Nhân phòng không tồn tại");
            }

            DateTime ngayGioTra = DateTime.Now;
            
            // Lấy thông tin phòng và loại phòng
            Phong phong = _phongRepository.GetById(nhanPhong.MaPhong);
            LoaiPhong loaiPhong = _loaiPhongRepository.GetById(phong.MaLoai);

            // Tính tiền phòng
            decimal tienPhong = 0;
            int soGioQuaHan = 0;
            decimal tienPhuPhiQuaHan = 0;

            TimeSpan thoiGianSuDung = ngayGioTra - nhanPhong.NgayGioNhan;

            if (nhanPhong.LoaiThue.ToLower() == "theo giờ" && nhanPhong.SoGio.HasValue)
            {
                int soGioDat = nhanPhong.SoGio.Value;
                int soGioThucTe = (int)thoiGianSuDung.TotalHours;

                tienPhong = loaiPhong.GiaGio * soGioDat;

                if (soGioThucTe > soGioDat)
                {
                    soGioQuaHan = soGioThucTe - soGioDat;
                    tienPhuPhiQuaHan = loaiPhong.MucPhuPhiQuaGio * soGioQuaHan;
                }
            }
            else if (nhanPhong.LoaiThue.ToLower() == "theo ngày")
            {
                tienPhong = loaiPhong.GiaNgay;
            }
            else if (nhanPhong.LoaiThue.ToLower() == "theo đêm" && nhanPhong.SoDem.HasValue)
            {
                int soDemDat = nhanPhong.SoDem.Value;
                tienPhong = loaiPhong.GiaDem * soDemDat;
            }

            // Tính tổng phụ phí
            decimal tongPhuPhi = 0;
            if (chiTietPhuPhis != null && chiTietPhuPhis.Count > 0)
            {
                tongPhuPhi = chiTietPhuPhis.Sum(x => x.ThanhTien);
            }

            // Tạo đối tượng trả phòng
            TraPhong traPhong = new TraPhong
            {
                MaNhanPhong = maNhanPhong,
                NgayGioTra = ngayGioTra,
                NgayGioInHoaDon = ngayGioTra,
                SoDem = nhanPhong.SoDem ?? 1,
                TienPhong = tienPhong,
                TongPhuPhi = tongPhuPhi,
                TienCocDaTru = 0, // Sẽ được tính từ đơn đặt phòng
                SoGioQuaHan = soGioQuaHan > 0 ? soGioQuaHan : (int?)null,
                TienPhuPhiQuaHan = tienPhuPhiQuaHan > 0 ? tienPhuPhiQuaHan : (decimal?)null,
                TongThanhToan = tienPhong + tongPhuPhi + tienPhuPhiQuaHan
            };

            bool result = _repository.Add(traPhong);
            if (result)
            {
                // Thêm chi tiết phụ phí
                if (chiTietPhuPhis != null && chiTietPhuPhis.Count > 0)
                {
                    foreach (var ctpp in chiTietPhuPhis)
                    {
                        ctpp.MaTraPhong = traPhong.MaTraPhong;
                        ctpp.NgayGioTao = DateTime.Now;
                        _chiTietPhuPhiRepository.Add(ctpp);
                    }
                }

                // Cập nhật trạng thái phòng
                _phongRepository.UpdateTrangThai(nhanPhong.MaPhong, "Trống");

                // Ghi lịch sử
                _lichSuRepository.Add(new LichSu
                {
                    LoaiGiaoDich = "Trả phòng",
                    NoiDung = $"Trả phòng {phong.SoPhong}. Tổng tiền: {traPhong.TongThanhToan:C}",
                    ThoiGian = DateTime.Now,
                    MaPhong = nhanPhong.MaPhong,
                    MaKH = nhanPhong.MaKH
                });
            }

            return result;
        }

        /// <summary>
        /// Tính tiền phòng
        /// </summary>
        public decimal TinhTienPhong(int maNhanPhong)
        {
            NhanPhong nhanPhong = _nhanPhongRepository.GetById(maNhanPhong);
            if (nhanPhong == null)
                throw new ArgumentException("Nhân phòng không tồn tại");

            Phong phong = _phongRepository.GetById(nhanPhong.MaPhong);
            LoaiPhong loaiPhong = _loaiPhongRepository.GetById(phong.MaLoai);

            decimal tienPhong = 0;

            if (nhanPhong.LoaiThue.ToLower() == "theo giờ" && nhanPhong.SoGio.HasValue)
            {
                tienPhong = loaiPhong.GiaGio * nhanPhong.SoGio.Value;
            }
            else if (nhanPhong.LoaiThue.ToLower() == "theo ngày")
            {
                tienPhong = loaiPhong.GiaNgay;
            }
            else if (nhanPhong.LoaiThue.ToLower() == "theo đêm" && nhanPhong.SoDem.HasValue)
            {
                tienPhong = loaiPhong.GiaDem * nhanPhong.SoDem.Value;
            }

            return tienPhong;
        }

        /// <summary>
        /// Cập nhật trả phòng
        /// </summary>
        public bool UpdateTraPhong(TraPhong traPhong)
        {
            return _repository.Update(traPhong);
        }

        /// <summary>
        /// Xóa trả phòng
        /// </summary>
        public bool DeleteTraPhong(int maTraPhong)
        {
            return _repository.Delete(maTraPhong);
        }
    }
}
