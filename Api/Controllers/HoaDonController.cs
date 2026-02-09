using System;
using System.Collections.Generic;
using System.Web.Http;
using KhachSan.Models;
using KhachSan.Services;
using KhachSan.Data;

namespace KhachSan.Api.Controllers
{
    [RoutePrefix("api/hoadon")]
    public class HoaDonController : ApiController
    {
        private HoaDonService _service;

        public HoaDonController()
        {
            _service = new HoaDonService(new DatabaseConnection());
        }

        /// <summary>
        /// GET: api/hoadon
        /// Lấy danh sách tất cả hóa đơn
        /// </summary>
        [HttpGet]
        [Route("")]
        public IHttpActionResult GetAllHoaDon()
        {
            try
            {
                List<HoaDon> hoaDons = _service.GetAllHoaDon();
                return Ok(new { success = true, data = hoaDons });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// GET: api/hoadon/{id}
        /// Lấy hóa đơn theo ID
        /// </summary>
        [HttpGet]
        [Route("{id}")]
        public IHttpActionResult GetHoaDonById(int id)
        {
            try
            {
                HoaDon hoaDon = _service.GetHoaDonById(id);
                if (hoaDon == null)
                    return NotFound();

                return Ok(new { success = true, data = hoaDon });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// GET: api/hoadon/traphong/{maTraPhong}
        /// Lấy hóa đơn theo mã trả phòng
        /// </summary>
        [HttpGet]
        [Route("traphong/{maTraPhong}")]
        public IHttpActionResult GetByTraPhong(int maTraPhong)
        {
            try
            {
                HoaDon hoaDon = _service.GetHoaDonByMaTraPhong(maTraPhong);
                if (hoaDon == null)
                    return NotFound();

                return Ok(new { success = true, data = hoaDon });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// GET: api/hoadon/khachhang/{maKH}
        /// Lấy danh sách hóa đơn theo khách hàng
        /// </summary>
        [HttpGet]
        [Route("khachhang/{maKH}")]
        public IHttpActionResult GetByKhachHang(int maKH)
        {
            try
            {
                List<HoaDon> hoaDons = _service.GetHoaDonByKhachHang(maKH);
                return Ok(new { success = true, data = hoaDons });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// POST: api/hoadon/taohoadon/{maTraPhong}
        /// Tạo hóa đơn từ thông tin trả phòng
        /// </summary>
        [HttpPost]
        [Route("taohoadon/{maTraPhong}")]
        public IHttpActionResult TaoHoaDon(int maTraPhong)
        {
            try
            {
                HoaDon hoaDon = _service.TaoHoaDon(maTraPhong);
                return Ok(new { success = true, data = hoaDon });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// POST: api/hoadon/save
        /// Lưu hóa đơn vào database
        /// </summary>
        [HttpPost]
        [Route("save")]
        public IHttpActionResult SaveHoaDon([FromBody] HoaDon hoaDon)
        {
            try
            {
                bool result = _service.SaveHoaDon(hoaDon);
                if (result)
                    return Ok(new { success = true, message = "Lưu hóa đơn thành công" });

                return BadRequest("Không thể lưu hóa đơn");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// PUT: api/hoadon/{id}
        /// Cập nhật hóa đơn
        /// </summary>
        [HttpPut]
        [Route("{id}")]
        public IHttpActionResult UpdateHoaDon(int id, [FromBody] HoaDon hoaDon)
        {
            try
            {
                hoaDon.MaHoaDon = id;
                bool result = _service.UpdateHoaDon(hoaDon);
                if (result)
                    return Ok(new { success = true, message = "Cập nhật hóa đơn thành công" });

                return BadRequest("Không thể cập nhật hóa đơn");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// POST: api/hoadon/thanhtoan/{id}
        /// Xác nhận thanh toán hóa đơn
        /// </summary>
        [HttpPost]
        [Route("thanhtoan/{id}")]
        public IHttpActionResult MarkAsPaid(int id)
        {
            try
            {
                bool result = _service.MarkAsPaid(id);
                if (result)
                    return Ok(new { success = true, message = "Xác nhận thanh toán thành công" });

                return BadRequest("Không thể xác nhận thanh toán");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// GET: api/hoadon/chuathanhtoan
        /// Lấy danh sách hóa đơn chưa thanh toán
        /// </summary>
        [HttpGet]
        [Route("chuathanhtoan")]
        public IHttpActionResult GetUnpaidInvoices()
        {
            try
            {
                List<HoaDon> hoaDons = _service.GetUnpaidInvoices();
                return Ok(new { success = true, data = hoaDons });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// DELETE: api/hoadon/{id}
        /// Xóa hóa đơn
        /// </summary>
        [HttpDelete]
        [Route("{id}")]
        public IHttpActionResult DeleteHoaDon(int id)
        {
            try
            {
                bool result = _service.DeleteHoaDon(id);
                if (result)
                    return Ok(new { success = true, message = "Xóa hóa đơn thành công" });

                return BadRequest("Không thể xóa hóa đơn");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
