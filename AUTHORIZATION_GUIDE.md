# HƯỚNG DẪN HỆ THỐNG PHÂN QUYỀN (AUTHORIZATION)

## 1. OVERVIEW - TỔNG QUAN

Hệ thống phân quyền cho phép quản lý vai trò (roles) và quyền hạn (permissions) của các nhân viên (Admin, Lễ tân, Kiểm phòng). Mỗi người dùng được gán một vai trò, và mỗi vai trò có một tập hợp các quyền hạn cụ thể.

### Kiến trúc:
```
USER (Admin/LeTan/KiemPhong)
    ↓
USER_ROLE (gán vai trò)
    ↓
ROLE (vai trò: Admin, LeTan, KiemPhong)
    ↓
ROLE_PERMISSION (ánh xạ vai trò - quyền hạn)
    ↓
PERMISSION (quyền hạn: View, Create, Update, Delete, etc.)
```

---

## 2. CÁC COMPONENT CHÍNH

### 2.1 Models
- **Role.cs**: Định nghĩa vai trò (MaRole, TenRole, MoTa, KichHoat, NgayTao)
- **Permission.cs**: Định nghĩa quyền hạn (MaPermission, Module, Action, MoTa, KichHoat)
- **RolePermission.cs**: Ánh xạ vai trò với quyền hạn
- **UserRole.cs**: Ánh xạ người dùng với vai trò

### 2.2 Repositories
- **RoleRepository**: CRUD vai trò + GetPermissionsByRole()
- **PermissionRepository**: CRUD quyền hạn
- **RolePermissionRepository**: CRUD ánh xạ vai trò-quyền hạn
- **UserRoleRepository**: CRUD ánh xạ người dùng-vai trò

### 2.3 Services
- **RoleService**: Quản lý vai trò, gán quyền hạn
- **AuthorizationService**: Kiểm tra quyền hạn, quản lý vai trò của người dùng
- **AuthenticationService** (cập nhật): Tích hợp phân quyền vào login/register

### 2.4 Helpers
- **AuthorizationHelper**: Tiện ích kiểm tra quyền hạn (CheckPermission, IsAdmin, IsLeTan, v.v.)

---

## 3. QUY TRÌNH ĐĂNG KÝ VỚI PHÂN QUYỀN

### Bước 1: Đăng ký người dùng
```csharp
AuthenticationService authService = new AuthenticationService(connection);

AdminTK newAdmin = new AdminTK 
{
    Username = "admin01",
    HoTen = "Nguyễn Văn A"
};

// RegisterAdmin sẽ tự động:
// 1. Tạo user trong bảng ADMIN_TK
// 2. Lấy MaAdmin vừa tạo
// 3. Gán vai trò Admin mặc định qua USER_ROLE
bool registered = authService.RegisterAdmin(newAdmin, "password123");
```

### Bước 2: Các quyền hạn được tự động gán
- **Admin**: Tất cả quyền hạn
- **LeTan**: Quản lý KhachHang, DatPhong, NhanPhong, Phong
- **KiemPhong**: Xem và quản lý Phong, TraPhong, NhanPhong

---

## 4. KIỂM TRA QUYỀN HẠN SAU KHI ĐĂNG NHẬP

### Cách 1: Sử dụng AuthenticationService
```csharp
AuthenticationService authService = new AuthenticationService(connection);

// Sau khi đăng nhập thành công
bool hasPermission = authService.HasPermission(
    userId: 1,              // ID của người dùng
    userType: "Admin",      // Loại: Admin, LeTan, KiemPhong
    module: "Phong",        // Module: Phong, KhachHang, DatPhong, etc.
    action: "Create"        // Action: View, Create, Update, Delete, etc.
);

if (hasPermission)
{
    // Cho phép thực hiện hành động
}
else
{
    // Từ chối hành động
}
```

### Cách 2: Sử dụng AuthorizationHelper
```csharp
AuthorizationHelper authHelper = new AuthorizationHelper(connection);

// Kiểm tra quyền cụ thể
if (authHelper.CanCreateInModule(userId, userType, "Phong"))
{
    // Cho phép tạo phòng mới
}

// Hoặc kiểm tra vai trò
if (authHelper.IsAdmin(userId, userType))
{
    // Cho phép truy cập chức năng Admin
}
```

---

## 5. DANH SÁCH QUYỀN HẠN (PERMISSION)

### Module: KhachHang (Quản lý khách hàng)
- View: Xem danh sách khách hàng
- Create: Thêm khách hàng mới
- Update: Cập nhật thông tin khách hàng
- Delete: Xóa khách hàng

### Module: Phong (Quản lý phòng)
- View: Xem danh sách phòng
- Create: Thêm phòng mới
- Update: Cập nhật thông tin phòng
- Delete: Xóa phòng

### Module: DatPhong (Quản lý đặt phòng)
- View: Xem danh sách đặt phòng
- Create: Tạo đặt phòng mới
- Update: Cập nhật đặt phòng
- Cancel: Hủy đặt phòng

### Module: NhanPhong (Quản lý nhận phòng)
- View: Xem danh sách nhận phòng
- Create: Nhận phòng

### Module: TraPhong (Quản lý trả phòng)
- View: Xem danh sách trả phòng
- Create: Trả phòng

### Module: PhuPhi (Quản lý phí dịch vụ)
- View: Xem danh sách phí dịch vụ
- Create: Thêm phí dịch vụ mới
- Update: Cập nhật phí dịch vụ
- Delete: Xóa phí dịch vụ

### Module: Admin (Quản lý hệ thống)
- ManageRoles: Quản lý vai trò (chỉ Admin)
- ManageUsers: Quản lý người dùng (chỉ Admin)
- ViewReports: Xem báo cáo (chỉ Admin)

---

## 6. CÁC VAI TRÒ MẶC ĐỊNH

### Admin (Quản trị viên)
- **Quyền hạn**: Tất cả quyền hạn
- **Tác vụ chính**: 
  - Quản lý toàn bộ hệ thống
  - Quản lý người dùng và vai trò
  - Xem báo cáo
  - Quản lý phòng, khách hàng, đặt phòng, v.v.

### LeTan (Nhân viên Lễ tân)
- **Quyền hạn**: 
  - KhachHang: View, Create, Update, Delete
  - Phong: View
  - DatPhong: View, Create, Update, Cancel
  - NhanPhong: View, Create
- **Tác vụ chính**: 
  - Quản lý khách hàng
  - Quản lý đặt phòng
  - Nhận phòng cho khách hàng

### KiemPhong (Nhân viên Kiểm phòng)
- **Quyền hạn**: 
  - Phong: View
  - TraPhong: View, Create
  - NhanPhong: View, Create
- **Tác vụ chính**: 
  - Kiểm tra trạng thái phòng
  - Trả phòng
  - Nhận phòng

---

## 7. KHỞI TẠO DỮ LIỆU AUTHORIZATION

### Chạy SQL Script:
```sql
-- Tệp: Database/Authorization_Init.sql
-- Chạy script này để tạo các bảng:
-- - ROLE
-- - PERMISSION
-- - ROLE_PERMISSION
-- - USER_ROLE

-- Script sẽ tự động:
-- 1. Tạo các bảng
-- 2. Thêm 3 vai trò: Admin, LeTan, KiemPhong
-- 3. Thêm các quyền hạn cho từng module
-- 4. Gán quyền hạn cho vai trò
```

### Kiểm tra dữ liệu sau khi khởi tạo:
```sql
-- Xem danh sách vai trò
SELECT * FROM ROLE;

-- Xem danh sách quyền hạn
SELECT * FROM PERMISSION;

-- Xem ánh xạ vai trò - quyền hạn
SELECT r.TenRole, p.Module, p.Action
FROM ROLE r
JOIN ROLE_PERMISSION rp ON r.MaRole = rp.MaRole
JOIN PERMISSION p ON rp.MaPermission = p.MaPermission
ORDER BY r.TenRole, p.Module, p.Action;
```

---

## 8. THÊM/SỬA QUYỀN HẠN

### Thêm quyền hạn mới:
```csharp
RoleService roleService = new RoleService(connection);

// Lấy role muốn sửa
Role role = roleService.GetRoleById(roleId);

// Thêm quyền hạn cho role
bool assigned = roleService.AssignPermissionToRole(
    roleId,           // ID của vai trò
    permissionId      // ID của quyền hạn
);
```

### Gỡ quyền hạn:
```csharp
bool removed = roleService.RemovePermissionFromRole(roleId, permissionId);
```

### Kiểm tra quyền hạn của vai trò:
```csharp
List<Permission> permissions = roleService.GetPermissionsByRole(roleId);
foreach (var permission in permissions)
{
    Console.WriteLine($"{permission.Module} - {permission.Action}");
}
```

---

## 9. SỬ DỤNG TRONG API CONTROLLERS

### Kiểm tra quyền trước khi thực hiện hành động:
```csharp
[HttpPost("api/khachhang")]
public IActionResult CreateKhachHang([FromBody] KhachHang khachHang)
{
    // Kiểm tra quyền
    AuthorizationHelper authHelper = new AuthorizationHelper(_connection);
    
    if (!authHelper.CanCreateInModule(userId, userType, "KhachHang"))
    {
        return Forbid("Bạn không có quyền thêm khách hàng");
    }

    // Thực hiện hành động
    KhachHangService service = new KhachHangService(_connection);
    bool success = service.AddKhachHang(khachHang);
    
    return success ? Ok("Thêm khách hàng thành công") : BadRequest("Thêm khách hàng thất bại");
}
```

---

## 10. BEST PRACTICES

1. **Luôn kiểm tra quyền hạn** trước khi thực hiện các tác vụ quan trọng
2. **Sử dụng AuthorizationHelper** để simplify kiểm tra quyền
3. **Tách quyền hạn theo module** (Phong, KhachHang, DatPhong, etc.)
4. **Cập nhật role** nếu cần thay đổi quyền hạn (không nên tạo role mới)
5. **Ghi log** các hoạt động quản trị (thêm user, thay đổi vai trò, v.v.)
6. **Mã hóa password** trước khi lưu vào database
7. **Kiểm tra quyền ở cả API và Business Logic layer**

---

## 11. TROUBLESHOOTING

### Q: Người dùng không có quyền sau khi đăng ký?
**A**: Kiểm tra:
1. Bảng ROLE có tồn tại không?
2. Bảng USER_ROLE có record không?
3. Vai trò mặc định đúng không?

### Q: Thay đổi vai trò không có tác dụng?
**A**: 
1. Xóa record cũ trong USER_ROLE
2. Thêm record mới với vai trò mới

### Q: Quyền hạn không khớp?
**A**: Kiểm tra tên Module và Action có chính xác không (case-sensitive)

---

## 12. ĐỒ THỊ QUYỀN HẠN

```
┌─────────────────────────────────────────┐
│        ADMIN (Quản trị viên)            │
│  ✓ Tất cả quyền hạn                     │
│  ✓ Quản lý người dùng, vai trò          │
└─────────────────────────────────────────┘

┌─────────────────────────────────────────┐
│   LETAN (Nhân viên Lễ tân)              │
│  ✓ KhachHang: View, Create, Update, Del │
│  ✓ DatPhong: View, Create, Update, Can  │
│  ✓ NhanPhong: View, Create              │
│  ✓ Phong: View                          │
└─────────────────────────────────────────┘

┌─────────────────────────────────────────┐
│   KIEMPHONG (Nhân viên Kiểm phòng)      │
│  ✓ Phong: View                          │
│  ✓ TraPhong: View, Create               │
│  ✓ NhanPhong: View, Create              │
└─────────────────────────────────────────┘
```

---

## 13. TỆIN LIÊN QUAN

- `Models/Role.cs` - Định nghĩa vai trò
- `Models/Permission.cs` - Định nghĩa quyền hạn
- `Models/RolePermission.cs` - Ánh xạ vai trò-quyền hạn
- `Models/UserRole.cs` - Ánh xạ người dùng-vai trò
- `Repositories/RoleRepository.cs` - CRUD vai trò
- `Repositories/PermissionRepository.cs` - CRUD quyền hạn
- `Repositories/RolePermissionRepository.cs` - CRUD ánh xạ
- `Repositories/UserRoleRepository.cs` - CRUD ánh xạ
- `Services/RoleService.cs` - Quản lý vai trò
- `Services/AuthorizationService.cs` - Kiểm tra quyền hạn
- `Services/AuthenticationService.cs` - Tích hợp phân quyền (cập nhật)
- `Helpers/AuthorizationHelper.cs` - Tiện ích kiểm tra quyền
- `Database/Authorization_Init.sql` - Script khởi tạo dữ liệu

---

**Cập nhật lần cuối**: Ngày hôm nay
**Phiên bản**: 1.0
