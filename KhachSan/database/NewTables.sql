-- ============================================
-- SCRIPT TẠO CÁC BẢNG MỚI
-- ============================================

-- Bảng NHANVIEN (Nhân viên)
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'NHANVIEN')
BEGIN
    CREATE TABLE NHANVIEN (
        MaNhanVien INT PRIMARY KEY IDENTITY(1,1),
        HoTen NVARCHAR(100) NOT NULL,
        Chucvu NVARCHAR(50) NOT NULL, -- Lễ tân, Kiểm phòng, Cleaning staff, etc.
        SDT NVARCHAR(20),
        Email NVARCHAR(100),
        LuongCoBan DECIMAL(18,0) NOT NULL DEFAULT 0,
        NgayVaoLam DATETIME NOT NULL,
        TrangThai NVARCHAR(20) NOT NULL DEFAULT 'Đang làm', -- Đang làm, Nghỉ việc, Tạm dừng
        NgayTao DATETIME NOT NULL DEFAULT GETDATE(),
        NgayCapNhat DATETIME
    );
    PRINT 'Bảng NHANVIEN đã được tạo thành công.';
END
ELSE
    PRINT 'Bảng NHANVIEN đã tồn tại.';

-- Bảng MINIBAR (Minibar phòng)
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'MINIBAR')
BEGIN
    CREATE TABLE MINIBAR (
        MaMinibar INT PRIMARY KEY IDENTITY(1,1),
        MaPhong INT NOT NULL,
        TenMinibar NVARCHAR(100),
        NgayTao DATETIME NOT NULL DEFAULT GETDATE(),
        NgayCapNhat DATETIME,
        FOREIGN KEY (MaPhong) REFERENCES PHONG(MaPhong)
    );
    PRINT 'Bảng MINIBAR đã được tạo thành công.';
END
ELSE
    PRINT 'Bảng MINIBAR đã tồn tại.';

-- Bảng CHITIETNINIBAR (Chi tiết minibar - đồ uống/ăn sử dụng)
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'CHITIETNINIBAR')
BEGIN
    CREATE TABLE CHITIETNINIBAR (
        MaChiTietMinibar INT PRIMARY KEY IDENTITY(1,1),
        MaMinibar INT NOT NULL,
        MaNhanPhong INT NOT NULL,
        TenHangHoa NVARCHAR(100) NOT NULL,
        SoLuong INT NOT NULL,
        Gia DECIMAL(18,0) NOT NULL,
        ThanhTien DECIMAL(18,0) NOT NULL,
        NgayLapBan DATETIME NOT NULL,
        NgayTao DATETIME NOT NULL DEFAULT GETDATE(),
        FOREIGN KEY (MaMinibar) REFERENCES MINIBAR(MaMinibar),
        FOREIGN KEY (MaNhanPhong) REFERENCES NHANPHONG(MaNhanPhong)
    );
    PRINT 'Bảng CHITIETNINIBAR đã được tạo thành công.';
END
ELSE
    PRINT 'Bảng CHITIETNINIBAR đã tồn tại.';

-- Bảng BAOCAOHUHONG (Báo cáo hư hỏng phòng)
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'BAOCAOHUHONG')
BEGIN
    CREATE TABLE BAOCAOHUHONG (
        MaBaoCaoHuHong INT PRIMARY KEY IDENTITY(1,1),
        MaPhong INT NOT NULL,
        MaNhanPhong INT NOT NULL,
        NoiDungHuHong NVARCHAR(500),
        MucDo NVARCHAR(50), -- Nhẹ (Light), Trung bình (Medium), Nặng (Severe)
        ChiPhiSuaChua DECIMAL(18,0) NOT NULL DEFAULT 0,
        NgayBaoCao DATETIME NOT NULL DEFAULT GETDATE(),
        MaNhanVienBaoCao INT NOT NULL,
        TrangThai NVARCHAR(50) NOT NULL DEFAULT 'Chưa sửa', -- Chưa sửa, Đang sửa, Đã sửa
        NgayCapNhat DATETIME,
        FOREIGN KEY (MaPhong) REFERENCES PHONG(MaPhong),
        FOREIGN KEY (MaNhanPhong) REFERENCES NHANPHONG(MaNhanPhong),
        FOREIGN KEY (MaNhanVienBaoCao) REFERENCES NHANVIEN(MaNhanVien)
    );
    PRINT 'Bảng BAOCAOHUHONG đã được tạo thành công.';
END
ELSE
    PRINT 'Bảng BAOCAOHUHONG đã tồn tại.';

-- Bảng XACNHANDONPHONG (Xác nhận dọn phòng)
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'XACNHANDONPHONG')
BEGIN
    CREATE TABLE XACNHANDONPHONG (
        MaXacNhanDonPhong INT PRIMARY KEY IDENTITY(1,1),
        MaPhong INT NOT NULL,
        MaNhanPhong INT NOT NULL,
        MaNhanVien INT NOT NULL, -- Nhân viên kiểm phòng
        NgayGioDonPhong DATETIME NOT NULL,
        TrangThaiSachSe NVARCHAR(50), -- Sạch sẽ (Clean), Có vấn đề (Issue), Cần dọn lại (Needs Cleaning)
        GhiChu NVARCHAR(500),
        NgayXacNhan DATETIME NOT NULL DEFAULT GETDATE(),
        NgayCapNhat DATETIME,
        FOREIGN KEY (MaPhong) REFERENCES PHONG(MaPhong),
        FOREIGN KEY (MaNhanPhong) REFERENCES NHANPHONG(MaNhanPhong),
        FOREIGN KEY (MaNhanVien) REFERENCES NHANVIEN(MaNhanVien)
    );
    PRINT 'Bảng XACNHANDONPHONG đã được tạo thành công.';
END
ELSE
    PRINT 'Bảng XACNHANDONPHONG đã tồn tại.';

-- Bảng HOADON (Hóa đơn)
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'HOADON')
BEGIN
    CREATE TABLE HOADON (
        MaHoaDon INT PRIMARY KEY IDENTITY(1,1),
        MaTraPhong INT NOT NULL,
        MaKH INT NOT NULL,
        NgayLapHoaDon DATETIME NOT NULL DEFAULT GETDATE(),
        TenKhachHang NVARCHAR(100),
        DiaChiKhachHang NVARCHAR(200),
        SDTKhachHang NVARCHAR(20),
        MaPhong INT NOT NULL,
        SoPhong NVARCHAR(10),
        NgayNhan DATETIME NOT NULL,
        NgayTra DATETIME NOT NULL,
        LoaiThue NVARCHAR(50),
        TienPhong DECIMAL(18,0) NOT NULL,
        TongPhuPhi DECIMAL(18,0) NOT NULL DEFAULT 0,
        TongMinibar DECIMAL(18,0) NOT NULL DEFAULT 0,
        ChiPhiHuHong DECIMAL(18,0) NOT NULL DEFAULT 0,
        TienCocDaTru DECIMAL(18,0) NOT NULL DEFAULT 0,
        TongThanhToan DECIMAL(18,0) NOT NULL,
        SoTienCanThanhToan DECIMAL(18,0) NOT NULL,
        TrangThai NVARCHAR(50) NOT NULL DEFAULT 'Chưa thanh toán', -- Chưa thanh toán, Đã thanh toán, Hủy
        NgayCanTraTienQuaHan DATETIME,
        NgayTao DATETIME NOT NULL DEFAULT GETDATE(),
        NgayCapNhat DATETIME,
        FOREIGN KEY (MaTraPhong) REFERENCES TRAPHONG(MaTraPhong),
        FOREIGN KEY (MaKH) REFERENCES KHACHHANG(MaKH),
        FOREIGN KEY (MaPhong) REFERENCES PHONG(MaPhong)
    );
    PRINT 'Bảng HOADON đã được tạo thành công.';
END
ELSE
    PRINT 'Bảng HOADON đã tồn tại.';

PRINT '';
PRINT '========== TẤT CẢ CÁC BẢNG MỚI ĐÃ ĐƯỢC TẠO THÀNH CÔNG ==========';
