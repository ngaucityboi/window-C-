using System;
using System.Collections.Generic;
using System.Web.Http;
using KhachSan.Models;
using KhachSan.Services;
using KhachSan.Data;

namespace KhachSan.Api.Controllers
{
    [RoutePrefix("api/damagereport")]
    public class DamageReportController : ApiController
    {
        private DamageReportService _service;

        public DamageReportController()
        {
            _service = new DamageReportService(new DatabaseConnection());
        }

        /// <summary>
        /// GET: api/damagereport
        /// Lấy danh sách tất cả báo cáo hư hỏng
        /// </summary>
        [HttpGet]
        [Route("")]
        public IHttpActionResult GetAllDamageReports()
        {
            try
            {
                List<DamageReport> reports = _service.GetAllDamageReports();
                return Ok(new { success = true, data = reports });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// GET: api/damagereport/{id}
        /// Lấy báo cáo hư hỏng theo ID
        /// </summary>
        [HttpGet]
        [Route("{id}")]
        public IHttpActionResult GetDamageReportById(int id)
        {
            try
            {
                DamageReport report = _service.GetDamageReportById(id);
                if (report == null)
                    return NotFound();

                return Ok(new { success = true, data = report });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// GET: api/damagereport/phong/{maPhong}
        /// Lấy danh sách báo cáo hư hỏng theo phòng
        /// </summary>
        [HttpGet]
        [Route("phong/{maPhong}")]
        public IHttpActionResult GetByPhong(int maPhong)
        {
            try
            {
                List<DamageReport> reports = _service.GetDamageReportsByPhong(maPhong);
                return Ok(new { success = true, data = reports });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// POST: api/damagereport
        /// Thêm báo cáo hư hỏng mới
        /// Body: { "maPhong": 101, "maNhanPhong": 5, "noiDungHuHong": "Cửa phòng tắc", "mucDo": "Trung bình", "chiPhiSuaChua": 200000, "maNhanVienBaoCao": 2 }
        /// </summary>
        [HttpPost]
        [Route("")]
        public IHttpActionResult AddDamageReport([FromBody] DamageReport report)
        {
            try
            {
                bool result = _service.AddDamageReport(report);
                if (result)
                    return Ok(new { success = true, message = "Thêm báo cáo hư hỏng thành công" });

                return BadRequest("Không thể thêm báo cáo");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// PUT: api/damagereport/{id}
        /// Cập nhật báo cáo hư hỏng
        /// </summary>
        [HttpPut]
        [Route("{id}")]
        public IHttpActionResult UpdateDamageReport(int id, [FromBody] DamageReport report)
        {
            try
            {
                report.MaBaoCaoHuHong = id;
                bool result = _service.UpdateDamageReport(report);
                if (result)
                    return Ok(new { success = true, message = "Cập nhật báo cáo thành công" });

                return BadRequest("Không thể cập nhật báo cáo");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// DELETE: api/damagereport/{id}
        /// Xóa báo cáo hư hỏng
        /// </summary>
        [HttpDelete]
        [Route("{id}")]
        public IHttpActionResult DeleteDamageReport(int id)
        {
            try
            {
                bool result = _service.DeleteDamageReport(id);
                if (result)
                    return Ok(new { success = true, message = "Xóa báo cáo thành công" });

                return BadRequest("Không thể xóa báo cáo");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// GET: api/damagereport/unresolved
        /// Lấy danh sách báo cáo chưa sửa
        /// </summary>
        [HttpGet]
        [Route("unresolved")]
        public IHttpActionResult GetUnresolved()
        {
            try
            {
                List<DamageReport> reports = _service.GetUnresolvedDamageReports();
                return Ok(new { success = true, data = reports });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
