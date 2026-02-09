using System;
using System.Collections.Generic;
using System.Web.Http;
using KhachSan.Models;
using KhachSan.Services;
using KhachSan.Data;

namespace KhachSan.Api.Controllers
{
    [RoutePrefix("api/report")]
    public class ReportController : ApiController
    {
        private ReportService _service;

        public ReportController()
        {
            _service = new ReportService(new DatabaseConnection());
        }

        /// <summary>
        /// GET: api/report/doanhthu/ngay/{ngay}
        /// Lấy báo cáo doanh thu theo ngày (định dạng: yyyy-MM-dd)
        /// </summary>
        [HttpGet]
        [Route("doanhthu/ngay/{ngay}")]
        public IHttpActionResult GetDoanhThuNgay(string ngay)
        {
            try
            {
                DateTime date = DateTime.Parse(ngay);
                decimal doanhThu = _service.GetDoanhThuTheoNgay(date);
                return Ok(new { success = true, data = doanhThu, ngay = ngay });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// GET: api/report/doanhthu/thang/{thang}/{nam}
        /// Lấy báo cáo doanh thu theo tháng
        /// </summary>
        [HttpGet]
        [Route("doanhthu/thang/{thang}/{nam}")]
        public IHttpActionResult GetDoanhThuThang(int thang, int nam)
        {
            try
            {
                decimal doanhThu = _service.GetDoanhThuTheoThang(thang, nam);
                return Ok(new { success = true, data = doanhThu, thang = thang, nam = nam });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// POST: api/report/doanhthu/range
        /// Lấy báo cáo doanh thu trong khoảng thời gian
        /// Body: { "fromDate": "2024-02-01", "toDate": "2024-02-29" }
        /// </summary>
        [HttpPost]
        [Route("doanhthu/range")]
        public IHttpActionResult GetDoanhThuRange([FromBody] dynamic data)
        {
            try
            {
                DateTime fromDate = DateTime.Parse(data.fromDate);
                DateTime toDate = DateTime.Parse(data.toDate);
                
                decimal doanhThu = _service.GetDoanhThuTheoNgayRange(fromDate, toDate);
                int soPhong = _service.GetSoLuongPhongChoThue(fromDate, toDate);
                decimal trungBinh = _service.GetDoanhThuTrungBinh(fromDate, toDate);

                return Ok(new { 
                    success = true, 
                    data = new {
                        doanhThu = doanhThu,
                        soPhongChoThue = soPhong,
                        doanhThuTrungBinh = trungBinh
                    },
                    fromDate = fromDate.ToString("yyyy-MM-dd"),
                    toDate = toDate.ToString("yyyy-MM-dd")
                });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// GET: api/report/hoadon/range/{fromDate}/{toDate}
        /// Lấy danh sách chi tiết hóa đơn trong khoảng thời gian
        /// </summary>
        [HttpGet]
        [Route("hoadon/range/{fromDate}/{toDate}")]
        public IHttpActionResult GetHoaDonRange(string fromDate, string toDate)
        {
            try
            {
                DateTime from = DateTime.Parse(fromDate);
                DateTime to = DateTime.Parse(toDate);
                
                List<HoaDon> hoaDons = _service.GetHoaDonTheoNgayRange(from, to);
                return Ok(new { success = true, data = hoaDons, fromDate = from.ToString("yyyy-MM-dd"), toDate = to.ToString("yyyy-MM-dd") });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// GET: api/report/hoadon/chuathanhtoan
        /// Lấy báo cáo hóa đơn chưa thanh toán
        /// </summary>
        [HttpGet]
        [Route("hoadon/chuathanhtoan")]
        public IHttpActionResult GetHoaDonChuaThanhToan()
        {
            try
            {
                List<HoaDon> hoaDons = _service.GetHoaDonChuaThanhToan();
                decimal tongChuaThu = _service.GetTongTienChuaThu();
                
                return Ok(new { 
                    success = true, 
                    data = hoaDons,
                    tongTienChuaThu = tongChuaThu,
                    soHoaDonChuaTT = hoaDons.Count
                });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// GET: api/report/nhanvien
        /// Lấy báo cáo nhân viên
        /// </summary>
        [HttpGet]
        [Route("nhanvien")]
        public IHttpActionResult GetBaoCaoNhanVien()
        {
            try
            {
                List<NhanVien> nhanViens = _service.GetBaoCaoNhanVien();
                return Ok(new { success = true, data = nhanViens, totalCount = nhanViens.Count });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// GET: api/report/lichsu/{fromDate}/{toDate}
        /// Lấy báo cáo lịch sử giao dịch
        /// </summary>
        [HttpGet]
        [Route("lichsu/{fromDate}/{toDate}")]
        public IHttpActionResult GetBaoCaoLichSu(string fromDate, string toDate)
        {
            try
            {
                DateTime from = DateTime.Parse(fromDate);
                DateTime to = DateTime.Parse(toDate);
                
                List<LichSu> lichSus = _service.GetBaoCaoLichSu(from, to);
                return Ok(new { 
                    success = true, 
                    data = lichSus,
                    totalCount = lichSus.Count,
                    fromDate = from.ToString("yyyy-MM-dd"),
                    toDate = to.ToString("yyyy-MM-dd")
                });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
