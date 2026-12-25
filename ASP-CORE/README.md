# An Cinema – Website bán phim (ASP.NET Core MVC)

Bài tập cá nhân môn Phát triển ứng dụng Web/TMĐT – Đại học Kinh tế TP. Hồ Chí Minh (UEH)

| Thông tin | Chi tiết |
| --- | --- |
| Sinh viên | Nguyễn Quỳnh Thiên An |
| MSSV | 88243020275 |
| Lớp học phần | 26C3INF50902701 |
| Giảng viên | TS. Nguyễn Mạnh Tuấn |
| Website | http://ancinema.somee.com |

## Mục tiêu

An Cinema là cửa hàng trực tuyến cho phép khách xem, chọn và đặt trước các phim sắp phát hành. Người quản lý có thể đăng nhập để quản lý phim và thể loại.

## Công nghệ sử dụng

- .NET 10, ASP.NET Core MVC
- Entity Framework Core 10
- SQL Server (Somee.com)
- ASP.NET Core Identity
- Razor View, Bootstrap 5, CSS
- Session và Newtonsoft.Json (giỏ hàng)
- Gmail SMTP (email xác nhận đơn hàng)
- GitHub Codespaces

## Chức năng

**Khách hàng**
- Xem danh sách và chi tiết phim
- Lọc phim theo thể loại
- Thêm phim vào giỏ, cập nhật số lượng, xóa phim và xem tổng tiền
- Nhập thông tin giao hàng và đặt hàng
- Nhận email xác nhận đơn hàng (khi đã cấu hình email)

**Người quản lý (cần đăng nhập)**
- Thêm, xem, sửa, xóa phim
- Thêm, xem, sửa, xóa thể loại
- Upload ảnh phim; phim không có ảnh sẽ dùng ảnh mặc định

**Kiểm tra dữ liệu**
- Ngày phát hành phải là ngày trong tương lai
- Giá từ 5.000 trở lên, xếp hạng từ 1 đến 5
- Không cho xóa thể loại đang có phim hoặc phim đã có trong đơn hàng

## Cấu trúc thư mục

```text
ASP-CORE/
├── README.md
├── SourceCode/
│   └── 88243020275_NguyenQuynhThienAn/
│       ├── Controllers/              Xử lý yêu cầu của người dùng
│       ├── Models/                   Movie, Genre, HoaDon, ChiTietHoaDon, ShippingDetail
│       ├── Views/                    Giao diện Razor
│       ├── Data/                     ApplicationDbContext
│       ├── Migrations/               Lịch sử thay đổi cơ sở dữ liệu
│       ├── Validation/               Các quy tắc kiểm tra dữ liệu tự viết
│       ├── Extension/                Xử lý Session và gửi email
│       ├── wwwroot/                  CSS, JavaScript và hình ảnh
│       ├── appsettings.example.json  File cấu hình mẫu
│       └── Program.cs                Khởi tạo và cấu hình ứng dụng
└── Report/
    ├── BaiTap_CaNhan_ASP_CORE_LMS.docx
    └── images/                       Ảnh minh chứng
```

## Thiết kế dữ liệu

| Quan hệ | Loại | Khóa ngoại |
| --- | --- | --- |
| Genre – Movie | 1–n | GenreID |
| HoaDon – ChiTietHoaDon | 1–n | MaHoaDon |
| Movie – ChiTietHoaDon | 1–n | MaMovie |

`ShippingDetail` lưu thông tin giao hàng. Các bảng `AspNet*` do ASP.NET Core Identity quản lý.

## Cài đặt và chạy dự án

### 1. Yêu cầu

- .NET 10 SDK
- Một cơ sở dữ liệu SQL Server
- Công cụ Entity Framework Core:

```bash
dotnet tool install --global dotnet-ef --version 10.0.*
```

### 2. Tải mã nguồn

```bash
git clone https://github.com/pistachioinanutshell/ueh-ptudtmdt-btcn.git
cd ueh-ptudtmdt-btcn/ASP-CORE/SourceCode/88243020275_NguyenQuynhThienAn
```

### 3. Cấu hình cơ sở dữ liệu

Tạo file cấu hình từ file mẫu:

```bash
cp appsettings.example.json appsettings.json
```

Mở `appsettings.json` và thay các giá trị mẫu:

- `<DB>`: tên cơ sở dữ liệu
- `<LOGIN>`: tài khoản SQL Server
- `<MATKHAU>`: mật khẩu SQL Server
- `Email:Address`: địa chỉ Gmail dùng để gửi thư
- `Email:AppPassword`: App Password 16 ký tự của Google

Nếu không cần gửi email, để trống hai giá trị `Email`. Chức năng đặt hàng vẫn hoạt động.

> **Lưu ý:** Ứng dụng chỉ đọc `appsettings.json`, không đọc file mẫu. Không commit `appsettings.json` vì file này chứa mật khẩu.

### 4. Khôi phục package và tạo bảng

```bash
dotnet restore
dotnet ef database update
```

### 5. Chạy ứng dụng

```bash
dotnet run --launch-profile http
```

Mở địa chỉ ở dòng `Now listening on` trong terminal. Nếu dùng Codespaces, mở địa chỉ trong tab **Ports**.

### 6. Tạo dữ liệu ban đầu

1. Chọn **Register** để đăng ký, sau đó bấm liên kết xác nhận tài khoản.
2. Đăng nhập và tạo ít nhất một thể loại.
3. Vào **Quản lý phim** để thêm phim.

## Triển khai

```bash
dotnet publish -c Release -o ./publish
```

Nén nội dung bên trong thư mục `publish`, tải lên File manager của Somee và giải nén tại thư mục gốc của website. File `web.config` phải nằm ở thư mục gốc.

## Hạn chế và hướng phát triển

- Chưa phân quyền Admin; mọi tài khoản đã đăng nhập đều có thể quản lý phim
- Thông tin giao hàng chưa liên kết trực tiếp với hóa đơn
- Dự kiến bổ sung tìm kiếm, theo dõi đơn hàng và thanh toán trực tuyến

## Tác giả

Nguyễn Quỳnh Thiên An – 88243020275
