using System;
using System.Collections.Generic;
using System.Web.Http;
using KhachSan.Models;
using KhachSan.Services;
using KhachSan.Data;

namespace KhachSan.Api.Controllers
{
    [RoutePrefix("api/nhanphong")]
    public class NhanPhongController : ApiController
    {
        private NhanPhongService _service;

        public NhanPhongController()
        {
            _service = new NhanPhongService(new DatabaseConnection());
        }

        /// <summary>
        /// GET: api/nhanphong
        /// Lấy danh sách tất cả nhận phòng
        /// </summary>
        [HttpGet]
        [Route("")]
        public IHttpActionResult GetAll()
        {
            try
            {
                var list = _service.GetAllNhanPhong();
                return Ok(new { success = true, data = list });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// GET: api/nhanphong/5
        /// Lấy nhận phòng theo ID
        /// </summary>
        [HttpGet]
        [Route("{id}")]
        public IHttpActionResult GetById(int id)
        {
            try
            {
                var np = _service.GetNhanPhongById(id);
                if (np == null)
                    return NotFound();

                return Ok(new { success = true, data = np });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// GET: api/nhanphong/khachhang/5
        /// Lấy danh sách nhận phòng của khách hàng
        /// </summary>
        [HttpGet]
        [Route("khachhang/{maKH}")]
        public IHttpActionResult GetByKhachHang(int maKH)
        {
            try
            {
                var list = _service.GetNhanPhongByKhachHang(maKH);
                return Ok(new { success = true, data = list });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// POST: api/nhanphong
        /// Nhận phòng
        /// Body:
        /// {
        ///   "maPhong": 101,
        ///   "maKH": 1,
        ///   "loaiNhanPhong": "Nhận phòng",
        ///   "loaiThue": "Theo ngày",
        ///   "soGio": null,
        ///   "soDem": 1,
        ///   "maDatPhong": 1
        /// }
        /// </summary>
        [HttpPost]
        [Route("")]
        public IHttpActionResult NhanPhong(NhanPhong nhanPhong)
        {
            try
            {
                if (nhanPhong == null)
                    return BadRequest("Dữ liệu nhận phòng không hợp lệ");

                bool result = _service.NhanPhong(nhanPhong);
                return Ok(new { success = result, message = result ? "Nhận phòng thành công" : "Nhận phòng thất bại" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// PUT: api/nhanphong/5
        /// Cập nhật nhận phòng
        /// </summary>
        [HttpPut]
        [Route("{id}")]
        public IHttpActionResult Update(int id, NhanPhong nhanPhong)
        {
            try
            {
                if (nhanPhong == null)
                    return BadRequest("Dữ liệu nhận phòng không hợp lệ");

                nhanPhong.MaNhanPhong = id;
                bool result = _service.UpdateNhanPhong(nhanPhong);
                return Ok(new { success = result, message = result ? "Cập nhật nhận phòng thành công" : "Cập nhật thất bại" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// DELETE: api/nhanphong/5
        /// Xóa nhận phòng
        /// </summary>
        [HttpDelete]
        [Route("{id}")]
        public IHttpActionResult Delete(int id)
        {
            try
            {
                bool result = _service.DeleteNhanPhong(id);
                return Ok(new { success = result, message = result ? "Xóa nhận phòng thành công" : "Xóa thất bại" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
