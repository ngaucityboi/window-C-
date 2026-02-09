-- ============================================
-- HOTEL MANAGEMENT SYSTEM - DATABASE SETUP
-- MySQL Script cho phpMyAdmin
-- ============================================
-- 📋 HƯỚNG DẪN IMPORT:
-- 1. Đăng nhập phpMyAdmin (http://localhost/phpmyadmin)
-- 2. Copy toàn bộ nội dung file này
-- 3. Vào tab "SQL" 
-- 4. Paste code vào ô text
-- 5. Click "Go" để chạy
-- ✅ DONE! Database đã sẵn sàng!
-- ============================================

-- ============================================
-- PART 1: CREATE DATABASE & MAIN TABLES
-- ============================================

DROP DATABASE IF EXISTS khachsan;
CREATE DATABASE khachsan CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE khachsan;

CREATE TABLE LOAIPHONG (
    MaLoai INT PRIMARY KEY AUTO_INCREMENT,
    TenLoai VARCHAR(50) NOT NULL,
    GiaGio DECIMAL(18,0) NOT NULL,
    GiaNgay DECIMAL(18,0) NOT NULL,
    GiaDem DECIMAL(18,0) NOT NULL,
    MucPhuPhiQuaGio DECIMAL(18,0) NOT NULL,
    MoTa VARCHAR(200)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE PHONG (
    MaPhong INT PRIMARY KEY AUTO_INCREMENT,
    SoPhong VARCHAR(10) NOT NULL,
    MaLoai INT NOT NULL,
    TrangThai VARCHAR(20) NOT NULL,
    FOREIGN KEY (MaLoai) REFERENCES LOAIPHONG(MaLoai)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE KHACHHANG (
    MaKH INT PRIMARY KEY AUTO_INCREMENT,
    TenKH VARCHAR(100) NOT NULL,
    SDT VARCHAR(20) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE DATPHONG (
    MaDatPhong INT PRIMARY KEY AUTO_INCREMENT,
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
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE NHANPHONG (
    MaNhanPhong INT PRIMARY KEY AUTO_INCREMENT,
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
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE TRAPHONG (
    MaTraPhong INT PRIMARY KEY AUTO_INCREMENT,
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
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE PHUPHI (
    MaPhuPhi INT PRIMARY KEY AUTO_INCREMENT,
    TenPhuPhi VARCHAR(100) NOT NULL,
    DonGia DECIMAL(18,0) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE CHITIET_PHUPHI (
    MaCTPP INT PRIMARY KEY AUTO_INCREMENT,
    MaTraPhong INT NOT NULL,
    MaPhuPhi INT NOT NULL,
    SoLuong INT NOT NULL,
    ThanhTien DECIMAL(18,0) NOT NULL,
    NgayGioTao DATETIME NOT NULL,
    FOREIGN KEY (MaTraPhong) REFERENCES TRAPHONG(MaTraPhong),
    FOREIGN KEY (MaPhuPhi) REFERENCES PHUPHI(MaPhuPhi)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE LICHSU (
    MaLS INT PRIMARY KEY AUTO_INCREMENT,
    LoaiGiaoDich VARCHAR(50) NOT NULL,
    NoiDung VARCHAR(2000) NOT NULL,
    ThoiGian DATETIME NOT NULL,
    MaPhong INT,
    MaKH INT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================
-- PART 2: AUTHORIZATION TABLES & SETTINGS
-- ============================================

CREATE TABLE ROLE (
    MaRole INT PRIMARY KEY AUTO_INCREMENT,
    TenRole VARCHAR(100) NOT NULL UNIQUE,
    MoTa VARCHAR(500),
    KichHoat TINYINT(1) DEFAULT 1,
    NgayTao DATETIME DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE PERMISSION (
    MaPermission INT PRIMARY KEY AUTO_INCREMENT,
    Module VARCHAR(50) NOT NULL,
    Action VARCHAR(50) NOT NULL,
    MoTa VARCHAR(500),
    KichHoat TINYINT(1) DEFAULT 1,
    NgayTao DATETIME DEFAULT CURRENT_TIMESTAMP,
    UNIQUE(Module, Action)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE ROLE_PERMISSION (
    MaRolePermission INT PRIMARY KEY AUTO_INCREMENT,
    MaRole INT NOT NULL,
    MaPermission INT NOT NULL,
    NgayTao DATETIME DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (MaRole) REFERENCES ROLE(MaRole) ON DELETE CASCADE,
    FOREIGN KEY (MaPermission) REFERENCES PERMISSION(MaPermission) ON DELETE CASCADE,
    UNIQUE(MaRole, MaPermission)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE USER_ROLE (
    MaUserRole INT PRIMARY KEY AUTO_INCREMENT,
    MaUser INT NOT NULL,
    LoaiUser VARCHAR(50) NOT NULL,
    MaRole INT NOT NULL,
    NgayGan DATETIME DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (MaRole) REFERENCES ROLE(MaRole) ON DELETE CASCADE,
    UNIQUE(MaUser, LoaiUser)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- INSERT CÁC VAI TRÒ MẶC ĐỊNH
INSERT IGNORE INTO ROLE (TenRole, MoTa, KichHoat, NgayTao)
VALUES 
    ('Admin', 'Quản trị viên hệ thống - Toàn quyền hạn', 1, NOW()),
    ('LeTan', 'Nhân viên lễ tân - Quản lý khách hàng và đặt phòng', 1, NOW()),
    ('KiemPhong', 'Nhân viên kiểm phòng - Quản lý trạng thái phòng', 1, NOW());

-- INSERT CÁC QUYỀN HẠN MẶC ĐỊNH
INSERT IGNORE INTO PERMISSION (Module, Action, MoTa, KichHoat) VALUES 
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

-- GÁN QUYỀN HẠN CHO ROLE Admin: Toàn bộ quyền
INSERT IGNORE INTO ROLE_PERMISSION (MaRole, MaPermission, NgayTao)
SELECT r.MaRole, p.MaPermission, NOW()
FROM ROLE r, PERMISSION p
WHERE r.TenRole = 'Admin';

-- GÁN QUYỀN HẠN CHO ROLE LeTan
INSERT IGNORE INTO ROLE_PERMISSION (MaRole, MaPermission, NgayTao)
SELECT r.MaRole, p.MaPermission, NOW()
FROM ROLE r, PERMISSION p
WHERE r.TenRole = 'LeTan' AND p.Module IN ('KhachHang', 'DatPhong', 'NhanPhong', 'Phong');

-- GÁN QUYỀN HẠN CHO ROLE KiemPhong
INSERT IGNORE INTO ROLE_PERMISSION (MaRole, MaPermission, NgayTao)
SELECT r.MaRole, p.MaPermission, NOW()
FROM ROLE r, PERMISSION p
WHERE r.TenRole = 'KiemPhong' AND p.Module IN ('Phong', 'TraPhong', 'NhanPhong');

-- ============================================
-- PART 3: NEW FEATURE TABLES
-- ============================================

-- Bảng NHANVIEN (Nhân viên)
CREATE TABLE NHANVIEN (
    MaNhanVien INT PRIMARY KEY AUTO_INCREMENT,
    HoTen VARCHAR(100) NOT NULL,
    Chucvu VARCHAR(50) NOT NULL,
    SDT VARCHAR(20),
    Email VARCHAR(100),
    LuongCoBan DECIMAL(18,0) NOT NULL DEFAULT 0,
    NgayVaoLam DATETIME NOT NULL,
    TrangThai VARCHAR(20) NOT NULL DEFAULT 'Đang làm',
    NgayTao DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    NgayCapNhat DATETIME
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Bảng MINIBAR (Minibar phòng)
CREATE TABLE MINIBAR (
    MaMinibar INT PRIMARY KEY AUTO_INCREMENT,
    MaPhong INT NOT NULL,
    TenMinibar VARCHAR(100),
    NgayTao DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    NgayCapNhat DATETIME,
    FOREIGN KEY (MaPhong) REFERENCES PHONG(MaPhong)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Bảng CHITIETNINIBAR (Chi tiết minibar)
CREATE TABLE CHITIETNINIBAR (
    MaChiTietMinibar INT PRIMARY KEY AUTO_INCREMENT,
    MaMinibar INT NOT NULL,
    MaNhanPhong INT NOT NULL,
    TenHangHoa VARCHAR(100) NOT NULL,
    SoLuong INT NOT NULL,
    Gia DECIMAL(18,0) NOT NULL,
    ThanhTien DECIMAL(18,0) NOT NULL,
    NgayLapBan DATETIME NOT NULL,
    NgayTao DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (MaMinibar) REFERENCES MINIBAR(MaMinibar),
    FOREIGN KEY (MaNhanPhong) REFERENCES NHANPHONG(MaNhanPhong)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Bảng BAOCAOHUHONG (Báo cáo hư hỏng phòng)
CREATE TABLE BAOCAOHUHONG (
    MaBaoCaoHuHong INT PRIMARY KEY AUTO_INCREMENT,
    MaPhong INT NOT NULL,
    MaNhanPhong INT NOT NULL,
    NoiDungHuHong VARCHAR(500),
    MucDo VARCHAR(50),
    ChiPhiSuaChua DECIMAL(18,0) NOT NULL DEFAULT 0,
    NgayBaoCao DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    MaNhanVienBaoCao INT NOT NULL,
    TrangThai VARCHAR(50) NOT NULL DEFAULT 'Chưa sửa',
    NgayCapNhat DATETIME,
    FOREIGN KEY (MaPhong) REFERENCES PHONG(MaPhong),
    FOREIGN KEY (MaNhanPhong) REFERENCES NHANPHONG(MaNhanPhong),
    FOREIGN KEY (MaNhanVienBaoCao) REFERENCES NHANVIEN(MaNhanVien)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Bảng XACNHANDONPHONG (Xác nhận dọn phòng)
CREATE TABLE XACNHANDONPHONG (
    MaXacNhanDonPhong INT PRIMARY KEY AUTO_INCREMENT,
    MaPhong INT NOT NULL,
    MaNhanPhong INT NOT NULL,
    MaNhanVien INT NOT NULL,
    NgayGioDonPhong DATETIME NOT NULL,
    TrangThaiSachSe VARCHAR(50),
    GhiChu VARCHAR(500),
    NgayXacNhan DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    NgayCapNhat DATETIME,
    FOREIGN KEY (MaPhong) REFERENCES PHONG(MaPhong),
    FOREIGN KEY (MaNhanPhong) REFERENCES NHANPHONG(MaNhanPhong),
    FOREIGN KEY (MaNhanVien) REFERENCES NHANVIEN(MaNhanVien)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Bảng HOADON (Hóa đơn)
CREATE TABLE HOADON (
    MaHoaDon INT PRIMARY KEY AUTO_INCREMENT,
    MaTraPhong INT NOT NULL,
    MaKH INT NOT NULL,
    NgayLapHoaDon DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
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
    NgayTao DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    NgayCapNhat DATETIME,
    FOREIGN KEY (MaTraPhong) REFERENCES TRAPHONG(MaTraPhong),
    FOREIGN KEY (MaKH) REFERENCES KHACHHANG(MaKH),
    FOREIGN KEY (MaPhong) REFERENCES PHONG(MaPhong)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================
-- DỮ LIỆU MẪU ĐỂ TEST
-- ============================================

-- Insert dữ liệu mẫu vào LOAIPHONG
INSERT IGNORE INTO LOAIPHONG (TenLoai, GiaGio, GiaNgay, GiaDem, MucPhuPhiQuaGio, MoTa) VALUES
('Phòng Standard', 150000, 800000, 600000, 50000, 'Phòng đơn giản'),
('Phòng Deluxe', 250000, 1200000, 900000, 75000, 'Phòng cao cấp'),
('Phòng VIP', 400000, 1800000, 1300000, 100000, 'Phòng VIP với tiện nghi đầy đủ');

-- Insert dữ liệu mẫu vào PHONG
INSERT IGNORE INTO PHONG (SoPhong, MaLoai, TrangThai) VALUES
('101', 1, 'Trống'),
('102', 1, 'Trống'),
('201', 2, 'Trống'),
('202', 2, 'Đang thuê'),
('301', 3, 'Trống');

-- Insert dữ liệu mẫu vào KHACHHANG
INSERT IGNORE INTO KHACHHANG (TenKH, SDT) VALUES
('Nguyễn Văn An', '0912345678'),
('Trần Thị Bình', '0987654321'),
('Lê Minh Cường', '0945678901');

-- Insert dữ liệu mẫu vào PHUPHI
INSERT IGNORE INTO PHUPHI (TenPhuPhi, DonGia) VALUES
('Giặt ủi', 50000),
('Dọn phòng thêm', 30000),
('Phục vụ phòng', 100000),
('Internet', 10000);

-- Insert USER TÀI KHOẢN TEST (do tôi chưa tạo bảng USER riêng, để API xử lý)
-- Bạn có thể tạo tài khoản qua API endpoint: POST /api/auth/register-admin

PRINT 'Database khachsan đã được tạo thành công!';
PRINT 'Tất cả bảng và dữ liệu mẫu đã sẵn sàng!';
PRINT 'Bạn có thể bắt đầu chạy ứng dụng ngay!';

