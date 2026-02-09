-- ============================================
-- AUTHORIZATION TABLES CREATION SCRIPT
-- Khởi tạo các bảng cho hệ thống phân quyền
-- ============================================

-- 1. Tạo bảng ROLE (Vai trò)
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='ROLE' and xtype='U')
BEGIN
    CREATE TABLE ROLE (
        MaRole INT PRIMARY KEY IDENTITY(1,1),
        TenRole NVARCHAR(100) NOT NULL UNIQUE,
        MoTa NVARCHAR(500),
        KichHoat BIT DEFAULT 1,
        NgayTao DATETIME DEFAULT GETDATE()
    );
    PRINT 'Bảng ROLE đã được tạo thành công.';
END
ELSE
    PRINT 'Bảng ROLE đã tồn tại.';

-- 2. Tạo bảng PERMISSION (Quyền hạn)
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='PERMISSION' and xtype='U')
BEGIN
    CREATE TABLE PERMISSION (
        MaPermission INT PRIMARY KEY IDENTITY(1,1),
        Module NVARCHAR(50) NOT NULL,        -- Tên module: Phong, KhachHang, DatPhong, etc.
        Action NVARCHAR(50) NOT NULL,        -- Action: View, Create, Update, Delete, Export
        MoTa NVARCHAR(500),
        KichHoat BIT DEFAULT 1,
        NgayTao DATETIME DEFAULT GETDATE(),
        UNIQUE(Module, Action)
    );
    PRINT 'Bảng PERMISSION đã được tạo thành công.';
END
ELSE
    PRINT 'Bảng PERMISSION đã tồn tại.';

-- 3. Tạo bảng ROLE_PERMISSION (Ánh xạ Vai trò - Quyền hạn)
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='ROLE_PERMISSION' and xtype='U')
BEGIN
    CREATE TABLE ROLE_PERMISSION (
        MaRolePermission INT PRIMARY KEY IDENTITY(1,1),
        MaRole INT NOT NULL,
        MaPermission INT NOT NULL,
        NgayTao DATETIME DEFAULT GETDATE(),
        FOREIGN KEY (MaRole) REFERENCES ROLE(MaRole) ON DELETE CASCADE,
        FOREIGN KEY (MaPermission) REFERENCES PERMISSION(MaPermission) ON DELETE CASCADE,
        UNIQUE(MaRole, MaPermission)
    );
    PRINT 'Bảng ROLE_PERMISSION đã được tạo thành công.';
END
ELSE
    PRINT 'Bảng ROLE_PERMISSION đã tồn tại.';

-- 4. Tạo bảng USER_ROLE (Ánh xạ Người dùng - Vai trò)
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='USER_ROLE' and xtype='U')
BEGIN
    CREATE TABLE USER_ROLE (
        MaUserRole INT PRIMARY KEY IDENTITY(1,1),
        MaUser INT NOT NULL,
        LoaiUser NVARCHAR(50) NOT NULL,     -- Admin, LeTan, KiemPhong
        MaRole INT NOT NULL,
        NgayGan DATETIME DEFAULT GETDATE(),
        FOREIGN KEY (MaRole) REFERENCES ROLE(MaRole) ON DELETE CASCADE,
        UNIQUE(MaUser, LoaiUser)
    );
    PRINT 'Bảng USER_ROLE đã được tạo thành công.';
END
ELSE
    PRINT 'Bảng USER_ROLE đã tồn tại.';

-- ============================================
-- INSERT CÁC VAI TRÒ MẶC ĐỊNH
-- ============================================

IF NOT EXISTS (SELECT * FROM ROLE WHERE TenRole = N'Admin')
BEGIN
    INSERT INTO ROLE (TenRole, MoTa, KichHoat, NgayTao)
    VALUES (N'Admin', N'Quản trị viên hệ thống - Toàn quyền hạn', 1, GETDATE());
    PRINT 'Vai trò Admin đã được thêm.';
END

IF NOT EXISTS (SELECT * FROM ROLE WHERE TenRole = N'LeTan')
BEGIN
    INSERT INTO ROLE (TenRole, MoTa, KichHoat, NgayTao)
    VALUES (N'LeTan', N'Nhân viên lễ tân - Quản lý khách hàng và đặt phòng', 1, GETDATE());
    PRINT 'Vai trò LeTan đã được thêm.';
END

IF NOT EXISTS (SELECT * FROM ROLE WHERE TenRole = N'KiemPhong')
BEGIN
    INSERT INTO ROLE (TenRole, MoTa, KichHoat, NgayTao)
    VALUES (N'KiemPhong', N'Nhân viên kiểm phòng - Quản lý trạng thái phòng', 1, GETDATE());
    PRINT 'Vai trò KiemPhong đã được thêm.';
END

-- ============================================
-- INSERT CÁC QUYỀN HẠN MẶC ĐỊNH
-- ============================================

-- Module: KhachHang (Quản lý khách hàng)
IF NOT EXISTS (SELECT * FROM PERMISSION WHERE Module = N'KhachHang' AND Action = N'View')
    INSERT INTO PERMISSION (Module, Action, MoTa, KichHoat) VALUES (N'KhachHang', N'View', N'Xem danh sách khách hàng', 1);

IF NOT EXISTS (SELECT * FROM PERMISSION WHERE Module = N'KhachHang' AND Action = N'Create')
    INSERT INTO PERMISSION (Module, Action, MoTa, KichHoat) VALUES (N'KhachHang', N'Create', N'Thêm khách hàng mới', 1);

IF NOT EXISTS (SELECT * FROM PERMISSION WHERE Module = N'KhachHang' AND Action = N'Update')
    INSERT INTO PERMISSION (Module, Action, MoTa, KichHoat) VALUES (N'KhachHang', N'Update', N'Cập nhật thông tin khách hàng', 1);

IF NOT EXISTS (SELECT * FROM PERMISSION WHERE Module = N'KhachHang' AND Action = N'Delete')
    INSERT INTO PERMISSION (Module, Action, MoTa, KichHoat) VALUES (N'KhachHang', N'Delete', N'Xóa khách hàng', 1);

-- Module: Phong (Quản lý phòng)
IF NOT EXISTS (SELECT * FROM PERMISSION WHERE Module = N'Phong' AND Action = N'View')
    INSERT INTO PERMISSION (Module, Action, MoTa, KichHoat) VALUES (N'Phong', N'View', N'Xem danh sách phòng', 1);

IF NOT EXISTS (SELECT * FROM PERMISSION WHERE Module = N'Phong' AND Action = N'Create')
    INSERT INTO PERMISSION (Module, Action, MoTa, KichHoat) VALUES (N'Phong', N'Create', N'Thêm phòng mới', 1);

IF NOT EXISTS (SELECT * FROM PERMISSION WHERE Module = N'Phong' AND Action = N'Update')
    INSERT INTO PERMISSION (Module, Action, MoTa, KichHoat) VALUES (N'Phong', N'Update', N'Cập nhật thông tin phòng', 1);

IF NOT EXISTS (SELECT * FROM PERMISSION WHERE Module = N'Phong' AND Action = N'Delete')
    INSERT INTO PERMISSION (Module, Action, MoTa, KichHoat) VALUES (N'Phong', N'Delete', N'Xóa phòng', 1);

-- Module: DatPhong (Quản lý đặt phòng)
IF NOT EXISTS (SELECT * FROM PERMISSION WHERE Module = N'DatPhong' AND Action = N'View')
    INSERT INTO PERMISSION (Module, Action, MoTa, KichHoat) VALUES (N'DatPhong', N'View', N'Xem danh sách đặt phòng', 1);

IF NOT EXISTS (SELECT * FROM PERMISSION WHERE Module = N'DatPhong' AND Action = N'Create')
    INSERT INTO PERMISSION (Module, Action, MoTa, KichHoat) VALUES (N'DatPhong', N'Create', N'Tạo đặt phòng mới', 1);

IF NOT EXISTS (SELECT * FROM PERMISSION WHERE Module = N'DatPhong' AND Action = N'Update')
    INSERT INTO PERMISSION (Module, Action, MoTa, KichHoat) VALUES (N'DatPhong', N'Update', N'Cập nhật đặt phòng', 1);

IF NOT EXISTS (SELECT * FROM PERMISSION WHERE Module = N'DatPhong' AND Action = N'Cancel')
    INSERT INTO PERMISSION (Module, Action, MoTa, KichHoat) VALUES (N'DatPhong', N'Cancel', N'Hủy đặt phòng', 1);

-- Module: NhanPhong (Quản lý nhận phòng)
IF NOT EXISTS (SELECT * FROM PERMISSION WHERE Module = N'NhanPhong' AND Action = N'View')
    INSERT INTO PERMISSION (Module, Action, MoTa, KichHoat) VALUES (N'NhanPhong', N'View', N'Xem danh sách nhận phòng', 1);

IF NOT EXISTS (SELECT * FROM PERMISSION WHERE Module = N'NhanPhong' AND Action = N'Create')
    INSERT INTO PERMISSION (Module, Action, MoTa, KichHoat) VALUES (N'NhanPhong', N'Create', N'Nhận phòng', 1);

-- Module: TraPhong (Quản lý trả phòng)
IF NOT EXISTS (SELECT * FROM PERMISSION WHERE Module = N'TraPhong' AND Action = N'View')
    INSERT INTO PERMISSION (Module, Action, MoTa, KichHoat) VALUES (N'TraPhong', N'View', N'Xem danh sách trả phòng', 1);

IF NOT EXISTS (SELECT * FROM PERMISSION WHERE Module = N'TraPhong' AND Action = N'Create')
    INSERT INTO PERMISSION (Module, Action, MoTa, KichHoat) VALUES (N'TraPhong', N'Create', N'Trả phòng', 1);

-- Module: PhuPhi (Quản lý phí dịch vụ)
IF NOT EXISTS (SELECT * FROM PERMISSION WHERE Module = N'PhuPhi' AND Action = N'View')
    INSERT INTO PERMISSION (Module, Action, MoTa, KichHoat) VALUES (N'PhuPhi', N'View', N'Xem danh sách phí dịch vụ', 1);

IF NOT EXISTS (SELECT * FROM PERMISSION WHERE Module = N'PhuPhi' AND Action = N'Create')
    INSERT INTO PERMISSION (Module, Action, MoTa, KichHoat) VALUES (N'PhuPhi', N'Create', N'Thêm phí dịch vụ mới', 1);

IF NOT EXISTS (SELECT * FROM PERMISSION WHERE Module = N'PhuPhi' AND Action = N'Update')
    INSERT INTO PERMISSION (Module, Action, MoTa, KichHoat) VALUES (N'PhuPhi', N'Update', N'Cập nhật phí dịch vụ', 1);

IF NOT EXISTS (SELECT * FROM PERMISSION WHERE Module = N'PhuPhi' AND Action = N'Delete')
    INSERT INTO PERMISSION (Module, Action, MoTa, KichHoat) VALUES (N'PhuPhi', N'Delete', N'Xóa phí dịch vụ', 1);

-- Module: Admin (Quản lý hệ thống)
IF NOT EXISTS (SELECT * FROM PERMISSION WHERE Module = N'Admin' AND Action = N'ManageRoles')
    INSERT INTO PERMISSION (Module, Action, MoTa, KichHoat) VALUES (N'Admin', N'ManageRoles', N'Quản lý vai trò', 1);

IF NOT EXISTS (SELECT * FROM PERMISSION WHERE Module = N'Admin' AND Action = N'ManageUsers')
    INSERT INTO PERMISSION (Module, Action, MoTa, KichHoat) VALUES (N'Admin', N'ManageUsers', N'Quản lý người dùng', 1);

IF NOT EXISTS (SELECT * FROM PERMISSION WHERE Module = N'Admin' AND Action = N'ViewReports')
    INSERT INTO PERMISSION (Module, Action, MoTa, KichHoat) VALUES (N'Admin', N'ViewReports', N'Xem báo cáo', 1);

PRINT 'Các quyền hạn đã được thêm.';

-- ============================================
-- GÁN QUYỀN HẠN CHO CÁC VAI TRÒ
-- ============================================

-- Admin có tất cả quyền
INSERT INTO ROLE_PERMISSION (MaRole, MaPermission, NgayTao)
SELECT 
    (SELECT MaRole FROM ROLE WHERE TenRole = N'Admin'),
    MaPermission,
    GETDATE()
FROM PERMISSION
WHERE NOT EXISTS (
    SELECT 1 FROM ROLE_PERMISSION 
    WHERE MaRole = (SELECT MaRole FROM ROLE WHERE TenRole = N'Admin')
    AND MaPermission = PERMISSION.MaPermission
);

-- LeTan có quyền quản lý khách hàng, đặt phòng, nhận phòng
INSERT INTO ROLE_PERMISSION (MaRole, MaPermission, NgayTao)
SELECT 
    (SELECT MaRole FROM ROLE WHERE TenRole = N'LeTan'),
    MaPermission,
    GETDATE()
FROM PERMISSION
WHERE Module IN (N'KhachHang', N'DatPhong', N'NhanPhong', N'Phong')
AND NOT EXISTS (
    SELECT 1 FROM ROLE_PERMISSION 
    WHERE MaRole = (SELECT MaRole FROM ROLE WHERE TenRole = N'LeTan')
    AND MaPermission = PERMISSION.MaPermission
);

-- KiemPhong có quyền xem phòng, trả phòng
INSERT INTO ROLE_PERMISSION (MaRole, MaPermission, NgayTao)
SELECT 
    (SELECT MaRole FROM ROLE WHERE TenRole = N'KiemPhong'),
    MaPermission,
    GETDATE()
FROM PERMISSION
WHERE Module IN (N'Phong', N'TraPhong', N'NhanPhong')
AND NOT EXISTS (
    SELECT 1 FROM ROLE_PERMISSION 
    WHERE MaRole = (SELECT MaRole FROM ROLE WHERE TenRole = N'KiemPhong')
    AND MaPermission = PERMISSION.MaPermission
);

PRINT 'Các quyền hạn đã được gán cho vai trò.';

-- ============================================
-- KIỂM TRA DỮ LIỆU ĐÃ TẠO
-- ============================================

PRINT '';
PRINT '========== DANH SÁCH CÁC VAI TRÒ ==========';
SELECT MaRole, TenRole, MoTa FROM ROLE;

PRINT '';
PRINT '========== DANH SÁCH CÁC QUYỀN HẠN ==========';
SELECT MaPermission, Module, Action, MoTa FROM PERMISSION ORDER BY Module;

PRINT '';
PRINT '========== CÁC QUYỀN HẠN CỦA VAI TRÒ ==========';
SELECT r.TenRole, p.Module, p.Action
FROM ROLE r
JOIN ROLE_PERMISSION rp ON r.MaRole = rp.MaRole
JOIN PERMISSION p ON rp.MaPermission = p.MaPermission
ORDER BY r.TenRole, p.Module, p.Action;
