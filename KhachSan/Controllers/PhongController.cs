using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using KhachSan.Models;
using KhachSan.Services;
using KhachSan.Data;

namespace KhachSan.Controllers
{
    [Route("api/phong")]
    public class PhongController : ControllerBase
    {
        private PhongService _service;

        public PhongController()
        {
            _service = new PhongService(new DatabaseConnection());
        }

        /// <summary>
        /// GET: api/phong
        /// Lấy danh sách tất cả phòng
        /// </summary>
        [HttpGet]
        [Route("")]
        public IActionResult GetAll()
        {
            try
            {
                var list = _service.GetAllPhong();
                return Ok(new { success = true, data = list });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// GET: api/phong/5
        /// Lấy phòng theo ID
        /// </summary>
        [HttpGet]
        [Route("{id}")]
        public IActionResult GetById(int id)
        {
            try
            {
                var phong = _service.GetPhongById(id);
                if (phong == null)
                    return NotFound();

                return Ok(new { success = true, data = phong });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// GET: api/phong/trong
        /// Lấy danh sách phòng trống
        /// </summary>
        [HttpGet]
        [Route("trong")]
        public IActionResult GetPhongTrong()
        {
            try
            {
                var list = _service.GetPhongTrong();
                return Ok(new { success = true, data = list, count = list.Count });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// GET: api/phong/dangsudung
        /// Lấy danh sách phòng đang sử dụng
        /// </summary>
        [HttpGet]
        [Route("dangsudung")]
        public IActionResult GetPhongDangSuDung()
        {
            try
            {
                var list = _service.GetPhongDangSuDung();
                return Ok(new { success = true, data = list, count = list.Count });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// GET: api/phong/thongke
        /// Lấy thống kê phòng
        /// </summary>
        [HttpGet]
        [Route("thongke")]
        public IActionResult GetThongKe()
        {
            try
            {
                var thongKe = new
                {
                    tongPhong = _service.GetAllPhong().Count,
                    phongTrong = _service.GetSoLuongPhongTrong(),
                    phongDangSuDung = _service.GetPhongDangSuDung().Count,
                    tyLePhongTrong = _service.GetTyLePhongTrong()
                };
                return Ok(new { success = true, data = thongKe });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// POST: api/phong
        /// Thêm phòng mới
        /// Body: { "soPhong": "101", "maLoai": 1, "trangThai": "Trống" }
        /// </summary>
        [HttpPost]
        [Route("")]
        public IActionResult Add(Phong phong)
        {
            try
            {
                if (phong == null)
                    return BadRequest("Dữ liệu phòng không hợp lệ");

                bool result = _service.AddPhong(phong);
                return Ok(new { success = result, message = result ? "Thêm phòng thành công" : "Thêm phòng thất bại" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// PUT: api/phong/5
        /// Cập nhật phòng
        /// </summary>
        [HttpPut]
        [Route("{id}")]
        public IActionResult Update(int id, Phong phong)
        {
            try
            {
                if (phong == null)
                    return BadRequest("Dữ liệu phòng không hợp lệ");

                phong.MaPhong = id;
                bool result = _service.UpdatePhong(phong);
                return Ok(new { success = result, message = result ? "Cập nhật phòng thành công" : "Cập nhật thất bại" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// PATCH: api/phong/5/trangthai
        /// Cập nhật trạng thái phòng
        /// Body: { "trangThai": "Đang sử dụng" }
        /// </summary>
        [HttpPatch]
        [Route("{id}/trangthai")]
        public IActionResult UpdateTrangThai(int id, [FromBody] dynamic data)
        {
            try
            {
                string trangThai = data.trangThai;
                bool result = _service.UpdateTrangThaiPhong(id, trangThai);
                return Ok(new { success = result, message = result ? "Cập nhật trạng thái thành công" : "Cập nhật thất bại" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// DELETE: api/phong/5
        /// Xóa phòng
        /// </summary>
        [HttpDelete]
        [Route("{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                bool result = _service.DeletePhong(id);
                return Ok(new { success = result, message = result ? "Xóa phòng thành công" : "Xóa thất bại" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}

