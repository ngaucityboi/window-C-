using System;
using System.Collections.Generic;
using System.Web.Http;
using KhachSan.Models;
using KhachSan.Services;
using KhachSan.Data;

namespace KhachSan.Api.Controllers
{
    [RoutePrefix("api/khachhang")]
    public class KhachHangController : ApiController
    {
        private KhachHangService _service;

        public KhachHangController()
        {
            _service = new KhachHangService(new DatabaseConnection());
        }

        /// <summary>
        /// GET: api/khachhang
        /// Lấy danh sách tất cả khách hàng
        /// </summary>
        [HttpGet]
        [Route("")]
        public IHttpActionResult GetAll()
        {
            try
            {
                var list = _service.GetAllKhachHang();
                return Ok(new { success = true, data = list });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// GET: api/khachhang/5
        /// Lấy khách hàng theo ID
        /// </summary>
        [HttpGet]
        [Route("{id}")]
        public IHttpActionResult GetById(int id)
        {
            try
            {
                var kh = _service.GetKhachHangById(id);
                if (kh == null)
                    return NotFound();

                return Ok(new { success = true, data = kh });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// POST: api/khachhang
        /// Thêm khách hàng mới
        /// Body: { "tenKH": "Nguyễn Văn A", "sDT": "0123456789" }
        /// </summary>
        [HttpPost]
        [Route("")]
        public IHttpActionResult Add(KhachHang khachHang)
        {
            try
            {
                if (khachHang == null)
                    return BadRequest("Dữ liệu khách hàng không hợp lệ");

                bool result = _service.AddKhachHang(khachHang);
                return Ok(new { success = result, message = result ? "Thêm khách hàng thành công" : "Thêm khách hàng thất bại" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// PUT: api/khachhang/5
        /// Cập nhật khách hàng
        /// </summary>
        [HttpPut]
        [Route("{id}")]
        public IHttpActionResult Update(int id, KhachHang khachHang)
        {
            try
            {
                if (khachHang == null)
                    return BadRequest("Dữ liệu khách hàng không hợp lệ");

                khachHang.MaKH = id;
                bool result = _service.UpdateKhachHang(khachHang);
                return Ok(new { success = result, message = result ? "Cập nhật khách hàng thành công" : "Cập nhật thất bại" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// DELETE: api/khachhang/5
        /// Xóa khách hàng
        /// </summary>
        [HttpDelete]
        [Route("{id}")]
        public IHttpActionResult Delete(int id)
        {
            try
            {
                bool result = _service.DeleteKhachHang(id);
                return Ok(new { success = result, message = result ? "Xóa khách hàng thành công" : "Xóa thất bại" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
