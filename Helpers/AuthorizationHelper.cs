using System;
using System.Collections.Generic;
using KhachSan.Models;

namespace KhachSan.Helpers
{
    /// <summary>
    /// Helper class để hỗ trợ kiểm tra quyền hạn trong ứng dụng
    /// </summary>
    public class AuthorizationHelper
    {
        private Services.AuthenticationService _authService;
        private Services.AuthorizationService _authorizationService;

        public AuthorizationHelper(Data.DatabaseConnection connection)
        {
            _authService = new Services.AuthenticationService(connection);
            _authorizationService = new Services.AuthorizationService(connection);
        }

        /// <summary>
        /// Kiểm tra người dùng có quyền thực hiện một hành động không
        /// </summary>
        public bool CheckPermission(int userId, string userType, string module, string action)
        {
            return _authService.HasPermission(userId, userType, module, action);
        }

        /// <summary>
        /// Lấy danh sách tất cả quyền của người dùng
        /// </summary>
        public List<Permission> GetUserPermissions(int userId, string userType)
        {
            return _authService.GetUserPermissions(userId, userType);
        }

        /// <summary>
        /// Lấy vai trò của người dùng
        /// </summary>
        public Role GetUserRole(int userId, string userType)
        {
            return _authService.GetUserRole(userId, userType);
        }

        /// <summary>
        /// Kiểm tra người dùng có quyền xem module không
        /// </summary>
        public bool CanViewModule(int userId, string userType, string module)
        {
            return CheckPermission(userId, userType, module, "View");
        }

        /// <summary>
        /// Kiểm tra người dùng có quyền tạo dữ liệu trong module không
        /// </summary>
        public bool CanCreateInModule(int userId, string userType, string module)
        {
            return CheckPermission(userId, userType, module, "Create");
        }

        /// <summary>
        /// Kiểm tra người dùng có quyền cập nhật dữ liệu trong module không
        /// </summary>
        public bool CanUpdateInModule(int userId, string userType, string module)
        {
            return CheckPermission(userId, userType, module, "Update");
        }

        /// <summary>
        /// Kiểm tra người dùng có quyền xóa dữ liệu trong module không
        /// </summary>
        public bool CanDeleteInModule(int userId, string userType, string module)
        {
            return CheckPermission(userId, userType, module, "Delete");
        }

        /// <summary>
        /// Kiểm tra người dùng có quyền quản lý vai trò không
        /// </summary>
        public bool CanManageRoles(int userId, string userType)
        {
            return CheckPermission(userId, userType, "Admin", "ManageRoles");
        }

        /// <summary>
        /// Kiểm tra người dùng có quyền xem báo cáo không
        /// </summary>
        public bool CanViewReports(int userId, string userType)
        {
            return CheckPermission(userId, userType, "Admin", "ViewReports");
        }

        /// <summary>
        /// Kiểm tra người dùng là Admin không
        /// </summary>
        public bool IsAdmin(int userId, string userType)
        {
            Role role = GetUserRole(userId, userType);
            return role != null && role.TenRole.ToLower() == "admin";
        }

        /// <summary>
        /// Kiểm tra người dùng là Lễ tân không
        /// </summary>
        public bool IsLeTan(int userId, string userType)
        {
            Role role = GetUserRole(userId, userType);
            return role != null && role.TenRole.ToLower() == "letan";
        }

        /// <summary>
        /// Kiểm tra người dùng là Kiểm phòng không
        /// </summary>
        public bool IsKiemPhong(int userId, string userType)
        {
            Role role = GetUserRole(userId, userType);
            return role != null && role.TenRole.ToLower() == "kiemphong";
        }
    }
}
