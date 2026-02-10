using System;
using System.Collections.Generic;
using KhachSan.Models;
using KhachSan.Repositories;
using KhachSan.Data;

namespace KhachSan.Services
{
    public class RoleService
    {
        private RoleRepository _roleRepository;
        private RolePermissionRepository _rolePermissionRepository;
        private PermissionRepository _permissionRepository;

        public RoleService(DatabaseConnection connection)
        {
            _roleRepository = new RoleRepository(connection);
            _rolePermissionRepository = new RolePermissionRepository(connection);
            _permissionRepository = new PermissionRepository(connection);
        }

        /// <summary>
        /// Lấy danh sách tất cả vai trò
        /// </summary>
        public List<Role> GetAllRoles()
        {
            return _roleRepository.GetAll();
        }

        /// <summary>
        /// Lấy vai trò theo ID
        /// </summary>
        public Role GetRoleById(int maRole)
        {
            return _roleRepository.GetById(maRole);
        }

        /// <summary>
        /// Thêm vai trò mới
        /// </summary>
        public bool AddRole(Role role)
        {
            if (string.IsNullOrEmpty(role.TenRole))
                throw new ArgumentException("Tên vai trò không được để trống");

            role.NgayTao = DateTime.Now;
            return _roleRepository.Add(role);
        }

        /// <summary>
        /// Cập nhật vai trò
        /// </summary>
        public bool UpdateRole(Role role)
        {
            if (string.IsNullOrEmpty(role.TenRole))
                throw new ArgumentException("Tên vai trò không được để trống");

            return _roleRepository.Update(role);
        }

        /// <summary>
        /// Xóa vai trò
        /// </summary>
        public bool DeleteRole(int maRole)
        {
            return _roleRepository.Delete(maRole);
        }

        /// <summary>
        /// Lấy danh sách quyền của một vai trò
        /// </summary>
        public List<Permission> GetPermissionsByRole(int maRole)
        {
            return _roleRepository.GetPermissionsByRole(maRole);
        }

        /// <summary>
        /// Gán quyền cho vai trò
        /// </summary>
        public bool AssignPermissionToRole(int maRole, int maPermission)
        {
            RolePermission rp = new RolePermission
            {
                MaRole = maRole,
                MaPermission = maPermission,
                NgayTao = DateTime.Now
            };
            return _rolePermissionRepository.Add(rp);
        }

        /// <summary>
        /// Gỡ quyền khỏi vai trò
        /// </summary>
        public bool RemovePermissionFromRole(int maRole, int maPermission)
        {
            return _rolePermissionRepository.DeleteByRoleAndPermission(maRole, maPermission);
        }

        /// <summary>
        /// Kiểm tra người dùng có quyền không
        /// </summary>
        public bool HasPermission(int maRole, string module, string action)
        {
            List<Permission> permissions = GetPermissionsByRole(maRole);
            foreach (var p in permissions)
            {
                if (p.Module.ToLower() == module.ToLower() && 
                    p.Action.ToLower() == action.ToLower())
                {
                    return true;
                }
            }
            return false;
        }
    }
}
