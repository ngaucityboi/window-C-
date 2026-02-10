using System;
using System.Collections.Generic;

namespace KhachSan.Models
{
    public class Permission
    {
        public int MaPermission { get; set; }
        public string TenPermission { get; set; }
        public string MoTa { get; set; }
        public string Module { get; set; } // KhachHang, Phong, DatPhong, etc.
        public string Action { get; set; }   // View, Create, Update, Delete, Export
        public DateTime NgayTao { get; set; }

        public virtual ICollection<RolePermission> DanhSachRolePermission { get; set; } = new List<RolePermission>();
    }
}
