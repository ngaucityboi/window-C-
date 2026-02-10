-- phpMyAdmin SQL Dump
-- version 5.2.2
-- https://www.phpmyadmin.net/
--
-- Host: localhost:3306
-- Generation Time: Feb 10, 2026 at 06:46 AM
-- Server version: 8.4.3
-- PHP Version: 8.3.16

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `concak`
--

-- --------------------------------------------------------

--
-- Table structure for table `baocaohuhong`
--

CREATE TABLE `baocaohuhong` (
  `MaBaoCaoHuHong` int NOT NULL,
  `MaPhong` int NOT NULL,
  `MaNhanPhong` int NOT NULL,
  `NoiDungHuHong` varchar(500) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `MucDo` varchar(50) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `ChiPhiSuaChua` decimal(18,0) NOT NULL DEFAULT '0',
  `NgayBaoCao` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `MaNhanVienBaoCao` int NOT NULL,
  `TrangThai` varchar(50) COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT 'Chưa sửa',
  `NgayCapNhat` datetime DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------

--
-- Table structure for table `chitietminibar`
--

CREATE TABLE `chitietminibar` (
  `MaChiTietMinibar` int NOT NULL,
  `MaMinibar` int NOT NULL,
  `MaNhanPhong` int NOT NULL,
  `TenHangHoa` varchar(100) COLLATE utf8mb4_unicode_ci NOT NULL,
  `SoLuong` int NOT NULL,
  `Gia` decimal(18,0) NOT NULL,
  `ThanhTien` decimal(18,0) NOT NULL,
  `NgayLapBan` datetime NOT NULL,
  `NgayTao` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------

--
-- Table structure for table `chitiet_phuphi`
--

CREATE TABLE `chitiet_phuphi` (
  `MaCTPP` int NOT NULL,
  `MaTraPhong` int NOT NULL,
  `MaPhuPhi` int NOT NULL,
  `SoLuong` int NOT NULL,
  `ThanhTien` decimal(18,0) NOT NULL,
  `NgayGioTao` datetime NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------

--
-- Table structure for table `datphong`
--

CREATE TABLE `datphong` (
  `MaDatPhong` int NOT NULL,
  `MaKH` int NOT NULL,
  `MaPhong` int NOT NULL,
  `NgayDen` date NOT NULL,
  `GioDen` time NOT NULL,
  `NgayDi` date NOT NULL,
  `GioDi` time NOT NULL,
  `LoaiThue` varchar(20) COLLATE utf8mb4_unicode_ci NOT NULL,
  `SoGioDat` int DEFAULT NULL,
  `SoDemDat` int DEFAULT NULL,
  `TienCoc` decimal(18,0) NOT NULL,
  `TrangThaiDat` varchar(20) COLLATE utf8mb4_unicode_ci NOT NULL,
  `LoaiDat` varchar(20) COLLATE utf8mb4_unicode_ci NOT NULL,
  `NgayGioTao` datetime NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------

--
-- Table structure for table `hoadon`
--

CREATE TABLE `hoadon` (
  `MaHoaDon` int NOT NULL,
  `MaTraPhong` int NOT NULL,
  `MaKH` int NOT NULL,
  `NgayLapHoaDon` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `TenKhachHang` varchar(100) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `DiaChiKhachHang` varchar(200) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `SDTKhachHang` varchar(20) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `MaPhong` int NOT NULL,
  `SoPhong` varchar(10) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `NgayNhan` datetime NOT NULL,
  `NgayTra` datetime NOT NULL,
  `LoaiThue` varchar(50) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `TienPhong` decimal(18,0) NOT NULL,
  `TongPhuPhi` decimal(18,0) NOT NULL DEFAULT '0',
  `TongMinibar` decimal(18,0) NOT NULL DEFAULT '0',
  `ChiPhiHuHong` decimal(18,0) NOT NULL DEFAULT '0',
  `TienCocDaTru` decimal(18,0) NOT NULL DEFAULT '0',
  `TongThanhToan` decimal(18,0) NOT NULL,
  `SoTienCanThanhToan` decimal(18,0) NOT NULL,
  `TrangThai` varchar(50) COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT 'Chưa thanh toán',
  `NgayCanTraTienQuaHan` datetime DEFAULT NULL,
  `NgayTao` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `NgayCapNhat` datetime DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------

--
-- Table structure for table `khachhang`
--

CREATE TABLE `khachhang` (
  `MaKH` int NOT NULL,
  `TenKH` varchar(100) COLLATE utf8mb4_unicode_ci NOT NULL,
  `SDT` varchar(20) COLLATE utf8mb4_unicode_ci NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `khachhang`
--

INSERT INTO `khachhang` (`MaKH`, `TenKH`, `SDT`) VALUES
(1, 'Nguyễn Văn An', '0912345678'),
(2, 'Trần Thị Bình', '0987654321'),
(3, 'Lê Minh Cường', '0945678901');

-- --------------------------------------------------------

--
-- Table structure for table `lichsu`
--

CREATE TABLE `lichsu` (
  `MaLS` int NOT NULL,
  `LoaiGiaoDich` varchar(50) COLLATE utf8mb4_unicode_ci NOT NULL,
  `NoiDung` varchar(2000) COLLATE utf8mb4_unicode_ci NOT NULL,
  `ThoiGian` datetime NOT NULL,
  `MaPhong` int DEFAULT NULL,
  `MaKH` int DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------

--
-- Table structure for table `loaiphong`
--

CREATE TABLE `loaiphong` (
  `MaLoai` int NOT NULL,
  `TenLoai` varchar(50) COLLATE utf8mb4_unicode_ci NOT NULL,
  `GiaGio` decimal(18,0) NOT NULL,
  `GiaNgay` decimal(18,0) NOT NULL,
  `GiaDem` decimal(18,0) NOT NULL,
  `MucPhuPhiQuaGio` decimal(18,0) NOT NULL,
  `MoTa` varchar(200) COLLATE utf8mb4_unicode_ci DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `loaiphong`
--

INSERT INTO `loaiphong` (`MaLoai`, `TenLoai`, `GiaGio`, `GiaNgay`, `GiaDem`, `MucPhuPhiQuaGio`, `MoTa`) VALUES
(1, 'Phòng Standard', 150000, 800000, 600000, 50000, 'Phòng đơn giản'),
(2, 'Phòng Deluxe', 250000, 1200000, 900000, 75000, 'Phòng cao cấp'),
(3, 'Phòng VIP', 400000, 1800000, 1300000, 100000, 'Phòng VIP với tiện nghi đầy đủ');

-- --------------------------------------------------------

--
-- Table structure for table `minibar`
--

CREATE TABLE `minibar` (
  `MaMinibar` int NOT NULL,
  `MaPhong` int NOT NULL,
  `TenMinibar` varchar(100) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `NgayTao` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `NgayCapNhat` datetime DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------

--
-- Table structure for table `nhanphong`
--

CREATE TABLE `nhanphong` (
  `MaNhanPhong` int NOT NULL,
  `MaPhong` int NOT NULL,
  `MaKH` int NOT NULL,
  `NgayGioNhan` datetime NOT NULL,
  `NgayGioDuKienTra` datetime NOT NULL,
  `LoaiNhanPhong` varchar(20) COLLATE utf8mb4_unicode_ci NOT NULL,
  `LoaiThue` varchar(20) COLLATE utf8mb4_unicode_ci NOT NULL,
  `SoGio` int DEFAULT NULL,
  `SoDem` int DEFAULT NULL,
  `MaDatPhong` int DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------

--
-- Table structure for table `nhanvien`
--

CREATE TABLE `nhanvien` (
  `MaNhanVien` int NOT NULL,
  `HoTen` varchar(100) COLLATE utf8mb4_unicode_ci NOT NULL,
  `Chucvu` varchar(50) COLLATE utf8mb4_unicode_ci NOT NULL,
  `SDT` varchar(20) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `Email` varchar(100) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `LuongCoBan` decimal(18,0) NOT NULL DEFAULT '0',
  `NgayVaoLam` datetime NOT NULL,
  `TrangThai` varchar(20) COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT 'Đang làm',
  `NgayTao` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `NgayCapNhat` datetime DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------

--
-- Table structure for table `permission`
--

CREATE TABLE `permission` (
  `MaPermission` int NOT NULL,
  `Module` varchar(50) COLLATE utf8mb4_unicode_ci NOT NULL,
  `Action` varchar(50) COLLATE utf8mb4_unicode_ci NOT NULL,
  `MoTa` varchar(500) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `KichHoat` tinyint(1) DEFAULT '1',
  `NgayTao` datetime DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `permission`
--

INSERT INTO `permission` (`MaPermission`, `Module`, `Action`, `MoTa`, `KichHoat`, `NgayTao`) VALUES
(1, 'KhachHang', 'View', 'Xem danh sách khách hàng', 1, '2026-02-09 21:08:15'),
(2, 'KhachHang', 'Create', 'Thêm khách hàng mới', 1, '2026-02-09 21:08:15'),
(3, 'KhachHang', 'Update', 'Cập nhật thông tin khách hàng', 1, '2026-02-09 21:08:15'),
(4, 'KhachHang', 'Delete', 'Xóa khách hàng', 1, '2026-02-09 21:08:15'),
(5, 'Phong', 'View', 'Xem danh sách phòng', 1, '2026-02-09 21:08:15'),
(6, 'Phong', 'Create', 'Thêm phòng mới', 1, '2026-02-09 21:08:15'),
(7, 'Phong', 'Update', 'Cập nhật thông tin phòng', 1, '2026-02-09 21:08:15'),
(8, 'Phong', 'Delete', 'Xóa phòng', 1, '2026-02-09 21:08:15'),
(9, 'DatPhong', 'View', 'Xem danh sách đặt phòng', 1, '2026-02-09 21:08:15'),
(10, 'DatPhong', 'Create', 'Tạo đặt phòng mới', 1, '2026-02-09 21:08:15'),
(11, 'DatPhong', 'Update', 'Cập nhật đặt phòng', 1, '2026-02-09 21:08:15'),
(12, 'DatPhong', 'Cancel', 'Hủy đặt phòng', 1, '2026-02-09 21:08:15'),
(13, 'NhanPhong', 'View', 'Xem danh sách nhận phòng', 1, '2026-02-09 21:08:15'),
(14, 'NhanPhong', 'Create', 'Nhận phòng', 1, '2026-02-09 21:08:15'),
(15, 'TraPhong', 'View', 'Xem danh sách trả phòng', 1, '2026-02-09 21:08:15'),
(16, 'TraPhong', 'Create', 'Trả phòng', 1, '2026-02-09 21:08:15'),
(17, 'PhuPhi', 'View', 'Xem danh sách phí dịch vụ', 1, '2026-02-09 21:08:15'),
(18, 'PhuPhi', 'Create', 'Thêm phí dịch vụ mới', 1, '2026-02-09 21:08:15'),
(19, 'PhuPhi', 'Update', 'Cập nhật phí dịch vụ', 1, '2026-02-09 21:08:15'),
(20, 'PhuPhi', 'Delete', 'Xóa phí dịch vụ', 1, '2026-02-09 21:08:15'),
(21, 'Admin', 'ManageRoles', 'Quản lý vai trò', 1, '2026-02-09 21:08:15'),
(22, 'Admin', 'ManageUsers', 'Quản lý người dùng', 1, '2026-02-09 21:08:15'),
(23, 'Admin', 'ViewReports', 'Xem báo cáo', 1, '2026-02-09 21:08:15');

-- --------------------------------------------------------

--
-- Table structure for table `phong`
--

CREATE TABLE `phong` (
  `MaPhong` int NOT NULL,
  `SoPhong` varchar(10) COLLATE utf8mb4_unicode_ci NOT NULL,
  `MaLoai` int NOT NULL,
  `TrangThai` varchar(20) COLLATE utf8mb4_unicode_ci NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `phong`
--

INSERT INTO `phong` (`MaPhong`, `SoPhong`, `MaLoai`, `TrangThai`) VALUES
(1, '101', 1, 'Trống'),
(2, '102', 1, 'Trống'),
(3, '201', 2, 'Trống'),
(4, '202', 2, 'Đang thuê'),
(5, '301', 3, 'Trống');

-- --------------------------------------------------------

--
-- Table structure for table `phuphi`
--

CREATE TABLE `phuphi` (
  `MaPhuPhi` int NOT NULL,
  `TenPhuPhi` varchar(100) COLLATE utf8mb4_unicode_ci NOT NULL,
  `DonGia` decimal(18,0) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `phuphi`
--

INSERT INTO `phuphi` (`MaPhuPhi`, `TenPhuPhi`, `DonGia`) VALUES
(1, 'Giặt ủi', 50000),
(2, 'Dọn phòng thêm', 30000),
(3, 'Phục vụ phòng', 100000),
(4, 'Internet', 10000);

-- --------------------------------------------------------

--
-- Table structure for table `role`
--

CREATE TABLE `role` (
  `MaRole` int NOT NULL,
  `TenRole` varchar(100) COLLATE utf8mb4_unicode_ci NOT NULL,
  `MoTa` varchar(500) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `KichHoat` tinyint(1) DEFAULT '1',
  `NgayTao` datetime DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `role`
--

INSERT INTO `role` (`MaRole`, `TenRole`, `MoTa`, `KichHoat`, `NgayTao`) VALUES
(1, 'Admin', 'Quản trị viên hệ thống - Toàn quyền hạn', 1, '2026-02-09 21:08:15'),
(2, 'LeTan', 'Nhân viên lễ tân - Quản lý khách hàng và đặt phòng', 1, '2026-02-09 21:08:15'),
(3, 'KiemPhong', 'Nhân viên kiểm phòng - Quản lý trạng thái phòng', 1, '2026-02-09 21:08:15');

-- --------------------------------------------------------

--
-- Table structure for table `role_permission`
--

CREATE TABLE `role_permission` (
  `MaRolePermission` int NOT NULL,
  `MaRole` int NOT NULL,
  `MaPermission` int NOT NULL,
  `NgayTao` datetime DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `role_permission`
--

INSERT INTO `role_permission` (`MaRolePermission`, `MaRole`, `MaPermission`, `NgayTao`) VALUES
(1, 1, 21, '2026-02-09 21:08:15'),
(2, 1, 22, '2026-02-09 21:08:15'),
(3, 1, 23, '2026-02-09 21:08:15'),
(4, 1, 12, '2026-02-09 21:08:15'),
(5, 1, 10, '2026-02-09 21:08:15'),
(6, 1, 11, '2026-02-09 21:08:15'),
(7, 1, 9, '2026-02-09 21:08:15'),
(8, 1, 2, '2026-02-09 21:08:15'),
(9, 1, 4, '2026-02-09 21:08:15'),
(10, 1, 3, '2026-02-09 21:08:15'),
(11, 1, 1, '2026-02-09 21:08:15'),
(12, 1, 14, '2026-02-09 21:08:15'),
(13, 1, 13, '2026-02-09 21:08:15'),
(14, 1, 6, '2026-02-09 21:08:15'),
(15, 1, 8, '2026-02-09 21:08:15'),
(16, 1, 7, '2026-02-09 21:08:15'),
(17, 1, 5, '2026-02-09 21:08:15'),
(18, 1, 18, '2026-02-09 21:08:15'),
(19, 1, 20, '2026-02-09 21:08:15'),
(20, 1, 19, '2026-02-09 21:08:15'),
(21, 1, 17, '2026-02-09 21:08:15'),
(22, 1, 16, '2026-02-09 21:08:15'),
(23, 1, 15, '2026-02-09 21:08:15'),
(32, 2, 12, '2026-02-09 21:08:15'),
(33, 2, 10, '2026-02-09 21:08:15'),
(34, 2, 11, '2026-02-09 21:08:15'),
(35, 2, 9, '2026-02-09 21:08:15'),
(36, 2, 2, '2026-02-09 21:08:15'),
(37, 2, 4, '2026-02-09 21:08:15'),
(38, 2, 3, '2026-02-09 21:08:15'),
(39, 2, 1, '2026-02-09 21:08:15'),
(40, 2, 14, '2026-02-09 21:08:15'),
(41, 2, 13, '2026-02-09 21:08:15'),
(42, 2, 6, '2026-02-09 21:08:15'),
(43, 2, 8, '2026-02-09 21:08:15'),
(44, 2, 7, '2026-02-09 21:08:15'),
(45, 2, 5, '2026-02-09 21:08:15'),
(47, 3, 14, '2026-02-09 21:08:15'),
(48, 3, 13, '2026-02-09 21:08:15'),
(49, 3, 6, '2026-02-09 21:08:15'),
(50, 3, 8, '2026-02-09 21:08:15'),
(51, 3, 7, '2026-02-09 21:08:15'),
(52, 3, 5, '2026-02-09 21:08:15'),
(53, 3, 16, '2026-02-09 21:08:15'),
(54, 3, 15, '2026-02-09 21:08:15');

-- --------------------------------------------------------

--
-- Table structure for table `traphong`
--

CREATE TABLE `traphong` (
  `MaTraPhong` int NOT NULL,
  `MaNhanPhong` int NOT NULL,
  `NgayGioTra` datetime NOT NULL,
  `NgayGioInHoaDon` datetime NOT NULL,
  `SoDem` int NOT NULL,
  `TienPhong` decimal(18,0) NOT NULL,
  `TongPhuPhi` decimal(18,0) NOT NULL,
  `TienCocDaTru` decimal(18,0) NOT NULL,
  `SoGioQuaHan` int DEFAULT NULL,
  `TienPhuPhiQuaHan` decimal(18,0) DEFAULT NULL,
  `TongThanhToan` decimal(18,0) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------

--
-- Table structure for table `user_role`
--

CREATE TABLE `user_role` (
  `MaUserRole` int NOT NULL,
  `MaUser` int NOT NULL,
  `LoaiUser` varchar(50) COLLATE utf8mb4_unicode_ci NOT NULL,
  `MaRole` int NOT NULL,
  `NgayGan` datetime DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------

--
-- Table structure for table `xacnhandonphong`
--

CREATE TABLE `xacnhandonphong` (
  `MaXacNhanDonPhong` int NOT NULL,
  `MaPhong` int NOT NULL,
  `MaNhanPhong` int NOT NULL,
  `MaNhanVien` int NOT NULL,
  `NgayGioDonPhong` datetime NOT NULL,
  `TrangThaiSachSe` varchar(50) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `GhiChu` varchar(500) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `NgayXacNhan` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `NgayCapNhat` datetime DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Indexes for dumped tables
--

--
-- Indexes for table `baocaohuhong`
--
ALTER TABLE `baocaohuhong`
  ADD PRIMARY KEY (`MaBaoCaoHuHong`),
  ADD KEY `MaPhong` (`MaPhong`),
  ADD KEY `MaNhanPhong` (`MaNhanPhong`),
  ADD KEY `MaNhanVienBaoCao` (`MaNhanVienBaoCao`);

--
-- Indexes for table `chitietminibar`
--
ALTER TABLE `chitietminibar`
  ADD PRIMARY KEY (`MaChiTietMinibar`),
  ADD KEY `MaMinibar` (`MaMinibar`),
  ADD KEY `MaNhanPhong` (`MaNhanPhong`);

--
-- Indexes for table `chitiet_phuphi`
--
ALTER TABLE `chitiet_phuphi`
  ADD PRIMARY KEY (`MaCTPP`),
  ADD KEY `MaTraPhong` (`MaTraPhong`),
  ADD KEY `MaPhuPhi` (`MaPhuPhi`);

--
-- Indexes for table `datphong`
--
ALTER TABLE `datphong`
  ADD PRIMARY KEY (`MaDatPhong`),
  ADD KEY `MaKH` (`MaKH`),
  ADD KEY `MaPhong` (`MaPhong`);

--
-- Indexes for table `hoadon`
--
ALTER TABLE `hoadon`
  ADD PRIMARY KEY (`MaHoaDon`),
  ADD KEY `MaTraPhong` (`MaTraPhong`),
  ADD KEY `MaKH` (`MaKH`),
  ADD KEY `MaPhong` (`MaPhong`);

--
-- Indexes for table `khachhang`
--
ALTER TABLE `khachhang`
  ADD PRIMARY KEY (`MaKH`);

--
-- Indexes for table `lichsu`
--
ALTER TABLE `lichsu`
  ADD PRIMARY KEY (`MaLS`);

--
-- Indexes for table `loaiphong`
--
ALTER TABLE `loaiphong`
  ADD PRIMARY KEY (`MaLoai`);

--
-- Indexes for table `minibar`
--
ALTER TABLE `minibar`
  ADD PRIMARY KEY (`MaMinibar`),
  ADD KEY `MaPhong` (`MaPhong`);

--
-- Indexes for table `nhanphong`
--
ALTER TABLE `nhanphong`
  ADD PRIMARY KEY (`MaNhanPhong`),
  ADD KEY `MaPhong` (`MaPhong`),
  ADD KEY `MaKH` (`MaKH`),
  ADD KEY `MaDatPhong` (`MaDatPhong`);

--
-- Indexes for table `nhanvien`
--
ALTER TABLE `nhanvien`
  ADD PRIMARY KEY (`MaNhanVien`);

--
-- Indexes for table `permission`
--
ALTER TABLE `permission`
  ADD PRIMARY KEY (`MaPermission`),
  ADD UNIQUE KEY `Module` (`Module`,`Action`);

--
-- Indexes for table `phong`
--
ALTER TABLE `phong`
  ADD PRIMARY KEY (`MaPhong`),
  ADD KEY `MaLoai` (`MaLoai`);

--
-- Indexes for table `phuphi`
--
ALTER TABLE `phuphi`
  ADD PRIMARY KEY (`MaPhuPhi`);

--
-- Indexes for table `role`
--
ALTER TABLE `role`
  ADD PRIMARY KEY (`MaRole`),
  ADD UNIQUE KEY `TenRole` (`TenRole`);

--
-- Indexes for table `role_permission`
--
ALTER TABLE `role_permission`
  ADD PRIMARY KEY (`MaRolePermission`),
  ADD UNIQUE KEY `MaRole` (`MaRole`,`MaPermission`),
  ADD KEY `MaPermission` (`MaPermission`);

--
-- Indexes for table `traphong`
--
ALTER TABLE `traphong`
  ADD PRIMARY KEY (`MaTraPhong`),
  ADD KEY `MaNhanPhong` (`MaNhanPhong`);

--
-- Indexes for table `user_role`
--
ALTER TABLE `user_role`
  ADD PRIMARY KEY (`MaUserRole`),
  ADD UNIQUE KEY `MaUser` (`MaUser`,`LoaiUser`),
  ADD KEY `MaRole` (`MaRole`);

--
-- Indexes for table `xacnhandonphong`
--
ALTER TABLE `xacnhandonphong`
  ADD PRIMARY KEY (`MaXacNhanDonPhong`),
  ADD KEY `MaPhong` (`MaPhong`),
  ADD KEY `MaNhanPhong` (`MaNhanPhong`),
  ADD KEY `MaNhanVien` (`MaNhanVien`);

--
-- AUTO_INCREMENT for dumped tables
--

--
-- AUTO_INCREMENT for table `baocaohuhong`
--
ALTER TABLE `baocaohuhong`
  MODIFY `MaBaoCaoHuHong` int NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT for table `chitietminibar`
--
ALTER TABLE `chitietminibar`
  MODIFY `MaChiTietMinibar` int NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT for table `chitiet_phuphi`
--
ALTER TABLE `chitiet_phuphi`
  MODIFY `MaCTPP` int NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT for table `datphong`
--
ALTER TABLE `datphong`
  MODIFY `MaDatPhong` int NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT for table `hoadon`
--
ALTER TABLE `hoadon`
  MODIFY `MaHoaDon` int NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT for table `khachhang`
--
ALTER TABLE `khachhang`
  MODIFY `MaKH` int NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=4;

--
-- AUTO_INCREMENT for table `lichsu`
--
ALTER TABLE `lichsu`
  MODIFY `MaLS` int NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT for table `loaiphong`
--
ALTER TABLE `loaiphong`
  MODIFY `MaLoai` int NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=4;

--
-- AUTO_INCREMENT for table `minibar`
--
ALTER TABLE `minibar`
  MODIFY `MaMinibar` int NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT for table `nhanphong`
--
ALTER TABLE `nhanphong`
  MODIFY `MaNhanPhong` int NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT for table `nhanvien`
--
ALTER TABLE `nhanvien`
  MODIFY `MaNhanVien` int NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT for table `permission`
--
ALTER TABLE `permission`
  MODIFY `MaPermission` int NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=24;

--
-- AUTO_INCREMENT for table `phong`
--
ALTER TABLE `phong`
  MODIFY `MaPhong` int NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=6;

--
-- AUTO_INCREMENT for table `phuphi`
--
ALTER TABLE `phuphi`
  MODIFY `MaPhuPhi` int NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=5;

--
-- AUTO_INCREMENT for table `role`
--
ALTER TABLE `role`
  MODIFY `MaRole` int NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=4;

--
-- AUTO_INCREMENT for table `role_permission`
--
ALTER TABLE `role_permission`
  MODIFY `MaRolePermission` int NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=55;

--
-- AUTO_INCREMENT for table `traphong`
--
ALTER TABLE `traphong`
  MODIFY `MaTraPhong` int NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT for table `user_role`
--
ALTER TABLE `user_role`
  MODIFY `MaUserRole` int NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT for table `xacnhandonphong`
--
ALTER TABLE `xacnhandonphong`
  MODIFY `MaXacNhanDonPhong` int NOT NULL AUTO_INCREMENT;

--
-- Constraints for dumped tables
--

--
-- Constraints for table `baocaohuhong`
--
ALTER TABLE `baocaohuhong`
  ADD CONSTRAINT `baocaohuhong_ibfk_1` FOREIGN KEY (`MaPhong`) REFERENCES `phong` (`MaPhong`),
  ADD CONSTRAINT `baocaohuhong_ibfk_2` FOREIGN KEY (`MaNhanPhong`) REFERENCES `nhanphong` (`MaNhanPhong`),
  ADD CONSTRAINT `baocaohuhong_ibfk_3` FOREIGN KEY (`MaNhanVienBaoCao`) REFERENCES `nhanvien` (`MaNhanVien`);

--
-- Constraints for table `chitietminibar`
--
ALTER TABLE `chitietminibar`
  ADD CONSTRAINT `chitietminibar_ibfk_1` FOREIGN KEY (`MaMinibar`) REFERENCES `minibar` (`MaMinibar`),
  ADD CONSTRAINT `chitietminibar_ibfk_2` FOREIGN KEY (`MaNhanPhong`) REFERENCES `nhanphong` (`MaNhanPhong`);

--
-- Constraints for table `chitiet_phuphi`
--
ALTER TABLE `chitiet_phuphi`
  ADD CONSTRAINT `chitiet_phuphi_ibfk_1` FOREIGN KEY (`MaTraPhong`) REFERENCES `traphong` (`MaTraPhong`),
  ADD CONSTRAINT `chitiet_phuphi_ibfk_2` FOREIGN KEY (`MaPhuPhi`) REFERENCES `phuphi` (`MaPhuPhi`);

--
-- Constraints for table `datphong`
--
ALTER TABLE `datphong`
  ADD CONSTRAINT `datphong_ibfk_1` FOREIGN KEY (`MaKH`) REFERENCES `khachhang` (`MaKH`),
  ADD CONSTRAINT `datphong_ibfk_2` FOREIGN KEY (`MaPhong`) REFERENCES `phong` (`MaPhong`);

--
-- Constraints for table `hoadon`
--
ALTER TABLE `hoadon`
  ADD CONSTRAINT `hoadon_ibfk_1` FOREIGN KEY (`MaTraPhong`) REFERENCES `traphong` (`MaTraPhong`),
  ADD CONSTRAINT `hoadon_ibfk_2` FOREIGN KEY (`MaKH`) REFERENCES `khachhang` (`MaKH`),
  ADD CONSTRAINT `hoadon_ibfk_3` FOREIGN KEY (`MaPhong`) REFERENCES `phong` (`MaPhong`);

--
-- Constraints for table `minibar`
--
ALTER TABLE `minibar`
  ADD CONSTRAINT `minibar_ibfk_1` FOREIGN KEY (`MaPhong`) REFERENCES `phong` (`MaPhong`);

--
-- Constraints for table `nhanphong`
--
ALTER TABLE `nhanphong`
  ADD CONSTRAINT `nhanphong_ibfk_1` FOREIGN KEY (`MaPhong`) REFERENCES `phong` (`MaPhong`),
  ADD CONSTRAINT `nhanphong_ibfk_2` FOREIGN KEY (`MaKH`) REFERENCES `khachhang` (`MaKH`),
  ADD CONSTRAINT `nhanphong_ibfk_3` FOREIGN KEY (`MaDatPhong`) REFERENCES `datphong` (`MaDatPhong`);

--
-- Constraints for table `phong`
--
ALTER TABLE `phong`
  ADD CONSTRAINT `phong_ibfk_1` FOREIGN KEY (`MaLoai`) REFERENCES `loaiphong` (`MaLoai`);

--
-- Constraints for table `role_permission`
--
ALTER TABLE `role_permission`
  ADD CONSTRAINT `role_permission_ibfk_1` FOREIGN KEY (`MaRole`) REFERENCES `role` (`MaRole`) ON DELETE CASCADE,
  ADD CONSTRAINT `role_permission_ibfk_2` FOREIGN KEY (`MaPermission`) REFERENCES `permission` (`MaPermission`) ON DELETE CASCADE;

--
-- Constraints for table `traphong`
--
ALTER TABLE `traphong`
  ADD CONSTRAINT `traphong_ibfk_1` FOREIGN KEY (`MaNhanPhong`) REFERENCES `nhanphong` (`MaNhanPhong`);

--
-- Constraints for table `user_role`
--
ALTER TABLE `user_role`
  ADD CONSTRAINT `user_role_ibfk_1` FOREIGN KEY (`MaRole`) REFERENCES `role` (`MaRole`) ON DELETE CASCADE;

--
-- Constraints for table `xacnhandonphong`
--
ALTER TABLE `xacnhandonphong`
  ADD CONSTRAINT `xacnhandonphong_ibfk_1` FOREIGN KEY (`MaPhong`) REFERENCES `phong` (`MaPhong`),
  ADD CONSTRAINT `xacnhandonphong_ibfk_2` FOREIGN KEY (`MaNhanPhong`) REFERENCES `nhanphong` (`MaNhanPhong`),
  ADD CONSTRAINT `xacnhandonphong_ibfk_3` FOREIGN KEY (`MaNhanVien`) REFERENCES `nhanvien` (`MaNhanVien`);
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
