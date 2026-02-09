using System;
using System.Collections.Generic;
using System.Web.Http;
using KhachSan.Models;
using KhachSan.Services;
using KhachSan.Data;

namespace KhachSan.Api.Controllers
{
    [RoutePrefix("api/lichsu")]
    public class LichSuController : ApiController
    {
        private LichSuService _service;

        public LichSuController()
        {
            _service = new LichSuService(new DatabaseConnection());
        }

        /// <summary>
        /// GET: api/lichsu
        /// Lấy danh sách tất cả lịch sử giao dịch
        /// </summary>
        [HttpGet]
        [Route("")]
        public IHttpActionResult GetAll()
        {
            try
            {
                var list = _service.GetAllLichSu();
                return Ok(new { success = true, data = list });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// GET: api/lichsu/khachhang/5
        /// Lấy lịch sử của khách hàng
        /// </summary>
        [HttpGet]
        [Route("khachhang/{maKH}")]
        public IHttpActionResult GetByKhachHang(int maKH)
        {
            try
            {
                var list = _service.GetLichSuByKhachHang(maKH);
                return Ok(new { success = true, data = list });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// GET: api/lichsu/phong/101
        /// Lấy lịch sử của phòng
        /// </summary>
        [HttpGet]
        [Route("phong/{maPhong}")]
        public IHttpActionResult GetByPhong(int maPhong)
        {
            try
            {
                var list = _service.GetLichSuByPhong(maPhong);
                return Ok(new { success = true, data = list });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// GET: api/lichsu/thongke
        /// Lấy thống kê loại giao dịch
        /// </summary>
        [HttpGet]
        [Route("thongke")]
        public IHttpActionResult GetThongKe()
        {
            try
            {
                var thongKe = _service.ThongKeLoaiGiaoDich();
                return Ok(new { success = true, data = thongKe });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// POST: api/lichsu
        /// Thêm lịch sử giao dịch
        /// Body:
        /// {
        ///   "loaiGiaoDich": "Đặt phòng",
        ///   "noiDung": "Khách đặt phòng 101",
        ///   "maPhong": 101,
        ///   "maKH": 1
        /// }
        /// </summary>
        [HttpPost]
        [Route("")]
        public IHttpActionResult Add(LichSu lichSu)
        {
            try
            {
                if (lichSu == null)
                    return BadRequest("Dữ liệu lịch sử không hợp lệ");

                bool result = _service.AddLichSu(lichSu);
                return Ok(new { success = result, message = result ? "Thêm lịch sử thành công" : "Thêm thất bại" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// DELETE: api/lichsu/5
        /// Xóa lịch sử
        /// </summary>
        [HttpDelete]
        [Route("{id}")]
        public IHttpActionResult Delete(int id)
        {
            try
            {
                bool result = _service.DeleteLichSu(id);
                return Ok(new { success = result, message = result ? "Xóa lịch sử thành công" : "Xóa thất bại" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
