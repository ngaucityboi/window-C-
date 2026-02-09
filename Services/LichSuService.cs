using System;
using System.Collections.Generic;
using KhachSan.Models;
using KhachSan.Repositories;
using KhachSan.Data;

namespace KhachSan.Services
{
    public class LichSuService
    {
        private LichSuRepository _repository;

        public LichSuService(DatabaseConnection connection)
        {
            _repository = new LichSuRepository(connection);
        }

        /// <summary>
        /// Lấy danh sách toàn bộ lịch sử giao dịch
        /// </summary>
        public List<LichSu> GetAllLichSu()
        {
            return _repository.GetAll();
        }

        /// <summary>
        /// Lấy lịch sử giao dịch của khách hàng
        /// </summary>
        public List<LichSu> GetLichSuByKhachHang(int maKH)
        {
            return _repository.GetByKhachHang(maKH);
        }

        /// <summary>
        /// Lấy lịch sử giao dịch của phòng
        /// </summary>
        public List<LichSu> GetLichSuByPhong(int maPhong)
        {
            return _repository.GetByPhong(maPhong);
        }

        /// <summary>
        /// Thêm lịch sử giao dịch
        /// </summary>
        public bool AddLichSu(LichSu lichSu)
        {
            if (string.IsNullOrEmpty(lichSu.LoaiGiaoDich) || string.IsNullOrEmpty(lichSu.NoiDung))
            {
                throw new ArgumentException("Loại giao dịch và nội dung không được để trống");
            }

            lichSu.ThoiGian = DateTime.Now;
            return _repository.Add(lichSu);
        }

        /// <summary>
        /// Xóa lịch sử giao dịch
        /// </summary>
        public bool DeleteLichSu(int maLS)
        {
            return _repository.Delete(maLS);
        }

        /// <summary>
        /// Thống kê giao dịch theo loại
        /// </summary>
        public Dictionary<string, int> ThongKeLoaiGiaoDich()
        {
            Dictionary<string, int> result = new Dictionary<string, int>();
            List<LichSu> allLichSu = GetAllLichSu();

            foreach (var ls in allLichSu)
            {
                if (result.ContainsKey(ls.LoaiGiaoDich))
                {
                    result[ls.LoaiGiaoDich]++;
                }
                else
                {
                    result[ls.LoaiGiaoDich] = 1;
                }
            }

            return result;
        }
    }
}
