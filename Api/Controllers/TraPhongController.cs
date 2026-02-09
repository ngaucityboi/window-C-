using System;
using System.Collections.Generic;
using System.Web.Http;
using KhachSan.Models;
using KhachSan.Services;
using KhachSan.Data;

namespace KhachSan.Api.Controllers
{
    [RoutePrefix("api/traphong")]
    public class TraPhongController : ApiController
    {
        private TraPhongService _service;

        public TraPhongController()
        {
            _service = new TraPhongService(new DatabaseConnection());
        }

        /// <summary>
        /// GET: api/traphong
        /// Lấy danh sách tất cả trả phòng
        /// </summary>
        [HttpGet]
        [Route("")]
        public IHttpActionResult GetAll()
        {
            try
            {
                var list = _service.GetAllTraPhong();
                return Ok(new { success = true, data = list });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// GET: api/traphong/5
        /// Lấy trả phòng theo ID
        /// </summary>
        [HttpGet]
        [Route("{id}")]
        public IHttpActionResult GetById(int id)
        {
            try
            {
                var tp = _service.GetTraPhongById(id);
                if (tp == null)
                    return NotFound();

                return Ok(new { success = true, data = tp });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// POST: api/traphong
        /// Trả phòng (tính tiền tự động)
        /// Body:
        /// {
        ///   "maNhanPhong": 1,
        ///   "chiTietPhuPhis": [
        ///     {
        ///       "maPhuPhi": 1,
        ///       "soLuong": 2
        ///     }
        ///   ]
        /// }
        /// </summary>
        [HttpPost]
        [Route("")]
        public IHttpActionResult TraPhong([FromBody] dynamic data)
        {
            try
            {
                int maNhanPhong = data.maNhanPhong;
                List<ChiTietPhuPhi> chiTietPhuPhis = null;

                if (data.chiTietPhuPhis != null)
                {
                    chiTietPhuPhis = new List<ChiTietPhuPhi>();
                    foreach (var item in data.chiTietPhuPhis)
                    {
                        chiTietPhuPhis.Add(new ChiTietPhuPhi
                        {
                            MaPhuPhi = item.maPhuPhi,
                            SoLuong = item.soLuong
                        });
                    }
                }

                bool result = _service.TraPhong(maNhanPhong, chiTietPhuPhis);
                return Ok(new { success = result, message = result ? "Trả phòng thành công" : "Trả phòng thất bại" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// POST: api/traphong/tinhtienhang
        /// Tính tiền phòng
        /// Body: { "maNhanPhong": 1 }
        /// </summary>
        [HttpPost]
        [Route("tinhtienhang")]
        public IHttpActionResult TinhTienPhong([FromBody] dynamic data)
        {
            try
            {
                int maNhanPhong = data.maNhanPhong;
                decimal tien = _service.TinhTienPhong(maNhanPhong);
                return Ok(new { success = true, tienPhong = tien });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// PUT: api/traphong/5
        /// Cập nhật trả phòng
        /// </summary>
        [HttpPut]
        [Route("{id}")]
        public IHttpActionResult Update(int id, TraPhong traPhong)
        {
            try
            {
                if (traPhong == null)
                    return BadRequest("Dữ liệu trả phòng không hợp lệ");

                traPhong.MaTraPhong = id;
                bool result = _service.UpdateTraPhong(traPhong);
                return Ok(new { success = result, message = result ? "Cập nhật trả phòng thành công" : "Cập nhật thất bại" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// DELETE: api/traphong/5
        /// Xóa trả phòng
        /// </summary>
        [HttpDelete]
        [Route("{id}")]
        public IHttpActionResult Delete(int id)
        {
            try
            {
                bool result = _service.DeleteTraPhong(id);
                return Ok(new { success = result, message = result ? "Xóa trả phòng thành công" : "Xóa thất bại" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
