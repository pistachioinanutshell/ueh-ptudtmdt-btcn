# Node.js + Express – Demo chạy thực tế

## 1. Yêu cầu
- Cài Node.js bản LTS (đã bao gồm npm).
- Máy tính có kết nối Internet ở lần đầu cài thư viện.

## 2. Chạy ứng dụng
Mở Terminal/CMD tại thư mục dự án và chạy:

```bash
npm install
npm start
```

Mở trình duyệt: http://localhost:8080

## 3. Nội dung được minh họa
- Express và routing.
- Middleware: `express.json()`, `express.urlencoded()`.
- Static files: `/static`.
- Environment variables: `.env` và `dotenv`.
- REST API và các route GET/POST/PUT/DELETE.
- Tách route và xử lý dữ liệu thành module CommonJS (`module.exports`, `require`).
- Socket.IO chat real-time (mở trang ở hai tab để thử).
- EJS view engine.

## 4. Thử API
- `GET http://localhost:8080/api/companies`
- `GET http://localhost:8080/api/companies/FPT`
- `GET http://localhost:8080/api/companies/name/soft`
- `POST http://localhost:8080/api/companies`
  - JSON body: `{"symbol":"ABC","name":"ABC Company","sector":"Technology"}`
- `PUT http://localhost:8080/api/companies/ABC`
  - JSON body: `{"name":"ABC Group"}`
- `DELETE http://localhost:8080/api/companies/ABC`

Có thể dùng Postman, Thunder Client hoặc REST Client để thử POST/PUT/DELETE.

## 5. Lưu ý cho bài giảng
Dữ liệu CRUD hiện được lưu trong **bộ nhớ (in-memory)**. Khi khởi động lại server, dữ liệu sẽ trở về nội dung ban đầu trong `public/companies.json`. Demo chưa kết nối MySQL/MongoDB.


## 6. Chạy ví dụ Chat Socket.IO độc lập
Dự án có thêm hai file theo nội dung bài học:
- `chat-server.js`: Node server nhận và phát thông điệp.
- `chat-client.html`: Giao diện chat chạy trên trình duyệt.

Mở Terminal thứ nhất tại thư mục dự án:

```bash
node chat-server.js
```

Mở trình duyệt tại `http://localhost:3001`. Mở URL này trên hai tab hoặc hai máy trong cùng mạng (nếu cấu hình mạng cho phép) để gửi/nhận tin nhắn.

Lưu ý: Chạy `chat-server.js` riêng với `server.js`; không cần chạy đồng thời nếu chỉ muốn thực hành phần chat độc lập.


## 7. Tích hợp Supabase cho Company (tính năng bổ sung)
Tính năng cũ vẫn giữ nguyên:
- `GET /api/companies` vẫn đọc dữ liệu in-memory từ `public/companies.json`.
- Chat, EJS, static files và API CRUD cũ không bị thay thế.
- Tính năng mới dùng `/api/db/companies` để CRUD trên Supabase.

### Thiết lập Supabase
1. Tạo project tại https://supabase.com.
2. Vào SQL Editor, chạy toàn bộ nội dung file `supabase-setup.sql`.
3. Vào Project Connect / API Keys, sao chép Project URL và Publishable key.
4. Điền vào `.env`:
   `SUPABASE_URL=https://...supabase.co`
   `SUPABASE_PUBLISHABLE_KEY=sb_publishable_...`
   Có thể dùng legacy `anon` key nếu project chưa có publishable key.
5. Chạy `npm install` để cài thêm SDK, sau đó khởi động lại `npm start`.

### Thử nghiệm
- Trang chủ có khu vực Company Database (Supabase).
- Thử thêm, tải danh sách, sửa và xóa công ty.
- Mở Supabase Dashboard > Table Editor > companies để xác nhận dữ liệu được lưu trong PostgreSQL.

### Bảo mật
File `supabase-setup.sql` tạo policy CRUD công khai cho role `anon` chỉ để phục vụ demo lớp học với dữ liệu giả. Khi triển khai thật, không dùng policy mở này; cần Supabase Auth và RLS giới hạn theo người dùng/role. Không đưa secret/service_role key vào `.env` của ứng dụng demo hoặc mã nguồn phía trình duyệt. Không commit `.env` lên Git.
