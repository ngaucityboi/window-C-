using System;
using System.Collections.Generic;

namespace KhachSan.Models
{
    public class Role
    {
        public int MaRole { get; set; }
        public string TenRole { get; set; }
        public string MoTa { get; set; }
        public bool KichHoat { get; set; }
        public DateTime NgayTao { get; set; }

        public virtual ICollection<RolePermission> DanhSachRolePermission { get; set; } = new List<RolePermission>();
    }
}
