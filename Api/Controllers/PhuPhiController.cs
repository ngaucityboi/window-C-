using System;
using System.Collections.Generic;
using System.Web.Http;
using KhachSan.Models;
using KhachSan.Services;
using KhachSan.Data;

namespace KhachSan.Api.Controllers
{
    [RoutePrefix("api/phuphi")]
    public class PhuPhiController : ApiController
    {
        private PhuPhiService _service;

        public PhuPhiController()
        {
            _service = new PhuPhiService(new DatabaseConnection());
        }

        /// <summary>
        /// GET: api/phuphi
        /// Lấy danh sách tất cả phụ phí
        /// </summary>
        [HttpGet]
        [Route("")]
        public IHttpActionResult GetAll()
        {
            try
            {
                var list = _service.GetAllPhuPhi();
                return Ok(new { success = true, data = list });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// GET: api/phuphi/5
        /// Lấy phụ phí theo ID
        /// </summary>
        [HttpGet]
        [Route("{id}")]
        public IHttpActionResult GetById(int id)
        {
            try
            {
                var pp = _service.GetPhuPhiById(id);
                if (pp == null)
                    return NotFound();

                return Ok(new { success = true, data = pp });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// POST: api/phuphi
        /// Thêm phụ phí mới
        /// Body: { "tenPhuPhi": "WiFi", "donGia": 50000 }
        /// </summary>
        [HttpPost]
        [Route("")]
        public IHttpActionResult Add(PhuPhi phuPhi)
        {
            try
            {
                if (phuPhi == null)
                    return BadRequest("Dữ liệu phụ phí không hợp lệ");

                bool result = _service.AddPhuPhi(phuPhi);
                return Ok(new { success = result, message = result ? "Thêm phụ phí thành công" : "Thêm thất bại" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// PUT: api/phuphi/5
        /// Cập nhật phụ phí
        /// </summary>
        [HttpPut]
        [Route("{id}")]
        public IHttpActionResult Update(int id, PhuPhi phuPhi)
        {
            try
            {
                if (phuPhi == null)
                    return BadRequest("Dữ liệu phụ phí không hợp lệ");

                phuPhi.MaPhuPhi = id;
                bool result = _service.UpdatePhuPhi(phuPhi);
                return Ok(new { success = result, message = result ? "Cập nhật phụ phí thành công" : "Cập nhật thất bại" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// DELETE: api/phuphi/5
        /// Xóa phụ phí
        /// </summary>
        [HttpDelete]
        [Route("{id}")]
        public IHttpActionResult Delete(int id)
        {
            try
            {
                bool result = _service.DeletePhuPhi(id);
                return Ok(new { success = result, message = result ? "Xóa phụ phí thành công" : "Xóa thất bại" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
