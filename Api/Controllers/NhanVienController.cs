using System;
using System.Collections.Generic;
using System.Web.Http;
using KhachSan.Models;
using KhachSan.Services;
using KhachSan.Data;

namespace KhachSan.Api.Controllers
{
    [RoutePrefix("api/nhanvien")]
    public class NhanVienController : ApiController
    {
        private NhanVienService _service;

        public NhanVienController()
        {
            _service = new NhanVienService(new DatabaseConnection());
        }

        /// <summary>
        /// GET: api/nhanvien
        /// Lấy danh sách tất cả nhân viên
        /// </summary>
        [HttpGet]
        [Route("")]
        public IHttpActionResult GetAllNhanVien()
        {
            try
            {
                List<NhanVien> nhanViens = _service.GetAllNhanVien();
                return Ok(new { success = true, data = nhanViens });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// GET: api/nhanvien/{id}
        /// Lấy nhân viên theo ID
        /// </summary>
        [HttpGet]
        [Route("{id}")]
        public IHttpActionResult GetNhanVienById(int id)
        {
            try
            {
                NhanVien nhanVien = _service.GetNhanVienById(id);
                if (nhanVien == null)
                    return NotFound();

                return Ok(new { success = true, data = nhanVien });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// GET: api/nhanvien/chucvu/{chucvu}
        /// Lấy danh sách nhân viên theo chức vụ
        /// </summary>
        [HttpGet]
        [Route("chucvu/{chucvu}")]
        public IHttpActionResult GetByChucVu(string chucvu)
        {
            try
            {
                List<NhanVien> nhanViens = _service.GetNhanVienByChucVu(chucvu);
                return Ok(new { success = true, data = nhanViens });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// POST: api/nhanvien
        /// Thêm nhân viên mới
        /// Body: { "hoTen": "Nguyễn Văn A", "chucvu": "Lễ tân", "sdt": "0123456789", "email": "a@hotel.com", "luongCoBan": 5000000 }
        /// </summary>
        [HttpPost]
        [Route("")]
        public IHttpActionResult AddNhanVien([FromBody] NhanVien nhanVien)
        {
            try
            {
                bool result = _service.AddNhanVien(nhanVien);
                if (result)
                    return Ok(new { success = true, message = "Thêm nhân viên thành công" });

                return BadRequest("Không thể thêm nhân viên");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// PUT: api/nhanvien/{id}
        /// Cập nhật nhân viên
        /// </summary>
        [HttpPut]
        [Route("{id}")]
        public IHttpActionResult UpdateNhanVien(int id, [FromBody] NhanVien nhanVien)
        {
            try
            {
                nhanVien.MaNhanVien = id;
                bool result = _service.UpdateNhanVien(nhanVien);
                if (result)
                    return Ok(new { success = true, message = "Cập nhật nhân viên thành công" });

                return BadRequest("Không thể cập nhật nhân viên");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// DELETE: api/nhanvien/{id}
        /// Xóa nhân viên
        /// </summary>
        [HttpDelete]
        [Route("{id}")]
        public IHttpActionResult DeleteNhanVien(int id)
        {
            try
            {
                bool result = _service.DeleteNhanVien(id);
                if (result)
                    return Ok(new { success = true, message = "Xóa nhân viên thành công" });

                return BadRequest("Không thể xóa nhân viên");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// GET: api/nhanvien/active/list
        /// Lấy danh sách nhân viên đang hoạt động
        /// </summary>
        [HttpGet]
        [Route("active/list")]
        public IHttpActionResult GetActiveNhanVien()
        {
            try
            {
                List<NhanVien> nhanViens = _service.GetAllActiveNhanVien();
                return Ok(new { success = true, data = nhanViens });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
