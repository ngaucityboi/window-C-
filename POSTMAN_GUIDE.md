# Hướng Dẫn Test API bằng Postman

## 📌 Chuẩn Bị

### 1. Cài đặt Postman
- Download từ: https://www.postman.com/downloads/
- Cài đặt và khởi động ứng dụng

### 2. Thiết lập Project ASP.NET Web API
- Tạo project ASP.NET Web API mới
- Thêm các Controllers từ thư mục `/Api/Controllers`
- Build project và chạy (F5)
- API sẽ chạy trên: **http://localhost:PORT/api** (mặc định port 5000 hoặc khác)

### 3. Cấu hình Connection String
Trước khi test, sửa connection string trong các Controllers:
```csharp
DatabaseConnection connection = new DatabaseConnection(
    "localhost",        // Tên server của bạn
    "khachsan",         // Tên database
    "sa",               // Username
    "YourPassword"      // Password của bạn
);
```

---

## 🔑 Test Các Chức Năng Chính

### A. AUTHENTICATION (Xác Thực)

#### 1️⃣ Đăng Nhập Admin
```
Method: POST
URL: http://localhost:5000/api/auth/login-admin
Headers: Content-Type: application/json
Body (JSON):
{
  "username": "admin01",
  "password": "password"
}

Response (Success):
{
  "success": true,
  "data": {
    "maAdmin": 1,
    "username": "admin01",
    "hoTen": "Trần Văn A",
    "dienThoai": "0123456789",
    "ngayTao": "2024-01-01T10:00:00"
  },
  "message": "Đăng nhập thành công"
}
```

#### 2️⃣ Đăng Ký Tài Khoản Admin
```
Method: POST
URL: http://localhost:5000/api/auth/register-admin
Headers: Content-Type: application/json
Body (JSON):
{
  "username": "admin02",
  "password": "newpassword",
  "hoTen": "Nguyễn Văn B",
  "dienThoai": "0987654321"
}

Response (Success):
{
  "success": true,
  "message": "Đăng ký thành công"
}
```

#### 3️⃣ Thay Đổi Mật Khẩu
```
Method: POST
URL: http://localhost:5000/api/auth/change-password
Headers: Content-Type: application/json
Body (JSON):
{
  "username": "admin01",
  "oldPassword": "password",
  "newPassword": "newpassword123",
  "userType": "admin"
}

Response (Success):
{
  "success": true,
  "message": "Thay đổi mật khẩu thành công"
}
```

---

### B. QUẢN LÝ KHÁCH HÀNG (Customer Management)

#### 1️⃣ Lấy Danh Sách Tất Cả Khách Hàng
```
Method: GET
URL: http://localhost:5000/api/khachhang
Headers: Content-Type: application/json

Response (Success):
{
  "success": true,
  "data": [
    {
      "maKH": 1,
      "tenKH": "Nguyễn Văn A",
      "sDT": "0123456789"
    },
    {
      "maKH": 2,
      "tenKH": "Trần Thị B",
      "sDT": "0987654321"
    }
  ]
}
```

#### 2️⃣ Lấy Khách Hàng Theo ID
```
Method: GET
URL: http://localhost:5000/api/khachhang/1
Headers: Content-Type: application/json

Response (Success):
{
  "success": true,
  "data": {
    "maKH": 1,
    "tenKH": "Nguyễn Văn A",
    "sDT": "0123456789"
  }
}
```

#### 3️⃣ Thêm Khách Hàng Mới
```
Method: POST
URL: http://localhost:5000/api/khachhang
Headers: Content-Type: application/json
Body (JSON):
{
  "tenKH": "Lê Văn C",
  "sDT": "0909090909"
}

Response (Success):
{
  "success": true,
  "message": "Thêm khách hàng thành công"
}
```

#### 4️⃣ Cập Nhật Khách Hàng
```
Method: PUT
URL: http://localhost:5000/api/khachhang/1
Headers: Content-Type: application/json
Body (JSON):
{
  "tenKH": "Nguyễn Văn A - Cập Nhật",
  "sDT": "0111111111"
}

Response (Success):
{
  "success": true,
  "message": "Cập nhật khách hàng thành công"
}
```

#### 5️⃣ Xóa Khách Hàng
```
Method: DELETE
URL: http://localhost:5000/api/khachhang/1
Headers: Content-Type: application/json

Response (Success):
{
  "success": true,
  "message": "Xóa khách hàng thành công"
}
```

---

### C. QUẢN LÝ LOẠI PHÒNG (Room Type Management)

#### 1️⃣ Lấy Danh Sách Loại Phòng
```
Method: GET
URL: http://localhost:5000/api/loaiphong
Headers: Content-Type: application/json

Response (Success):
{
  "success": true,
  "data": [
    {
      "maLoai": 1,
      "tenLoai": "Phòng đơn",
      "giaGio": 100000,
      "giaNgay": 500000,
      "giaDem": 400000,
      "mucPhuPhiQuaGio": 50000,
      "moTa": "Phòng tiện nghi cơ bản"
    }
  ]
}
```

#### 2️⃣ Thêm Loại Phòng Mới
```
Method: POST
URL: http://localhost:5000/api/loaiphong
Headers: Content-Type: application/json
Body (JSON):
{
  "tenLoai": "Phòng vip",
  "giaGio": 150000,
  "giaNgay": 700000,
  "giaDem": 600000,
  "mucPhuPhiQuaGio": 75000,
  "moTa": "Phòng cao cấp với view đẹp"
}

Response (Success):
{
  "success": true,
  "message": "Thêm loại phòng thành công"
}
```

---

### D. QUẢN LÝ PHÒNG (Room Management)

#### 1️⃣ Lấy Danh Sách Phòng
```
Method: GET
URL: http://localhost:5000/api/phong
Headers: Content-Type: application/json

Response (Success):
{
  "success": true,
  "data": [
    {
      "maPhong": 1,
      "soPhong": "101",
      "maLoai": 1,
      "trangThai": "Trống"
    }
  ]
}
```

#### 2️⃣ Lấy Phòng Trống
```
Method: GET
URL: http://localhost:5000/api/phong/trong
Headers: Content-Type: application/json

Response (Success):
{
  "success": true,
  "data": [
    {
      "maPhong": 1,
      "soPhong": "101",
      "maLoai": 1,
      "trangThai": "Trống"
    }
  ],
  "count": 5
}
```

#### 3️⃣ Lấy Phòng Đang Sử Dụng
```
Method: GET
URL: http://localhost:5000/api/phong/dangsudung
Headers: Content-Type: application/json

Response (Success):
{
  "success": true,
  "data": [
    {
      "maPhong": 2,
      "soPhong": "102",
      "maLoai": 1,
      "trangThai": "Đang sử dụng"
    }
  ],
  "count": 3
}
```

#### 4️⃣ Thống Kê Phòng
```
Method: GET
URL: http://localhost:5000/api/phong/thongke
Headers: Content-Type: application/json

Response (Success):
{
  "success": true,
  "data": {
    "tongPhong": 10,
    "phongTrong": 5,
    "phongDangSuDung": 3,
    "tyLePhongTrong": 50.0
  }
}
```

#### 5️⃣ Thêm Phòng Mới
```
Method: POST
URL: http://localhost:5000/api/phong
Headers: Content-Type: application/json
Body (JSON):
{
  "soPhong": "105",
  "maLoai": 1,
  "trangThai": "Trống"
}

Response (Success):
{
  "success": true,
  "message": "Thêm phòng thành công"
}
```

#### 6️⃣ Cập Nhật Trạng Thái Phòng
```
Method: PATCH
URL: http://localhost:5000/api/phong/1/trangthai
Headers: Content-Type: application/json
Body (JSON):
{
  "trangThai": "Đang sử dụng"
}

Response (Success):
{
  "success": true,
  "message": "Cập nhật trạng thái thành công"
}
```

---

### E. ĐẶT PHÒNG (Booking Management)

#### 1️⃣ Lấy Danh Sách Đặt Phòng
```
Method: GET
URL: http://localhost:5000/api/datphong
Headers: Content-Type: application/json

Response (Success):
{
  "success": true,
  "data": [
    {
      "maDatPhong": 1,
      "maKH": 1,
      "maPhong": 101,
      "ngayDen": "2026-02-05",
      "gioDen": "14:00:00",
      "ngayDi": "2026-02-07",
      "gioDi": "12:00:00",
      "loaiThue": "Theo ngày",
      "tienCoc": 250000,
      "trangThaiDat": "Đã đặt"
    }
  ]
}
```

#### 2️⃣ Đặt Phòng Mới
```
Method: POST
URL: http://localhost:5000/api/datphong
Headers: Content-Type: application/json
Body (JSON):
{
  "maKH": 1,
  "maPhong": 101,
  "ngayDen": "2026-02-10",
  "gioDen": "14:00:00",
  "ngayDi": "2026-02-12",
  "gioDi": "12:00:00",
  "loaiThue": "Theo ngày",
  "tienCoc": 250000
}

Response (Success):
{
  "success": true,
  "message": "Đặt phòng thành công"
}
```

#### 3️⃣ Hủy Đặt Phòng
```
Method: PUT
URL: http://localhost:5000/api/datphong/1/huy
Headers: Content-Type: application/json

Response (Success):
{
  "success": true,
  "message": "Hủy đặt phòng thành công"
}
```

#### 4️⃣ Xác Nhận Đặt Phòng
```
Method: PUT
URL: http://localhost:5000/api/datphong/1/xacnhan
Headers: Content-Type: application/json

Response (Success):
{
  "success": true,
  "message": "Xác nhận đặt phòng thành công"
}
```

#### 5️⃣ Tính Tiền Cọc
```
Method: POST
URL: http://localhost:5000/api/datphong/tinhtiencoc
Headers: Content-Type: application/json
Body (JSON):
{
  "maPhong": 101,
  "loaiThue": "Theo ngày",
  "soGio": null,
  "soDem": null
}

Response (Success):
{
  "success": true,
  "tienCoc": 250000
}
```

---

### F. NHẬN PHÒNG (Check-in Management)

#### 1️⃣ Nhận Phòng
```
Method: POST
URL: http://localhost:5000/api/nhanphong
Headers: Content-Type: application/json
Body (JSON):
{
  "maPhong": 101,
  "maKH": 1,
  "loaiNhanPhong": "Nhận phòng",
  "loaiThue": "Theo ngày",
  "soDem": 2,
  "maDatPhong": 1
}

Response (Success):
{
  "success": true,
  "message": "Nhận phòng thành công"
}
```

#### 2️⃣ Lấy Nhận Phòng Của Khách
```
Method: GET
URL: http://localhost:5000/api/nhanphong/khachhang/1
Headers: Content-Type: application/json

Response (Success):
{
  "success": true,
  "data": [
    {
      "maNhanPhong": 1,
      "maPhong": 101,
      "maKH": 1,
      "ngayGioNhan": "2026-02-10T14:30:00",
      "ngayGioDuKienTra": "2026-02-12T12:00:00",
      "loaiThue": "Theo ngày",
      "soDem": 2
    }
  ]
}
```

---

### G. TRẢ PHÒNG (Check-out & Billing)

#### 1️⃣ Trả Phòng (Tính Tiền Tự Động)
```
Method: POST
URL: http://localhost:5000/api/traphong
Headers: Content-Type: application/json
Body (JSON):
{
  "maNhanPhong": 1,
  "chiTietPhuPhis": [
    {
      "maPhuPhi": 1,
      "soLuong": 2
    }
  ]
}

Response (Success):
{
  "success": true,
  "message": "Trả phòng thành công"
}
```

#### 2️⃣ Tính Tiền Phòng
```
Method: POST
URL: http://localhost:5000/api/traphong/tinhtienhang
Headers: Content-Type: application/json
Body (JSON):
{
  "maNhanPhong": 1
}

Response (Success):
{
  "success": true,
  "tienPhong": 500000
}
```

#### 3️⃣ Lấy Hóa Đơn Trả Phòng
```
Method: GET
URL: http://localhost:5000/api/traphong/1
Headers: Content-Type: application/json

Response (Success):
{
  "success": true,
  "data": {
    "maTraPhong": 1,
    "maNhanPhong": 1,
    "ngayGioTra": "2026-02-12T11:30:00",
    "tienPhong": 500000,
    "tongPhuPhi": 100000,
    "tongThanhToan": 600000
  }
}
```

---

### H. QUẢN LÝ PHỤ PHÍ (Charges Management)

#### 1️⃣ Lấy Danh Sách Phụ Phí
```
Method: GET
URL: http://localhost:5000/api/phuphi
Headers: Content-Type: application/json

Response (Success):
{
  "success": true,
  "data": [
    {
      "maPhuPhi": 1,
      "tenPhuPhi": "WiFi",
      "donGia": 50000
    },
    {
      "maPhuPhi": 2,
      "tenPhuPhi": "Giặt ủi",
      "donGia": 30000
    }
  ]
}
```

#### 2️⃣ Thêm Phụ Phí Mới
```
Method: POST
URL: http://localhost:5000/api/phuphi
Headers: Content-Type: application/json
Body (JSON):
{
  "tenPhuPhi": "Ăn sáng",
  "donGia": 100000
}

Response (Success):
{
  "success": true,
  "message": "Thêm phụ phí thành công"
}
```

---

### I. LỊCH SỬ GIAO DỊCH (Transaction History)

#### 1️⃣ Lấy Tất Cả Lịch Sử
```
Method: GET
URL: http://localhost:5000/api/lichsu
Headers: Content-Type: application/json

Response (Success):
{
  "success": true,
  "data": [
    {
      "maLS": 1,
      "loaiGiaoDich": "Đặt phòng",
      "noiDung": "Khách đặt phòng 101",
      "thoiGian": "2026-02-05T10:30:00",
      "maPhong": 101,
      "maKH": 1
    }
  ]
}
```

#### 2️⃣ Lấy Lịch Sử Của Khách
```
Method: GET
URL: http://localhost:5000/api/lichsu/khachhang/1
Headers: Content-Type: application/json

Response (Success):
{
  "success": true,
  "data": [...]
}
```

#### 3️⃣ Thống Kê Loại Giao Dịch
```
Method: GET
URL: http://localhost:5000/api/lichsu/thongke
Headers: Content-Type: application/json

Response (Success):
{
  "success": true,
  "data": {
    "Đặt phòng": 10,
    "Nhận phòng": 8,
    "Trả phòng": 5,
    "Hủy đặt phòng": 2
  }
}
```

---

## 🧪 Kiểm Tra Toàn Bộ Quy Trình (Full Flow Test)

### Quy Trình 1: Đặt Phòng Từ Đầu Đến Cuối

**Bước 1:** Lấy danh sách phòng trống
```
GET http://localhost:5000/api/phong/trong
```

**Bước 2:** Tính tiền cọc
```
POST http://localhost:5000/api/datphong/tinhtiencoc
Body: { "maPhong": 101, "loaiThue": "Theo ngày" }
```

**Bước 3:** Đặt phòng
```
POST http://localhost:5000/api/datphong
Body: { "maKH": 1, "maPhong": 101, "ngayDen": "2026-02-10", ... }
```

**Bước 4:** Nhận phòng
```
POST http://localhost:5000/api/nhanphong
Body: { "maPhong": 101, "maKH": 1, ... }
```

**Bước 5:** Trả phòng (tính tiền)
```
POST http://localhost:5000/api/traphong
Body: { "maNhanPhong": 1, ... }
```

**Bước 6:** Kiểm tra lịch sử
```
GET http://localhost:5000/api/lichsu/khachhang/1
```

---

## 🐛 Xử Lý Lỗi Phổ Biến

### 1. Connection Error
**Lỗi:** `Connection failed` hoặc `Cannot connect to server`
**Nguyên nhân:** 
- Server không chạy
- Port không đúng
- Connection string sai

**Giải pháp:**
- Chạy project ASP.NET (F5)
- Kiểm tra port trong launchSettings.json
- Cấu hình lại connection string

### 2. 401 Unauthorized
**Lỗi:** Username hoặc password không đúng

**Giải pháp:**
- Kiểm tra lại thông tin đăng nhập
- Đăng ký tài khoản mới nếu cần

### 3. 404 Not Found
**Lỗi:** Resource không tồn tại (ID sai)

**Giải pháp:**
- Kiểm tra ID có tồn tại không
- Dùng GET để lấy danh sách kiểm tra

### 4. 400 Bad Request
**Lỗi:** Dữ liệu Body không hợp lệ

**Giải pháp:**
- Kiểm tra JSON format
- Kiểm tra kiểu dữ liệu (ngày tháng, số, chuỗi)
- Kiểm tra các trường bắt buộc

---

## 📝 Tips Khi Dùng Postman

1. **Tạo Environment** để lưu URL:
   - Variables: `{{base_url}}` = `http://localhost:5000`
   - Sử dụng: `{{base_url}}/api/khachhang`

2. **Lưu Request** vào Collections để tái sử dụng

3. **Dùng Tests** để tự động kiểm tra response:
   ```javascript
   pm.test("Status is 200", function() {
       pm.response.to.have.status(200);
   });
   
   pm.test("Response has success", function() {
       var jsonData = pm.response.json();
       pm.expect(jsonData.success).to.eql(true);
   });
   ```

4. **Dùng Pre-request Script** để tính toán dữ liệu động:
   ```javascript
   var today = new Date().toISOString().split('T')[0];
   pm.environment.set("ngayDen", today);
   ```

---

**Happy Testing! 🚀**
