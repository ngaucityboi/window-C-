using System;
using System.Collections.Generic;
using System.Web.Http;
using KhachSan.Models;
using KhachSan.Services;
using KhachSan.Data;

namespace KhachSan.Api.Controllers
{
    [RoutePrefix("api/loaiphong")]
    public class LoaiPhongController : ApiController
    {
        private LoaiPhongService _service;

        public LoaiPhongController()
        {
            _service = new LoaiPhongService(new DatabaseConnection());
        }

        /// <summary>
        /// GET: api/loaiphong
        /// Lấy danh sách tất cả loại phòng
        /// </summary>
        [HttpGet]
        [Route("")]
        public IHttpActionResult GetAll()
        {
            try
            {
                var list = _service.GetAllLoaiPhong();
                return Ok(new { success = true, data = list });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// GET: api/loaiphong/5
        /// Lấy loại phòng theo ID
        /// </summary>
        [HttpGet]
        [Route("{id}")]
        public IHttpActionResult GetById(int id)
        {
            try
            {
                var lp = _service.GetLoaiPhongById(id);
                if (lp == null)
                    return NotFound();

                return Ok(new { success = true, data = lp });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// POST: api/loaiphong
        /// Thêm loại phòng mới
        /// Body:
        /// {
        ///   "tenLoai": "Phòng đơn",
        ///   "giaGio": 100000,
        ///   "giaNgay": 500000,
        ///   "giaDem": 400000,
        ///   "mucPhuPhiQuaGio": 50000,
        ///   "moTa": "Phòng tiện nghi cơ bản"
        /// }
        /// </summary>
        [HttpPost]
        [Route("")]
        public IHttpActionResult Add(LoaiPhong loaiPhong)
        {
            try
            {
                if (loaiPhong == null)
                    return BadRequest("Dữ liệu loại phòng không hợp lệ");

                bool result = _service.AddLoaiPhong(loaiPhong);
                return Ok(new { success = result, message = result ? "Thêm loại phòng thành công" : "Thêm thất bại" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// PUT: api/loaiphong/5
        /// Cập nhật loại phòng
        /// </summary>
        [HttpPut]
        [Route("{id}")]
        public IHttpActionResult Update(int id, LoaiPhong loaiPhong)
        {
            try
            {
                if (loaiPhong == null)
                    return BadRequest("Dữ liệu loại phòng không hợp lệ");

                loaiPhong.MaLoai = id;
                bool result = _service.UpdateLoaiPhong(loaiPhong);
                return Ok(new { success = result, message = result ? "Cập nhật loại phòng thành công" : "Cập nhật thất bại" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// DELETE: api/loaiphong/5
        /// Xóa loại phòng
        /// </summary>
        [HttpDelete]
        [Route("{id}")]
        public IHttpActionResult Delete(int id)
        {
            try
            {
                bool result = _service.DeleteLoaiPhong(id);
                return Ok(new { success = result, message = result ? "Xóa loại phòng thành công" : "Xóa thất bại" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
