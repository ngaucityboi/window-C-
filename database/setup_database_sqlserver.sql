-- ============================================
-- HOTEL MANAGEMENT SYSTEM - DATABASE SETUP
-- SQL Server Script (không cần cài package thêm)
-- ============================================
-- 📋 HƯỚNG DẪN IMPORT:
-- 1. Mở SQL Server Management Studio
-- 2. Chọn "New Query"
-- 3. Copy-paste toàn bộ nội dung file này
-- 4. Nhấn F5 để chạy
-- ✅ DONE! Database đã sẵn sàng!
-- ============================================

USE master;
GO

DROP DATABASE IF EXISTS concak;
GO

CREATE DATABASE concak;
GO

USE concak;
GO

-- ============================================
-- PART 1: CREATE MAIN TABLES
-- ============================================

CREATE TABLE LOAIPHONG (
    MaLoai INT PRIMARY KEY IDENTITY(1,1),
    TenLoai VARCHAR(50) NOT NULL,
    GiaGio DECIMAL(18,0) NOT NULL,
    GiaNgay DECIMAL(18,0) NOT NULL,
    GiaDem DECIMAL(18,0) NOT NULL,
    MucPhuPhiQuaGio DECIMAL(18,0) NOT NULL,
    MoTa VARCHAR(200)
);

CREATE TABLE PHONG (
    MaPhong INT PRIMARY KEY IDENTITY(1,1),
    SoPhong VARCHAR(10) NOT NULL,
    MaLoai INT NOT NULL,
    TrangThai VARCHAR(20) NOT NULL,
    FOREIGN KEY (MaLoai) REFERENCES LOAIPHONG(MaLoai)
);

CREATE TABLE KHACHHANG (
    MaKH INT PRIMARY KEY IDENTITY(1,1),
    TenKH VARCHAR(100) NOT NULL,
    SDT VARCHAR(20) NOT NULL
);

CREATE TABLE DATPHONG (
    MaDatPhong INT PRIMARY KEY IDENTITY(1,1),
    MaKH INT NOT NULL,
    MaPhong INT NOT NULL,
    NgayDen DATE NOT NULL,
    GioDen TIME NOT NULL,
    NgayDi DATE NOT NULL,
    GioDi TIME NOT NULL,
    LoaiThue VARCHAR(20) NOT NULL,
    SoGioDat INT,
    SoDemDat INT,
    TienCoc DECIMAL(18,0) NOT NULL,
    TrangThaiDat VARCHAR(20) NOT NULL,
    LoaiDat VARCHAR(20) NOT NULL,
    NgayGioTao DATETIME NOT NULL,
    FOREIGN KEY (MaKH) REFERENCES KHACHHANG(MaKH),
    FOREIGN KEY (MaPhong) REFERENCES PHONG(MaPhong)
);

CREATE TABLE NHANPHONG (
    MaNhanPhong INT PRIMARY KEY IDENTITY(1,1),
    MaPhong INT NOT NULL,
    MaKH INT NOT NULL,
    NgayGioNhan DATETIME NOT NULL,
    NgayGioDuKienTra DATETIME NOT NULL,
    LoaiNhanPhong VARCHAR(20) NOT NULL,
    LoaiThue VARCHAR(20) NOT NULL,
    SoGio INT,
    SoDem INT,
    MaDatPhong INT,
    FOREIGN KEY (MaPhong) REFERENCES PHONG(MaPhong),
    FOREIGN KEY (MaKH) REFERENCES KHACHHANG(MaKH),
    FOREIGN KEY (MaDatPhong) REFERENCES DATPHONG(MaDatPhong)
);

CREATE TABLE TRAPHONG (
    MaTraPhong INT PRIMARY KEY IDENTITY(1,1),
    MaNhanPhong INT NOT NULL,
    NgayGioTra DATETIME NOT NULL,
    NgayGioInHoaDon DATETIME NOT NULL,
    SoDem INT NOT NULL,
    TienPhong DECIMAL(18,0) NOT NULL,
    TongPhuPhi DECIMAL(18,0) NOT NULL,
    TienCocDaTru DECIMAL(18,0) NOT NULL,
    SoGioQuaHan INT,
    TienPhuPhiQuaHan DECIMAL(18,0),
    TongThanhToan DECIMAL(18,0) NOT NULL,
    FOREIGN KEY (MaNhanPhong) REFERENCES NHANPHONG(MaNhanPhong)
);

CREATE TABLE PHUPHI (
    MaPhuPhi INT PRIMARY KEY IDENTITY(1,1),
    TenPhuPhi VARCHAR(100) NOT NULL,
    DonGia DECIMAL(18,0) NOT NULL
);

CREATE TABLE CHITIET_PHUPHI (
    MaCTPP INT PRIMARY KEY IDENTITY(1,1),
    MaTraPhong INT NOT NULL,
    MaPhuPhi INT NOT NULL,
    SoLuong INT NOT NULL,
    ThanhTien DECIMAL(18,0) NOT NULL,
    NgayGioTao DATETIME NOT NULL,
    FOREIGN KEY (MaTraPhong) REFERENCES TRAPHONG(MaTraPhong),
    FOREIGN KEY (MaPhuPhi) REFERENCES PHUPHI(MaPhuPhi)
);

CREATE TABLE LICHSU (
    MaLS INT PRIMARY KEY IDENTITY(1,1),
    LoaiGiaoDich VARCHAR(50) NOT NULL,
    NoiDung VARCHAR(2000) NOT NULL,
    ThoiGian DATETIME NOT NULL,
    MaPhong INT,
    MaKH INT
);

PRINT 'Part 1: Bảng chính đã được tạo thành công!';
GO

-- ============================================
-- PART 2: AUTHORIZATION TABLES
-- ============================================

CREATE TABLE ROLE (
    MaRole INT PRIMARY KEY IDENTITY(1,1),
    TenRole VARCHAR(100) NOT NULL UNIQUE,
    MoTa VARCHAR(500),
    KichHoat BIT DEFAULT 1,
    NgayTao DATETIME DEFAULT GETDATE()
);

CREATE TABLE PERMISSION (
    MaPermission INT PRIMARY KEY IDENTITY(1,1),
    Module VARCHAR(50) NOT NULL,
    Action VARCHAR(50) NOT NULL,
    MoTa VARCHAR(500),
    KichHoat BIT DEFAULT 1,
    NgayTao DATETIME DEFAULT GETDATE(),
    UNIQUE(Module, Action)
);

CREATE TABLE ROLE_PERMISSION (
    MaRolePermission INT PRIMARY KEY IDENTITY(1,1),
    MaRole INT NOT NULL,
    MaPermission INT NOT NULL,
    NgayTao DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (MaRole) REFERENCES ROLE(MaRole) ON DELETE CASCADE,
    FOREIGN KEY (MaPermission) REFERENCES PERMISSION(MaPermission) ON DELETE CASCADE,
    UNIQUE(MaRole, MaPermission)
);

CREATE TABLE USER_ROLE (
    MaUserRole INT PRIMARY KEY IDENTITY(1,1),
    MaUser INT NOT NULL,
    LoaiUser VARCHAR(50) NOT NULL,
    MaRole INT NOT NULL,
    NgayGan DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (MaRole) REFERENCES ROLE(MaRole) ON DELETE CASCADE,
    UNIQUE(MaUser, LoaiUser)
);

-- INSERT ROLES
INSERT INTO ROLE (TenRole, MoTa, KichHoat, NgayTao) VALUES 
('Admin', 'Quản trị viên hệ thống - Toàn quyền hạn', 1, GETDATE()),
('LeTan', 'Nhân viên lễ tân - Quản lý khách hàng và đặt phòng', 1, GETDATE()),
('KiemPhong', 'Nhân viên kiểm phòng - Quản lý trạng thái phòng', 1, GETDATE());

-- INSERT PERMISSIONS
INSERT INTO PERMISSION (Module, Action, MoTa, KichHoat) VALUES 
('KhachHang', 'View', 'Xem danh sách khách hàng', 1),
('KhachHang', 'Create', 'Thêm khách hàng mới', 1),
('KhachHang', 'Update', 'Cập nhật thông tin khách hàng', 1),
('KhachHang', 'Delete', 'Xóa khách hàng', 1),
('Phong', 'View', 'Xem danh sách phòng', 1),
('Phong', 'Create', 'Thêm phòng mới', 1),
('Phong', 'Update', 'Cập nhật thông tin phòng', 1),
('Phong', 'Delete', 'Xóa phòng', 1),
('DatPhong', 'View', 'Xem danh sách đặt phòng', 1),
('DatPhong', 'Create', 'Tạo đặt phòng mới', 1),
('DatPhong', 'Update', 'Cập nhật đặt phòng', 1),
('DatPhong', 'Cancel', 'Hủy đặt phòng', 1),
('NhanPhong', 'View', 'Xem danh sách nhận phòng', 1),
('NhanPhong', 'Create', 'Nhận phòng', 1),
('TraPhong', 'View', 'Xem danh sách trả phòng', 1),
('TraPhong', 'Create', 'Trả phòng', 1),
('PhuPhi', 'View', 'Xem danh sách phí dịch vụ', 1),
('PhuPhi', 'Create', 'Thêm phí dịch vụ mới', 1),
('PhuPhi', 'Update', 'Cập nhật phí dịch vụ', 1),
('PhuPhi', 'Delete', 'Xóa phí dịch vụ', 1),
('Admin', 'ManageRoles', 'Quản lý vai trò', 1),
('Admin', 'ManageUsers', 'Quản lý người dùng', 1),
('Admin', 'ViewReports', 'Xem báo cáo', 1);

-- ASSIGN PERMISSIONS
INSERT INTO ROLE_PERMISSION (MaRole, MaPermission, NgayTao)
SELECT r.MaRole, p.MaPermission, GETDATE()
FROM ROLE r, PERMISSION p
WHERE r.TenRole = 'Admin';

INSERT INTO ROLE_PERMISSION (MaRole, MaPermission, NgayTao)
SELECT r.MaRole, p.MaPermission, GETDATE()
FROM ROLE r, PERMISSION p
WHERE r.TenRole = 'LeTan' AND p.Module IN ('KhachHang', 'DatPhong', 'NhanPhong', 'Phong');

INSERT INTO ROLE_PERMISSION (MaRole, MaPermission, NgayTao)
SELECT r.MaRole, p.MaPermission, GETDATE()
FROM ROLE r, PERMISSION p
WHERE r.TenRole = 'KiemPhong' AND p.Module IN ('Phong', 'TraPhong', 'NhanPhong');

PRINT 'Part 2: Authorization tables đã được tạo thành công!';
GO

-- ============================================
-- PART 3: NEW FEATURE TABLES
-- ============================================

CREATE TABLE NHANVIEN (
    MaNhanVien INT PRIMARY KEY IDENTITY(1,1),
    HoTen VARCHAR(100) NOT NULL,
    Chucvu VARCHAR(50) NOT NULL,
    SDT VARCHAR(20),
    Email VARCHAR(100),
    LuongCoBan DECIMAL(18,0) NOT NULL DEFAULT 0,
    NgayVaoLam DATETIME NOT NULL,
    TrangThai VARCHAR(20) NOT NULL DEFAULT 'Đang làm',
    NgayTao DATETIME NOT NULL DEFAULT GETDATE(),
    NgayCapNhat DATETIME
);

CREATE TABLE MINIBAR (
    MaMinibar INT PRIMARY KEY IDENTITY(1,1),
    MaPhong INT NOT NULL,
    TenMinibar VARCHAR(100),
    NgayTao DATETIME NOT NULL DEFAULT GETDATE(),
    NgayCapNhat DATETIME,
    FOREIGN KEY (MaPhong) REFERENCES PHONG(MaPhong)
);

CREATE TABLE CHITIETNINIBAR (
    MaChiTietMinibar INT PRIMARY KEY IDENTITY(1,1),
    MaMinibar INT NOT NULL,
    MaNhanPhong INT NOT NULL,
    TenHangHoa VARCHAR(100) NOT NULL,
    SoLuong INT NOT NULL,
    Gia DECIMAL(18,0) NOT NULL,
    ThanhTien DECIMAL(18,0) NOT NULL,
    NgayLapBan DATETIME NOT NULL,
    NgayTao DATETIME NOT NULL DEFAULT GETDATE(),
    FOREIGN KEY (MaMinibar) REFERENCES MINIBAR(MaMinibar),
    FOREIGN KEY (MaNhanPhong) REFERENCES NHANPHONG(MaNhanPhong)
);

CREATE TABLE BAOCAOHUHONG (
    MaBaoCaoHuHong INT PRIMARY KEY IDENTITY(1,1),
    MaPhong INT NOT NULL,
    MaNhanPhong INT NOT NULL,
    NoiDungHuHong VARCHAR(500),
    MucDo VARCHAR(50),
    ChiPhiSuaChua DECIMAL(18,0) NOT NULL DEFAULT 0,
    NgayBaoCao DATETIME NOT NULL DEFAULT GETDATE(),
    MaNhanVienBaoCao INT NOT NULL,
    TrangThai VARCHAR(50) NOT NULL DEFAULT 'Chưa sửa',
    NgayCapNhat DATETIME,
    FOREIGN KEY (MaPhong) REFERENCES PHONG(MaPhong),
    FOREIGN KEY (MaNhanPhong) REFERENCES NHANPHONG(MaNhanPhong),
    FOREIGN KEY (MaNhanVienBaoCao) REFERENCES NHANVIEN(MaNhanVien)
);

CREATE TABLE XACNHANDONPHONG (
    MaXacNhanDonPhong INT PRIMARY KEY IDENTITY(1,1),
    MaPhong INT NOT NULL,
    MaNhanPhong INT NOT NULL,
    MaNhanVien INT NOT NULL,
    NgayGioDonPhong DATETIME NOT NULL,
    TrangThaiSachSe VARCHAR(50),
    GhiChu VARCHAR(500),
    NgayXacNhan DATETIME NOT NULL DEFAULT GETDATE(),
    NgayCapNhat DATETIME,
    FOREIGN KEY (MaPhong) REFERENCES PHONG(MaPhong),
    FOREIGN KEY (MaNhanPhong) REFERENCES NHANPHONG(MaNhanPhong),
    FOREIGN KEY (MaNhanVien) REFERENCES NHANVIEN(MaNhanVien)
);

CREATE TABLE HOADON (
    MaHoaDon INT PRIMARY KEY IDENTITY(1,1),
    MaTraPhong INT NOT NULL,
    MaKH INT NOT NULL,
    NgayLapHoaDon DATETIME NOT NULL DEFAULT GETDATE(),
    TenKhachHang VARCHAR(100),
    DiaChiKhachHang VARCHAR(200),
    SDTKhachHang VARCHAR(20),
    MaPhong INT NOT NULL,
    SoPhong VARCHAR(10),
    NgayNhan DATETIME NOT NULL,
    NgayTra DATETIME NOT NULL,
    LoaiThue VARCHAR(50),
    TienPhong DECIMAL(18,0) NOT NULL,
    TongPhuPhi DECIMAL(18,0) NOT NULL DEFAULT 0,
    TongMinibar DECIMAL(18,0) NOT NULL DEFAULT 0,
    ChiPhiHuHong DECIMAL(18,0) NOT NULL DEFAULT 0,
    TienCocDaTru DECIMAL(18,0) NOT NULL DEFAULT 0,
    TongThanhToan DECIMAL(18,0) NOT NULL,
    SoTienCanThanhToan DECIMAL(18,0) NOT NULL,
    TrangThai VARCHAR(50) NOT NULL DEFAULT 'Chưa thanh toán',
    NgayCanTraTienQuaHan DATETIME,
    NgayTao DATETIME NOT NULL DEFAULT GETDATE(),
    NgayCapNhat DATETIME,
    FOREIGN KEY (MaTraPhong) REFERENCES TRAPHONG(MaTraPhong),
    FOREIGN KEY (MaKH) REFERENCES KHACHHANG(MaKH),
    FOREIGN KEY (MaPhong) REFERENCES PHONG(MaPhong)
);

PRINT 'Part 3: New feature tables đã được tạo thành công!';
GO

-- ============================================
-- SAMPLE DATA FOR TESTING
-- ============================================

INSERT INTO LOAIPHONG (TenLoai, GiaGio, GiaNgay, GiaDem, MucPhuPhiQuaGio, MoTa) VALUES
('Phòng Standard', 150000, 800000, 600000, 50000, 'Phòng đơn giản'),
('Phòng Deluxe', 250000, 1200000, 900000, 75000, 'Phòng cao cấp'),
('Phòng VIP', 400000, 1800000, 1300000, 100000, 'Phòng VIP với tiện nghi đầy đủ');

INSERT INTO PHONG (SoPhong, MaLoai, TrangThai) VALUES
('101', 1, 'Trống'),
('102', 1, 'Trống'),
('201', 2, 'Trống'),
('202', 2, 'Đang thuê'),
('301', 3, 'Trống');

INSERT INTO KHACHHANG (TenKH, SDT) VALUES
('Nguyễn Văn An', '0912345678'),
('Trần Thị Bình', '0987654321'),
('Lê Minh Cường', '0945678901');

INSERT INTO PHUPHI (TenPhuPhi, DonGia) VALUES
('Giặt ủi', 50000),
('Dọn phòng thêm', 30000),
('Phục vụ phòng', 100000),
('Internet', 10000);

PRINT '';
PRINT '========== ✅ DATABASE SETUP HOÀN THÀNH ==========';
PRINT 'Database: concak';
PRINT 'Server: .\SQLEXPRESS (hoặc localhost)';
PRINT 'Tất cả bảng và dữ liệu mẫu đã sẵn sàng!';
PRINT 'Bạn có thể bắt đầu chạy ứng dụng ngay!';
GO
