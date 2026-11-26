# RAGA - Hệ Thống Thương Mại Điện Tử

## Mô tả dự án

là một hệ thống thương mại điện tử được xây dựng bằng ASP.NET Core, cung cấp các tính năng quản lý sản phẩm, giỏ hàng, đơn hàng, và quản lý người dùng. Dự án này sử dụng MySQL làm cơ sở dữ liệu và tích hợp hệ thống xác thực Identity của ASP.NET Core.

## Tính năng chính

- **Quản lý sản phẩm**: Thêm, sửa, xóa và hiển thị sản phẩm
- **Giỏ hàng**: Thêm sản phẩm vào giỏ hàng, cập nhật số lượng
- **Đơn hàng**: Tạo và quản lý đơn hàng
- **Người dùng**: Đăng ký, đăng nhập, quản lý tài khoản
- **Quản trị**: Quản lý vai trò, người dùng, và quyền hạn
- **Mã giảm giá**: Hỗ trợ coupon và khuyến mãi
- **Thương hiệu và danh mục**: Phân loại sản phẩm theo thương hiệu và danh mục

## Công nghệ sử dụng

- **Backend**: ASP.NET Core 8.0
- **Frontend**: Razor Views, HTML, CSS, JavaScript
- **Cơ sở dữ liệu**: MySQL
- **ORM**: Entity Framework Core
- **Xác thực**: ASP.NET Core Identity
- **Session**: Distributed Memory Cache

## Yêu cầu hệ thống

- .NET 8.0 SDK
- MySQL Server
- Visual Studio 2022 hoặc IDE tương thích

## Cấu trúc dự án

```
Afrodite/
├── Controllers/          # Các controller xử lý request
├── Models/              # Các model dữ liệu
├── Views/               # Các view Razor
├── DTOs/                # Data Transfer Objects
├── Services/            # Logic nghiệp vụ
├── Repositories/        # Truy cập dữ liệu
├── Migrations/          # Database migrations
├── wwwroot/             # Static files (CSS, JS, Images)
└── appsettings.json     # Cấu hình ứng dụng
```

## Logic hoạt động và cách xử lý dữ liệu

### Quy trình mua hàng

1. **Xem sản phẩm**: Người dùng truy cập trang chủ để xem danh sách sản phẩm. Dữ liệu được lấy từ cơ sở dữ liệu MySQL thông qua Entity Framework Core.

2. **Tìm kiếm sản phẩm**: Người dùng có thể tìm kiếm sản phẩm theo tên hoặc mô tả. Logic tìm kiếm sử dụng LINQ để truy vấn cơ sở dữ liệu.

3. **Thêm vào giỏ hàng**: Khi người dùng thêm sản phẩm vào giỏ, hệ thống lưu trữ thông tin trong session của ASP.NET Core. Mỗi item trong giỏ bao gồm ID sản phẩm, số lượng và giá.

4. **Quản lý giỏ hàng**: Người dùng có thể xem, cập nhật số lượng hoặc xóa sản phẩm khỏi giỏ hàng. Dữ liệu được xử lý trong session và đồng bộ với cơ sở dữ liệu khi cần.

5. **Đặt hàng**: Khi thanh toán, hệ thống tạo đơn hàng mới trong cơ sở dữ liệu, bao gồm thông tin khách hàng, danh sách sản phẩm và tổng tiền. Sử dụng Stripe để xử lý thanh toán.

6. **Xử lý đơn hàng**: Sau khi đặt hàng, đơn hàng được lưu vào bảng `Orders` và `OrderItems`. Hệ thống có thể cập nhật trạng thái đơn hàng (đang xử lý, đã giao, v.v.).

### Quản lý dữ liệu

- **Sản phẩm**: Lưu trữ trong bảng `Products` với thông tin như tên, giá, hình ảnh, mô tả. Sử dụng Entity Framework để CRUD operations.

- **Người dùng**: Quản lý thông qua ASP.NET Core Identity. Thông tin người dùng được lưu trong bảng `AspNetUsers`, vai trò trong `AspNetRoles`.

- **Đơn hàng**: Mối quan hệ nhiều-nhiều giữa `Orders` và `Products` thông qua `OrderItems`. Mỗi đơn hàng có thể có nhiều sản phẩm.

- **Giỏ hàng**: Sử dụng session để lưu trữ tạm thời. Khi đăng nhập, giỏ hàng có thể được lưu vào cơ sở dữ liệu cho người dùng đã xác thực.

- **Mã giảm giá**: Hỗ trợ coupon với logic giảm giá dựa trên phần trăm hoặc số tiền cố định.

### Bảo mật và xác thực

- Sử dụng ASP.NET Core Identity để quản lý đăng ký, đăng nhập và phân quyền.
- Phân quyền dựa trên vai trò (Role-based authorization) cho admin và user.
- Session được bảo vệ với HttpOnly cookies.

### Xử lý lỗi và logging

- Sử dụng built-in logging của ASP.NET Core để ghi log các hoạt động quan trọng.
- Xử lý lỗi thông qua ErrorController và custom error pages.

## Luồng dữ liệu (Data Flow)

Luồng dữ liệu trong hệ thống RAGA được thiết kế theo mô hình MVC (Model-View-Controller) của ASP.NET Core, với các thành phần chính như sau:

### 1. **Yêu cầu từ người dùng (User Request)**

- Người dùng gửi HTTP request đến ứng dụng thông qua trình duyệt (GET, POST, PUT, DELETE).
- Request được định tuyến đến Controller tương ứng dựa trên URL và HTTP method.

### 2. **Controller xử lý yêu cầu**

- **Routing**: ASP.NET Core routing engine phân tích URL và gọi action method phù hợp trong Controller.
- **Model Binding**: Dữ liệu từ request (form data, query string, route parameters) được bind vào các model hoặc DTOs.
- **Validation**: Kiểm tra tính hợp lệ của dữ liệu đầu vào sử dụng Data Annotations hoặc custom validation.
- **Authorization**: Kiểm tra quyền truy cập dựa trên ASP.NET Core Identity và roles.

### 3. **Service Layer (Logic nghiệp vụ)**

- Controller gọi các phương thức trong Service classes để xử lý logic nghiệp vụ.
- Services chứa các quy tắc kinh doanh, tính toán, và điều phối giữa các thành phần.
- Ví dụ: `UserService` xử lý đăng ký/đăng nhập, `AdminService` quản lý vai trò và người dùng.

### 4. **Repository Layer (Truy cập dữ liệu)**

- Services tương tác với Repository classes để truy cập cơ sở dữ liệu.
- Repositories sử dụng Entity Framework Core để thực hiện CRUD operations.
- `ApplicationDbContext` quản lý kết nối và mapping giữa C# objects và database tables.
- Ví dụ: `UserRepository` truy vấn bảng `AspNetUsers`, `AdminRepository` quản lý roles và claims.

### 5. **Cơ sở dữ liệu (Database)**

- Dữ liệu được lưu trữ trong MySQL database.
- Sử dụng Entity Framework Core Migrations để quản lý schema changes.
- Các bảng chính: `Products`, `Orders`, `OrderItems`, `AspNetUsers`, `AspNetRoles`, v.v.

### 6. **Trả về phản hồi (Response)**

- Dữ liệu từ database được chuyển đổi thành ViewModels hoặc DTOs.
- Controller chọn View phù hợp và truyền dữ liệu qua Model.
- Razor View engine render HTML với dữ liệu động.
- Response được gửi về trình duyệt của người dùng.

### Ví dụ luồng cụ thể: Thêm sản phẩm vào giỏ hàng

1. **Request**: User click "Add to Cart" → POST /Cart/AddToCart
2. **Controller**: `CartController.AddToCart()` nhận productId và quantity
3. **Service**: `CartService` kiểm tra sản phẩm tồn tại, tính toán tổng tiền
4. **Repository**: `ProductRepository` lấy thông tin sản phẩm từ DB
5. **Session**: Lưu cart items vào ASP.NET Core Session
6. **Response**: Redirect về trang giỏ hàng với thông báo thành công

### Luồng Web API

Đối với các API endpoints:

- Request → Controller (WebApi) → Service → Repository → Database
- Response trả về JSON thay vì HTML View

### Caching và Performance

- Sử dụng Session cho giỏ hàng tạm thời
- Entity Framework Core context pooling để tối ưu kết nối DB
- Lazy loading và eager loading tùy theo nhu cầu

## API Endpoints

Dự án bao gồm cả Web API cho các thao tác:

- `/api/Account`: Quản lý tài khoản
- `/api/Product`: Quản lý sản phẩm
- `/api/Cart`: Quản lý giỏ hàng
- `/api/Order`: Quản lý đơn hàng
