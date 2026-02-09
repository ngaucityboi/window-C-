using System;
using System.Collections.Generic;
using System.Web.Http;
using KhachSan.Models;
using KhachSan.Services;
using KhachSan.Data;

namespace KhachSan.Api.Controllers
{
    [RoutePrefix("api/datphong")]
    public class DatPhongController : ApiController
    {
        private DatPhongService _service;

        public DatPhongController()
        {
            _service = new DatPhongService(new DatabaseConnection());
        }

        /// <summary>
        /// GET: api/datphong
        /// Lấy danh sách tất cả đơn đặt phòng
        /// </summary>
        [HttpGet]
        [Route("")]
        public IHttpActionResult GetAll()
        {
            try
            {
                var list = _service.GetAllDatPhong();
                return Ok(new { success = true, data = list });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// GET: api/datphong/5
        /// Lấy đơn đặt phòng theo ID
        /// </summary>
        [HttpGet]
        [Route("{id}")]
        public IHttpActionResult GetById(int id)
        {
            try
            {
                var dp = _service.GetDatPhongById(id);
                if (dp == null)
                    return NotFound();

                return Ok(new { success = true, data = dp });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// GET: api/datphong/khachhang/5
        /// Lấy danh sách đặt phòng của khách hàng
        /// </summary>
        [HttpGet]
        [Route("khachhang/{maKH}")]
        public IHttpActionResult GetByKhachHang(int maKH)
        {
            try
            {
                var list = _service.GetDatPhongByKhachHang(maKH);
                return Ok(new { success = true, data = list });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// POST: api/datphong
        /// Đặt phòng mới
        /// Body: 
        /// {
        ///   "maKH": 1,
        ///   "maPhong": 101,
        ///   "ngayDen": "2026-02-05",
        ///   "gioDen": "14:00:00",
        ///   "ngayDi": "2026-02-07",
        ///   "gioDi": "12:00:00",
        ///   "loaiThue": "Theo ngày",
        ///   "tienCoc": 500000
        /// }
        /// </summary>
        [HttpPost]
        [Route("")]
        public IHttpActionResult DatPhongMoi(DatPhong datPhong)
        {
            try
            {
                if (datPhong == null)
                    return BadRequest("Dữ liệu đặt phòng không hợp lệ");

                bool result = _service.DatPhongMoi(datPhong);
                return Ok(new { success = result, message = result ? "Đặt phòng thành công" : "Đặt phòng thất bại" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// PUT: api/datphong/5/huy
        /// Hủy đặt phòng
        /// </summary>
        [HttpPut]
        [Route("{id}/huy")]
        public IHttpActionResult HuyDatPhong(int id)
        {
            try
            {
                bool result = _service.HuyDatPhong(id);
                return Ok(new { success = result, message = result ? "Hủy đặt phòng thành công" : "Hủy thất bại" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// PUT: api/datphong/5/xacnhan
        /// Xác nhận đặt phòng
        /// </summary>
        [HttpPut]
        [Route("{id}/xacnhan")]
        public IHttpActionResult XacNhanDatPhong(int id)
        {
            try
            {
                bool result = _service.XacNhanDatPhong(id);
                return Ok(new { success = result, message = result ? "Xác nhận đặt phòng thành công" : "Xác nhận thất bại" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// POST: api/datphong/tinhtiencoc
        /// Tính tiền cọc
        /// Body: 
        /// {
        ///   "maPhong": 101,
        ///   "loaiThue": "Theo ngày",
        ///   "soGio": null,
        ///   "soDem": null
        /// }
        /// </summary>
        [HttpPost]
        [Route("tinhtiencoc")]
        public IHttpActionResult TinhTienCoc([FromBody] dynamic data)
        {
            try
            {
                int maPhong = data.maPhong;
                string loaiThue = data.loaiThue;
                int? soGio = data.soGio;
                int? soDem = data.soDem;

                decimal tien = _service.TinhTienCoc(maPhong, loaiThue, soGio, soDem);
                return Ok(new { success = true, tienCoc = tien });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
