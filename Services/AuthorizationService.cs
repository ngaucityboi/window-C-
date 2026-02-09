using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using KhachSan.Models;
using KhachSan.Repositories;
using KhachSan.Data;

namespace KhachSan.Services
{
    public class AuthorizationService
    {
        private UserRoleRepository _userRoleRepository;
        private RoleRepository _roleRepository;
        private DatabaseConnection _connection;

        public AuthorizationService(DatabaseConnection connection)
        {
            _connection = connection;
            _userRoleRepository = new UserRoleRepository(connection);
            _roleRepository = new RoleRepository(connection);
        }

        /// <summary>
        /// Gán vai trò cho người dùng khi đăng ký
        /// </summary>
        public bool AssignRoleToUser(int maUser, string loaiUser, int maRole)
        {
            // Kiểm tra vai trò tồn tại
            Role role = _roleRepository.GetById(maRole);
            if (role == null)
                throw new ArgumentException("Vai trò không tồn tại");

            // Kiểm tra người dùng đã có vai trò
            UserRole existingRole = _userRoleRepository.GetByUser(maUser, loaiUser);
            if (existingRole != null)
            {
                // Cập nhật vai trò
                existingRole.MaRole = maRole;
                return _userRoleRepository.Update(existingRole);
            }

            // Tạo mới
            UserRole userRole = new UserRole
            {
                MaUser = maUser,
                LoaiUser = loaiUser,
                MaRole = maRole,
                NgayGan = DateTime.Now
            };
            return _userRoleRepository.Add(userRole);
        }

        /// <summary>
        /// Lấy vai trò của người dùng
        /// </summary>
        public Role GetUserRole(int maUser, string loaiUser)
        {
            UserRole userRole = _userRoleRepository.GetByUser(maUser, loaiUser);
            if (userRole == null)
                return null;

            return _roleRepository.GetById(userRole.MaRole);
        }

        /// <summary>
        /// Kiểm tra người dùng có quyền thực hiện action không
        /// </summary>
        public bool HasPermission(int maUser, string loaiUser, string module, string action)
        {
            try
            {
                // Lấy vai trò của user
                UserRole userRole = _userRoleRepository.GetByUser(maUser, loaiUser);
                if (userRole == null)
                    return false;

                // Kiểm tra quyền
                RoleService roleService = new RoleService(_connection);
                return roleService.HasPermission(userRole.MaRole, module, action);
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Lấy danh sách quyền của người dùng
        /// </summary>
        public List<Permission> GetUserPermissions(int maUser, string loaiUser)
        {
            UserRole userRole = _userRoleRepository.GetByUser(maUser, loaiUser);
            if (userRole == null)
                return new List<Permission>();

            return _roleRepository.GetPermissionsByRole(userRole.MaRole);
        }

        /// <summary>
        /// Chuẩn bị dữ liệu đăng ký (gán vai trò mặc định)
        /// </summary>
        public int GetDefaultRoleForUserType(string loaiUser)
        {
            // Lấy vai trò mặc định dựa trên loại người dùng
            // Admin -> Role Admin
            // LeTan -> Role LeTan
            // KiemPhong -> Role KiemPhong
            
            List<Role> roles = _roleRepository.GetAll();
            foreach (var role in roles)
            {
                if (role.TenRole.ToLower().Contains(loaiUser.ToLower()))
                {
                    return role.MaRole;
                }
            }

            // Nếu không tìm thấy, trả về -1 (không hợp lệ)
            return -1;
        }
    }
}
