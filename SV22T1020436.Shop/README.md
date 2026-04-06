# SV22T1020436.Shop - E-Commerce Shop

## Chức năng đã hoàn thành

### 1. Quản lý tài khoản khách hàng
- ✅ Đăng ký tài khoản mới
- ✅ Đăng nhập vào hệ thống
- ✅ Quản lý thông tin cá nhân
- ✅ Đổi mật khẩu

### 2. Quản lý sản phẩm
- ✅ Xem danh sách sản phẩm với phân trang
- ✅ Tìm kiếm sản phẩm theo tên
- ✅ Lọc sản phẩm theo loại hàng
- ✅ Xem chi tiết sản phẩm (ảnh, mô tả, thuộc tính)

### 3. Giỏ hàng
- ✅ Thêm sản phẩm vào giỏ hàng
- ✅ Cập nhật số lượng sản phẩm
- ✅ Xóa sản phẩm khỏi giỏ hàng
- ✅ Xóa toàn bộ giỏ hàng

### 4. Đặt hàng
- ✅ Thanh toán đơn hàng
- ✅ Nhập thông tin giao hàng
- ✅ Xác nhận đặt hàng thành công

### 5. Quản lý đơn hàng
- ✅ Xem danh sách đơn hàng của cá nhân
- ✅ Xem chi tiết đơn hàng
- ✅ Theo dõi trạng thái đơn hàng

## Cài đặt

### Bước 1: Cập nhật Database
Chạy file `AddPasswordToCustomers.sql` trong SQL Server để thêm cột Password vào bảng Customers:

```sql
-- Mở SQL Server Management Studio hoặc Azure Data Studio
-- Kết nối đến database LiteCommerceDB
-- Chạy script AddPasswordToCustomers.sql
```

### Bước 2: Chạy ứng dụng
```bash
cd SV22T1020436.Shop
dotnet run
```

Hoặc mở solution trong Visual Studio và chạy project Shop.

## Tài khoản test

Sau khi chạy script SQL, tất cả khách hàng hiện có sẽ có password mặc định: `123456`

Hoặc tạo tài khoản mới qua trang đăng ký: `/Account/Register`

## Giao diện

Giao diện được thiết kế theo phong cách Minimalist:
- Màu sắc đơn giản: đen, trắng, xám
- Typography rõ ràng, dễ đọc
- Layout sạch sẽ, không rườm rà
- Responsive trên mobile

## Cấu trúc code

```
SV22T1020436.Shop/
├── AppCodes/              # Helper classes
│   ├── ApplicationContext.cs
│   ├── CryptHelper.cs
│   └── ShoppingCartHelper.cs
├── Controllers/           # MVC Controllers
│   ├── BaseController.cs
│   ├── HomeController.cs
│   ├── AccountController.cs
│   ├── CartController.cs
│   └── OrderController.cs
├── Views/                 # Razor Views
│   ├── Home/
│   ├── Account/
│   ├── Cart/
│   ├── Order/
│   └── Shared/
└── wwwroot/              # Static files
    └── css/
        └── site.css      # Minimalist CSS
```

## Công nghệ sử dụng

- ASP.NET Core 8.0 MVC
- Dapper ORM
- SQL Server
- Session-based authentication
- Razor Views
- Vanilla JavaScript (không dùng jQuery)
