using System;
using System.Web.Http;
using KhachSan.Models;
using KhachSan.Services;
using KhachSan.Data;

namespace KhachSan.Api.Controllers
{
    [RoutePrefix("api/auth")]
    public class AuthController : ApiController
    {
        private AuthenticationService _service;

        public AuthController()
        {
            // Dùng config mặc định phpMyAdmin: localhost, port 3306, user root, db concak
            _service = new AuthenticationService(new DatabaseConnection());
        }

        /// <summary>
        /// POST: api/auth/login-admin
        /// Đăng nhập với tài khoản Admin
        /// Body: { "username": "admin01", "password": "password" }
        /// </summary>
        [HttpPost]
        [Route("login-admin")]
        public IHttpActionResult LoginAdmin([FromBody] dynamic credentials)
        {
            try
            {
                string username = credentials.username;
                string password = credentials.password;

                var admin = _service.LoginAdmin(username, password);
                if (admin == null)
                    return Unauthorized();

                return Ok(new { success = true, data = admin, message = "Đăng nhập thành công" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// POST: api/auth/login-letan
        /// Đăng nhập với tài khoản Lễ tân
        /// Body: { "username": "letan01", "password": "password" }
        /// </summary>
        [HttpPost]
        [Route("login-letan")]
        public IHttpActionResult LoginLeTan([FromBody] dynamic credentials)
        {
            try
            {
                string username = credentials.username;
                string password = credentials.password;

                var leTan = _service.LoginLeTan(username, password);
                if (leTan == null)
                    return Unauthorized();

                return Ok(new { success = true, data = leTan, message = "Đăng nhập thành công" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// POST: api/auth/login-kiemphong
        /// Đăng nhập với tài khoản Kiểm phòng
        /// Body: { "username": "kiemphong01", "password": "password" }
        /// </summary>
        [HttpPost]
        [Route("login-kiemphong")]
        public IHttpActionResult LoginKiemPhong([FromBody] dynamic credentials)
        {
            try
            {
                string username = credentials.username;
                string password = credentials.password;

                var kiemPhong = _service.LoginKiemPhong(username, password);
                if (kiemPhong == null)
                    return Unauthorized();

                return Ok(new { success = true, data = kiemPhong, message = "Đăng nhập thành công" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// POST: api/auth/register-admin
        /// Đăng ký tài khoản Admin mới
        /// Body:
        /// {
        ///   "username": "admin02",
        ///   "password": "password",
        ///   "hoTen": "Nguyễn Văn B",
        ///   "dienThoai": "0987654321"
        /// }
        /// </summary>
        [HttpPost]
        [Route("register-admin")]
        public IHttpActionResult RegisterAdmin([FromBody] dynamic data)
        {
            try
            {
                var admin = new AdminTK
                {
                    Username = data.username,
                    HoTen = data.hoTen,
                    DienThoai = data.dienThoai ?? ""
                };
                string password = data.password;

                bool result = _service.RegisterAdmin(admin, password);
                return Ok(new { success = result, message = result ? "Đăng ký thành công" : "Đăng ký thất bại" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// POST: api/auth/register-letan
        /// Đăng ký tài khoản Lễ tân mới
        /// Body:
        /// {
        ///   "username": "letan02",
        ///   "password": "password",
        ///   "hoTen": "Trần Thị C",
        ///   "dienThoai": "0912345678"
        /// }
        /// </summary>
        [HttpPost]
        [Route("register-letan")]
        public IHttpActionResult RegisterLeTan([FromBody] dynamic data)
        {
            try
            {
                var leTan = new LeTanTK
                {
                    Username = data.username,
                    HoTen = data.hoTen,
                    DienThoai = data.dienThoai ?? ""
                };
                string password = data.password;

                bool result = _service.RegisterLeTan(leTan, password);
                return Ok(new { success = result, message = result ? "Đăng ký thành công" : "Đăng ký thất bại" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// POST: api/auth/register-kiemphong
        /// Đăng ký tài khoản Kiểm phòng mới
        /// Body:
        /// {
        ///   "username": "kiemphong02",
        ///   "password": "password",
        ///   "hoTen": "Lê Văn D",
        ///   "dienThoai": "0934567890"
        /// }
        /// </summary>
        [HttpPost]
        [Route("register-kiemphong")]
        public IHttpActionResult RegisterKiemPhong([FromBody] dynamic data)
        {
            try
            {
                var kiemPhong = new KiemPhongTK
                {
                    Username = data.username,
                    HoTen = data.hoTen,
                    DienThoai = data.dienThoai ?? ""
                };
                string password = data.password;

                bool result = _service.RegisterKiemPhong(kiemPhong, password);
                return Ok(new { success = result, message = result ? "Đăng ký thành công" : "Đăng ký thất bại" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// POST: api/auth/change-password
        /// Thay đổi mật khẩu
        /// Body:
        /// {
        ///   "username": "admin01",
        ///   "oldPassword": "oldpass",
        ///   "newPassword": "newpass",
        ///   "userType": "admin"
        /// }
        /// </summary>
        [HttpPost]
        [Route("change-password")]
        public IHttpActionResult ChangePassword([FromBody] dynamic data)
        {
            try
            {
                string username = data.username;
                string oldPassword = data.oldPassword;
                string newPassword = data.newPassword;
                string userType = data.userType;

                bool result = _service.ChangePassword(username, oldPassword, newPassword, userType);
                return Ok(new { success = result, message = result ? "Thay đổi mật khẩu thành công" : "Thay đổi thất bại" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
