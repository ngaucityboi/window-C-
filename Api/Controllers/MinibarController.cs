using System;
using System.Collections.Generic;
using System.Web.Http;
using KhachSan.Models;
using KhachSan.Services;
using KhachSan.Data;

namespace KhachSan.Api.Controllers
{
    [RoutePrefix("api/minibar")]
    public class MinibarController : ApiController
    {
        private MinibarService _service;

        public MinibarController()
        {
            _service = new MinibarService(new DatabaseConnection());
        }

        /// <summary>
        /// GET: api/minibar
        /// Lấy danh sách tất cả minibar
        /// </summary>
        [HttpGet]
        [Route("")]
        public IHttpActionResult GetAllMinibar()
        {
            try
            {
                List<Minibar> minibars = _service.GetAllMinibar();
                return Ok(new { success = true, data = minibars });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// GET: api/minibar/{id}
        /// Lấy minibar theo ID
        /// </summary>
        [HttpGet]
        [Route("{id}")]
        public IHttpActionResult GetMinibarById(int id)
        {
            try
            {
                Minibar minibar = _service.GetMinibarById(id);
                if (minibar == null)
                    return NotFound();

                return Ok(new { success = true, data = minibar });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// GET: api/minibar/phong/{maPhong}
        /// Lấy minibar theo mã phòng
        /// </summary>
        [HttpGet]
        [Route("phong/{maPhong}")]
        public IHttpActionResult GetMinibarByPhong(int maPhong)
        {
            try
            {
                Minibar minibar = _service.GetMinibarByPhong(maPhong);
                if (minibar == null)
                    return NotFound();

                return Ok(new { success = true, data = minibar });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// POST: api/minibar
        /// Thêm minibar cho phòng
        /// Body: { "maPhong": 101, "tenMinibar": "Minibar Phòng 101" }
        /// </summary>
        [HttpPost]
        [Route("")]
        public IHttpActionResult AddMinibar([FromBody] Minibar minibar)
        {
            try
            {
                bool result = _service.AddMinibar(minibar);
                if (result)
                    return Ok(new { success = true, message = "Thêm minibar thành công" });

                return BadRequest("Không thể thêm minibar");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// POST: api/minibar/chiTiet
        /// Thêm chi tiết minibar (đồ uống/ăn đã sử dụng)
        /// Body: { "maMinibar": 1, "maNhanPhong": 5, "tenHangHoa": "Nước cam", "soLuong": 2, "gia": 50000 }
        /// </summary>
        [HttpPost]
        [Route("chiTiet")]
        public IHttpActionResult AddChiTietMinibar([FromBody] ChiTietMinibar chiTiet)
        {
            try
            {
                bool result = _service.AddChiTietMinibar(chiTiet);
                if (result)
                    return Ok(new { success = true, message = "Thêm chi tiết minibar thành công" });

                return BadRequest("Không thể thêm chi tiết minibar");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// GET: api/minibar/tongtien/{maNhanPhong}
        /// Lấy tổng tiền minibar theo mã nhận phòng
        /// </summary>
        [HttpGet]
        [Route("tongtien/{maNhanPhong}")]
        public IHttpActionResult GetTongTienMinibar(int maNhanPhong)
        {
            try
            {
                decimal tongTien = _service.GetTongTienMinibar(maNhanPhong);
                return Ok(new { success = true, data = tongTien });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// GET: api/minibar/chiTiet/{maNhanPhong}
        /// Lấy danh sách chi tiết minibar theo mã nhận phòng
        /// </summary>
        [HttpGet]
        [Route("chiTiet/{maNhanPhong}")]
        public IHttpActionResult GetChiTietMinibar(int maNhanPhong)
        {
            try
            {
                List<ChiTietMinibar> chiTiets = _service.GetChiTietMinibarByNhanPhong(maNhanPhong);
                return Ok(new { success = true, data = chiTiets });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
