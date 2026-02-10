using System;
using System.Collections.Generic;
using System.Linq;
using KhachSan.Models;
using KhachSan.Repositories;
using KhachSan.Data;

namespace KhachSan.Services
{
    public class MinibarService
    {
        private MinibarRepository _repository;
        private ChiTietMinibarRepository _chiTietRepository;
        private PhongRepository _phongRepository;

        public MinibarService(DatabaseConnection connection)
        {
            _repository = new MinibarRepository(connection);
            _chiTietRepository = new ChiTietMinibarRepository(connection);
            _phongRepository = new PhongRepository(connection);
        }

        /// <summary>
        /// Lấy danh sách tất cả minibar
        /// </summary>
        public List<Minibar> GetAllMinibar()
        {
            return _repository.GetAll();
        }

        /// <summary>
        /// Lấy minibar theo ID
        /// </summary>
        public Minibar GetMinibarById(int maMinibar)
        {
            return _repository.GetById(maMinibar);
        }

        /// <summary>
        /// Lấy minibar theo mã phòng
        /// </summary>
        public Minibar GetMinibarByPhong(int maPhong)
        {
            return _repository.GetByMaPhong(maPhong);
        }

        /// <summary>
        /// Thêm minibar cho phòng
        /// </summary>
        public bool AddMinibar(Minibar minibar)
        {
            Phong phong = _phongRepository.GetById(minibar.MaPhong);
            if (phong == null)
                throw new ArgumentException("Phòng không tồn tại");

            // Kiểm tra minibar đã tồn tại chưa
            Minibar existing = _repository.GetByMaPhong(minibar.MaPhong);
            if (existing != null)
                throw new ArgumentException("Minibar của phòng này đã tồn tại");

            return _repository.Add(minibar);
        }

        /// <summary>
        /// Cập nhật minibar
        /// </summary>
        public bool UpdateMinibar(Minibar minibar)
        {
            Minibar existing = _repository.GetById(minibar.MaMinibar);
            if (existing == null)
                throw new ArgumentException("Minibar không tồn tại");

            return _repository.Update(minibar);
        }

        /// <summary>
        /// Xóa minibar
        /// </summary>
        public bool DeleteMinibar(int maMinibar)
        {
            Minibar existing = _repository.GetById(maMinibar);
            if (existing == null)
                throw new ArgumentException("Minibar không tồn tại");

            return _repository.Delete(maMinibar);
        }

        /// <summary>
        /// Thêm chi tiết minibar (đồ uống/ăn đã sử dụng)
        /// </summary>
        public bool AddChiTietMinibar(ChiTietMinibar chiTiet)
        {
            Minibar minibar = _repository.GetById(chiTiet.MaMinibar);
            if (minibar == null)
                throw new ArgumentException("Minibar không tồn tại");

            chiTiet.ThanhTien = chiTiet.SoLuong * chiTiet.Gia;
            chiTiet.NgayLapBan = DateTime.Now;

            return _chiTietRepository.Add(chiTiet);
        }

        /// <summary>
        /// Lấy tổng tiền minibar theo mã nhận phòng
        /// </summary>
        public decimal GetTongTienMinibar(int maNhanPhong)
        {
            List<ChiTietMinibar> chiTiets = _chiTietRepository.GetByMaNhanPhong(maNhanPhong);
            return chiTiets.Sum(ct => ct.ThanhTien);
        }

        /// <summary>
        /// Lấy danh sách chi tiết minibar theo mã nhận phòng
        /// </summary>
        public List<ChiTietMinibar> GetChiTietMinibarByNhanPhong(int maNhanPhong)
        {
            return _chiTietRepository.GetByMaNhanPhong(maNhanPhong);
        }

        /// <summary>
        /// Cập nhật chi tiết minibar
        /// </summary>
        public bool UpdateChiTietMinibar(ChiTietMinibar chiTiet)
        {
            chiTiet.ThanhTien = chiTiet.SoLuong * chiTiet.Gia;
            return _chiTietRepository.Update(chiTiet);
        }

        /// <summary>
        /// Xóa chi tiết minibar
        /// </summary>
        public bool DeleteChiTietMinibar(int maChiTietMinibar)
        {
            return _chiTietRepository.Delete(maChiTietMinibar);
        }
    }
}
