using System;
using System.Collections.Generic;
using System.Web.Http;
using KhachSan.Models;
using KhachSan.Services;
using KhachSan.Data;

namespace KhachSan.Api.Controllers
{
    [RoutePrefix("api/roomcleaning")]
    public class RoomCleaningConfirmationController : ApiController
    {
        private RoomCleaningConfirmationService _service;

        public RoomCleaningConfirmationController()
        {
            _service = new RoomCleaningConfirmationService(new DatabaseConnection());
        }

        /// <summary>
        /// GET: api/roomcleaning
        /// Lấy danh sách tất cả xác nhận dọn phòng
        /// </summary>
        [HttpGet]
        [Route("")]
        public IHttpActionResult GetAllConfirmations()
        {
            try
            {
                List<RoomCleaningConfirmation> confirmations = _service.GetAllRoomCleaningConfirmations();
                return Ok(new { success = true, data = confirmations });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// GET: api/roomcleaning/{id}
        /// Lấy xác nhận dọn phòng theo ID
        /// </summary>
        [HttpGet]
        [Route("{id}")]
        public IHttpActionResult GetConfirmationById(int id)
        {
            try
            {
                RoomCleaningConfirmation confirmation = _service.GetRoomCleaningConfirmationById(id);
                if (confirmation == null)
                    return NotFound();

                return Ok(new { success = true, data = confirmation });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// GET: api/roomcleaning/phong/{maPhong}
        /// Lấy danh sách xác nhận dọn phòng theo phòng
        /// </summary>
        [HttpGet]
        [Route("phong/{maPhong}")]
        public IHttpActionResult GetByPhong(int maPhong)
        {
            try
            {
                List<RoomCleaningConfirmation> confirmations = _service.GetRoomCleaningConfirmationsByPhong(maPhong);
                return Ok(new { success = true, data = confirmations });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// POST: api/roomcleaning
        /// Xác nhận dọn phòng
        /// Body: { "maPhong": 101, "maNhanPhong": 5, "maNhanVien": 3, "ngayGioDonPhong": "2024-02-09T10:30:00", "trangThaiSachSe": "Sạch sẽ", "ghiChu": "Phòng sạch sẽ, không có vấn đề" }
        /// </summary>
        [HttpPost]
        [Route("")]
        public IHttpActionResult ConfirmCleaning([FromBody] RoomCleaningConfirmation confirmation)
        {
            try
            {
                bool result = _service.ConfirmRoomCleaning(confirmation);
                if (result)
                    return Ok(new { success = true, message = "Xác nhận dọn phòng thành công" });

                return BadRequest("Không thể xác nhận dọn phòng");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// PUT: api/roomcleaning/{id}
        /// Cập nhật xác nhận dọn phòng
        /// </summary>
        [HttpPut]
        [Route("{id}")]
        public IHttpActionResult UpdateConfirmation(int id, [FromBody] RoomCleaningConfirmation confirmation)
        {
            try
            {
                confirmation.MaXacNhanDonPhong = id;
                bool result = _service.UpdateRoomCleaningConfirmation(confirmation);
                if (result)
                    return Ok(new { success = true, message = "Cập nhật xác nhận thành công" });

                return BadRequest("Không thể cập nhật xác nhận");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// DELETE: api/roomcleaning/{id}
        /// Xóa xác nhận dọn phòng
        /// </summary>
        [HttpDelete]
        [Route("{id}")]
        public IHttpActionResult DeleteConfirmation(int id)
        {
            try
            {
                bool result = _service.DeleteRoomCleaningConfirmation(id);
                if (result)
                    return Ok(new { success = true, message = "Xóa xác nhận thành công" });

                return BadRequest("Không thể xóa xác nhận");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
