using System;

namespace KhachSan.Models
{
    public class RolePermission
    {
        public int MaRolePermission { get; set; }
        public int MaRole { get; set; }
        public int MaPermission { get; set; }
        public DateTime NgayTao { get; set; }

        public virtual Role Role { get; set; }
        public virtual Permission Permission { get; set; }
    }
}
