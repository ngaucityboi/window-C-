# Hệ Thống Quản Lý Khách Sạn (Hotel Management System)

## Tổng Quan
Đây là một ứng dụng quản lý khách sạn toàn diện được xây dựng bằng C#. Hệ thống cung cấp các chức năng quản lý phòng, khách hàng, đặt phòng, nhận phòng, trả phòng và quản lý tài chính.

## Cấu Trúc Dự Án

```
BTL WINDOWS C#/
├── Models/           # Các lớp Entity (Model)
├── Data/            # Cấu hình kết nối cơ sở dữ liệu
├── Repositories/    # Data Access Layer (DAL)
├── Services/        # Business Logic Layer (BLL)
└── database/        # Script SQL để tạo cơ sở dữ liệu
```

## Các Thành Phần Chính

### 1. Models (Mô hình dữ liệu)

#### LoaiPhong - Loại Phòng
- `MaLoai`: ID loại phòng
- `TenLoai`: Tên loại phòng
- `GiaGio`: Giá theo giờ
- `GiaNgay`: Giá theo ngày
- `GiaDem`: Giá theo đêm
- `MucPhuPhiQuaGio`: Phí quá giờ
- `MoTa`: Mô tả

#### Phong - Phòng
- `MaPhong`: ID phòng
- `SoPhong`: Số phòng
- `MaLoai`: Loại phòng
- `TrangThai`: Trạng thái (Trống, Đang sử dụng, Bảo trì)

#### KhachHang - Khách Hàng
- `MaKH`: ID khách hàng
- `TenKH`: Tên khách hàng
- `SDT`: Số điện thoại

#### DatPhong - Đặt Phòng
- `MaDatPhong`: ID đơn đặt phòng
- `MaKH`: Khách hàng
- `MaPhong`: Phòng
- `NgayDen`, `GioDen`: Ngày giờ nhận phòng
- `NgayDi`, `GioDi`: Ngày giờ trả phòng
- `LoaiThue`: Loại thuê (Theo giờ, Theo ngày, Theo đêm)
- `TienCoc`: Tiền cọc
- `TrangThaiDat`: Trạng thái đơn đặt

#### NhanPhong - Nhận Phòng
- `MaNhanPhong`: ID nhận phòng
- `MaPhong`, `MaKH`: Phòng và khách hàng
- `NgayGioNhan`: Thời gian nhận phòng
- `NgayGioDuKienTra`: Dự kiến trả phòng

#### TraPhong - Trả Phòng
- `MaTraPhong`: ID trả phòng
- `MaNhanPhong`: Nhận phòng liên quan
- `TienPhong`: Tiền phòng
- `TongPhuPhi`: Tổng phụ phí
- `TongThanhToan`: Tổng thanh toán

#### PhuPhi - Phụ Phí
- `MaPhuPhi`: ID phụ phí
- `TenPhuPhi`: Tên phụ phí
- `DonGia`: Đơn giá

#### LichSu - Lịch Sử Giao Dịch
- `MaLS`: ID lịch sử
- `LoaiGiaoDich`: Loại giao dịch
- `NoiDung`: Nội dung
- `ThoiGian`: Thời gian giao dịch

### 2. Repositories (Data Access Layer)

Các Repository class xử lý tất cả các hoạt động CRUD (Create, Read, Update, Delete) với cơ sở dữ liệu:

- `KhachHangRepository`: Quản lý khách hàng
- `LoaiPhongRepository`: Quản lý loại phòng
- `PhongRepository`: Quản lý phòng
- `DatPhongRepository`: Quản lý đặt phòng
- `NhanPhongRepository`: Quản lý nhận phòng
- `TraPhongRepository`: Quản lý trả phòng
- `PhuPhiRepository`: Quản lý phụ phí
- `ChiTietPhuPhiRepository`: Quản lý chi tiết phụ phí
- `LichSuRepository`: Quản lý lịch sử giao dịch

### 3. Services (Business Logic Layer)

Các Service class chứa logic kinh doanh và xử lý quy tắc ứng dụng:

#### KhachHangService
```csharp
- GetAllKhachHang(): Lấy danh sách khách hàng
- GetKhachHangById(int maKH): Lấy khách hàng theo ID
- AddKhachHang(KhachHang): Thêm khách hàng
- UpdateKhachHang(KhachHang): Cập nhật khách hàng
- DeleteKhachHang(int maKH): Xóa khách hàng
```

#### LoaiPhongService
```csharp
- GetAllLoaiPhong(): Lấy danh sách loại phòng
- GetLoaiPhongById(int maLoai): Lấy loại phòng theo ID
- AddLoaiPhong(LoaiPhong): Thêm loại phòng
- UpdateLoaiPhong(LoaiPhong): Cập nhật loại phòng
- DeleteLoaiPhong(int maLoai): Xóa loại phòng
```

#### PhongService
```csharp
- GetAllPhong(): Lấy danh sách phòng
- GetPhongTrong(): Lấy phòng trống
- GetPhongDangSuDung(): Lấy phòng đang sử dụng
- UpdateTrangThaiPhong(int maPhong, string trangThai): Cập nhật trạng thái
- GetSoLuongPhongTrong(): Số lượng phòng trống
- GetTyLePhongTrong(): Tỷ lệ phòng trống
```

#### DatPhongService
```csharp
- DatPhongMoi(DatPhong): Đặt phòng mới
- HuyDatPhong(int maDatPhong): Hủy đặt phòng
- XacNhanDatPhong(int maDatPhong): Xác nhận đặt phòng
- TinhTienCoc(...): Tính tiền cọc
```

#### NhanPhongService
```csharp
- NhanPhong(NhanPhong): Nhận phòng
- GetNhanPhongByKhachHang(int maKH): Lấy nhận phòng theo khách
```

#### TraPhongService
```csharp
- TraPhong(int maNhanPhong, List<ChiTietPhuPhi>): Trả phòng và tính tiền
- TinhTienPhong(int maNhanPhong): Tính tiền phòng
```

#### PhuPhiService
```csharp
- GetAllPhuPhi(): Lấy danh sách phụ phí
- AddPhuPhi(PhuPhi): Thêm phụ phí
- UpdatePhuPhi(PhuPhi): Cập nhật phụ phí
- DeletePhuPhi(int maPhuPhi): Xóa phụ phí
```

#### ChiTietPhuPhiService
```csharp
- AddChiTietPhuPhi(ChiTietPhuPhi): Thêm chi tiết phụ phí
- UpdateChiTietPhuPhi(ChiTietPhuPhi): Cập nhật
- TinhTongPhuPhi(int maTraPhong): Tính tổng phụ phí
```

#### LichSuService
```csharp
- GetAllLichSu(): Lấy tất cả lịch sử
- GetLichSuByKhachHang(int maKH): Lịch sử của khách
- GetLichSuByPhong(int maPhong): Lịch sử của phòng
- ThongKeLoaiGiaoDich(): Thống kê loại giao dịch
```

#### AuthenticationService
```csharp
- LoginAdmin(username, password): Đăng nhập Admin
- LoginLeTan(username, password): Đăng nhập Lễ tân
- LoginKiemPhong(username, password): Đăng nhập Kiểm phòng
- RegisterAdmin/RegisterLeTan/RegisterKiemPhong: Đăng ký
- ChangePassword(...): Thay đổi mật khẩu
```

## Hướng Dẫn Sử Dụng

### 1. Kết Nối Cơ Sở Dữ Liệu

```csharp
// Tạo kết nối
DatabaseConnection connection = new DatabaseConnection(
    "SERVER_NAME",      // Tên server
    "khachsan",         // Tên database
    "sa",               // Username
    "password"          // Password
);

// Kiểm tra kết nối
if (connection.TestConnection())
{
    Console.WriteLine("Kết nối thành công!");
}
```

### 2. Quản Lý Khách Hàng

```csharp
KhachHangService khachHangService = new KhachHangService(connection);

// Thêm khách hàng
KhachHang kh = new KhachHang 
{ 
    TenKH = "Nguyễn Văn A", 
    SDT = "0123456789" 
};
khachHangService.AddKhachHang(kh);

// Lấy danh sách
List<KhachHang> list = khachHangService.GetAllKhachHang();

// Cập nhật
kh.TenKH = "Nguyễn Văn B";
khachHangService.UpdateKhachHang(kh);
```

### 3. Quản Lý Phòng

```csharp
PhongService phongService = new PhongService(connection);

// Lấy phòng trống
List<Phong> phongTrong = phongService.GetPhongTrong();

// Cập nhật trạng thái phòng
phongService.UpdateTrangThaiPhong(1, "Đang sử dụng");

// Thống kê
int soPhongTrong = phongService.GetSoLuongPhongTrong();
double tyLe = phongService.GetTyLePhongTrong();
```

### 4. Đặt Phòng

```csharp
DatPhongService datPhongService = new DatPhongService(connection);

// Đặt phòng mới
DatPhong dp = new DatPhong
{
    MaKH = 1,
    MaPhong = 101,
    NgayDen = DateTime.Now,
    GioDen = TimeSpan.FromHours(14),
    NgayDi = DateTime.Now.AddDays(2),
    GioDi = TimeSpan.FromHours(12),
    LoaiThue = "Theo ngày",
    TienCoc = 500000
};

datPhongService.DatPhongMoi(dp);

// Hủy đặt phòng
datPhongService.HuyDatPhong(1);
```

### 5. Nhận và Trả Phòng

```csharp
NhanPhongService nhanPhongService = new NhanPhongService(connection);
TraPhongService traPhongService = new TraPhongService(connection);

// Nhận phòng
NhanPhong np = new NhanPhong
{
    MaPhong = 101,
    MaKH = 1,
    LoaiThue = "Theo ngày",
    LoaiNhanPhong = "Nhận phòng"
};
nhanPhongService.NhanPhong(np);

// Trả phòng
traPhongService.TraPhong(1); // 1 là ID nhận phòng
```

### 6. Quản Lý Phụ Phí

```csharp
PhuPhiService phuPhiService = new PhuPhiService(connection);
ChiTietPhuPhiService chiTietService = new ChiTietPhuPhiService(connection);

// Thêm loại phụ phí
PhuPhi pp = new PhuPhi 
{ 
    TenPhuPhi = "WiFi", 
    DonGia = 50000 
};
phuPhiService.AddPhuPhi(pp);

// Thêm chi tiết phụ phí khi trả phòng
ChiTietPhuPhi ctpp = new ChiTietPhuPhi
{
    MaTraPhong = 1,
    MaPhuPhi = 1,
    SoLuong = 3 // 3 đêm
};
chiTietService.AddChiTietPhuPhi(ctpp);
```

### 7. Đăng Nhập và Quản Lý Tài Khoản

```csharp
AuthenticationService authService = new AuthenticationService(connection);

// Đăng nhập
AdminTK admin = authService.LoginAdmin("admin01", "password");
if (admin != null)
{
    Console.WriteLine($"Đăng nhập thành công: {admin.HoTen}");
}

// Đăng ký tài khoản mới
AdminTK newAdmin = new AdminTK 
{ 
    Username = "admin02", 
    HoTen = "Trần Văn C" 
};
authService.RegisterAdmin(newAdmin, "newpassword");

// Thay đổi mật khẩu
authService.ChangePassword("admin01", "oldpass", "newpass", "admin");
```

## Yêu Cầu Hệ Thống

- .NET Framework 4.5 hoặc cao hơn
- SQL Server 2012 hoặc cao hơn
- Visual Studio 2015 hoặc cao hơn

## Cài Đặt

1. Tạo database bằng script trong file `khachsan.sql`
2. Cập nhật chuỗi kết nối trong code
3. Xây dựng các UI layers (WinForms, WPF, etc.) sử dụng các Services này
4. Gọi các method từ Services để thực hiện các chức năng

## Ghi Chú Bảo Mật

- Mật khẩu không nên lưu ở dạng text. Nên mã hóa trước khi lưu vào database
- Sử dụng parameterized queries để chống SQL injection (đã được áp dụng)
- Xác thực và phân quyền người dùng trước khi cho phép truy cập
- Mã hóa các dữ liệu nhạy cảm

## Mở Rộng

Để mở rộng hệ thống:
1. Thêm các Models mới theo cấu trúc hiện có
2. Tạo Repositories tương ứng
3. Xây dựng Services với logic kinh doanh
4. Tạo giao diện người dùng sử dụng các Services này

---

**Tác giả:** Hệ thống quản lý khách sạn
**Phiên bản:** 1.0
**Cập nhật:** 2024
