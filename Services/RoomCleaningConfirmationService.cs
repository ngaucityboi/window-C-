using System;
using System.Collections.Generic;
using KhachSan.Models;
using KhachSan.Repositories;
using KhachSan.Data;

namespace KhachSan.Services
{
    public class RoomCleaningConfirmationService
    {
        private RoomCleaningConfirmationRepository _repository;
        private PhongRepository _phongRepository;
        private NhanVienRepository _nhanVienRepository;
        private LichSuRepository _lichSuRepository;

        public RoomCleaningConfirmationService(DatabaseConnection connection)
        {
            _repository = new RoomCleaningConfirmationRepository(connection);
            _phongRepository = new PhongRepository(connection);
            _nhanVienRepository = new NhanVienRepository(connection);
            _lichSuRepository = new LichSuRepository(connection);
        }

        /// <summary>
        /// Lấy danh sách tất cả xác nhận dọn phòng
        /// </summary>
        public List<RoomCleaningConfirmation> GetAllRoomCleaningConfirmations()
        {
            return _repository.GetAll();
        }

        /// <summary>
        /// Lấy xác nhận dọn phòng theo ID
        /// </summary>
        public RoomCleaningConfirmation GetRoomCleaningConfirmationById(int maXacNhanDonPhong)
        {
            return _repository.GetById(maXacNhanDonPhong);
        }

        /// <summary>
        /// Lấy danh sách xác nhận dọn phòng theo phòng
        /// </summary>
        public List<RoomCleaningConfirmation> GetRoomCleaningConfirmationsByPhong(int maPhong)
        {
            return _repository.GetByMaPhong(maPhong);
        }

        /// <summary>
        /// Xác nhận dọn phòng
        /// </summary>
        public bool ConfirmRoomCleaning(RoomCleaningConfirmation confirmation)
        {
            Phong phong = _phongRepository.GetById(confirmation.MaPhong);
            if (phong == null)
                throw new ArgumentException("Phòng không tồn tại");

            NhanVien nhanVien = _nhanVienRepository.GetById(confirmation.MaNhanVien);
            if (nhanVien == null)
                throw new ArgumentException("Nhân viên không tồn tại");

            confirmation.NgayXacNhan = DateTime.Now;
            confirmation.TrangThaiSachSe = confirmation.TrangThaiSachSe ?? "Sạch sẽ";

            bool result = _repository.Add(confirmation);

            // Ghi lịch sử và cập nhật trạng thái phòng
            if (result)
            {
                _lichSuRepository.Add(new LichSu
                {
                    LoaiGiaoDich = "Xác nhận dọn phòng",
                    NoiDung = $"Phòng {phong.SoPhong} đã được kiểm tra. Trạng thái: {confirmation.TrangThaiSachSe}",
                    ThoiGian = DateTime.Now,
                    MaPhong = confirmation.MaPhong
                });

                // Cập nhật trạng thái phòng thành "Trống" nếu sạch sẽ
                if (confirmation.TrangThaiSachSe.ToLower() == "sạch sẽ")
                {
                    phong.TrangThai = "Trống";
                    _phongRepository.Update(phong);
                }
            }

            return result;
        }

        /// <summary>
        /// Cập nhật xác nhận dọn phòng
        /// </summary>
        public bool UpdateRoomCleaningConfirmation(RoomCleaningConfirmation confirmation)
        {
            RoomCleaningConfirmation existing = _repository.GetById(confirmation.MaXacNhanDonPhong);
            if (existing == null)
                throw new ArgumentException("Xác nhận dọn phòng không tồn tại");

            return _repository.Update(confirmation);
        }

        /// <summary>
        /// Xóa xác nhận dọn phòng
        /// </summary>
        public bool DeleteRoomCleaningConfirmation(int maXacNhanDonPhong)
        {
            RoomCleaningConfirmation existing = _repository.GetById(maXacNhanDonPhong);
            if (existing == null)
                throw new ArgumentException("Xác nhận dọn phòng không tồn tại");

            return _repository.Delete(maXacNhanDonPhong);
        }
    }
}
