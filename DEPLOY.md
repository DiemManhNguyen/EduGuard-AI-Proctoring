# Hướng dẫn Deploy miễn phí EduGuard AI Proctoring (Vercel + Render + Aiven)

Kiến trúc triển khai không cần mua VPS, có HTTPS sẵn để trình duyệt cho phép bật Camera/Microphone cho AI Proctoring:

- **Database (MySQL):** [Aiven for MySQL](https://aiven.io/) (gói Free, không cần thẻ)
- **Backend (.NET 9 Docker):** [Render](https://render.com/) (gói Free Web Service)
- **Frontend (Vue 3 + Vite):** [Vercel](https://vercel.com/) (gói Hobby Free)

---

## Bước 1 — Tạo MySQL miễn phí trên Aiven

1. Đăng ký / đăng nhập [Aiven Console](https://console.aiven.io/) → **Create service** → chọn **MySQL** (chọn gói **Free Plan**, region gần Việt Nam như **Singapore**).
2. Sau khi service chuyển sang trạng thái `RUNNING`, vào tab **Overview** lấy các thông số:
   - `Host` (ví dụ `mysql-xxxx.aivencloud.com`)
   - `Port` (ví dụ `12345`)
   - `User` (mặc định thường là `avnadmin`)
   - `Password`
   - `Database name` (mặc định thường là `defaultdb`)
3. Ghép thành chuỗi kết nối dùng cho Backend:

```text
Server=<HOST>;Port=<PORT>;Database=defaultdb;User=<USER>;Password=<PASSWORD>;SslMode=Required;
```

---

## Bước 2 — Deploy Backend (.NET 9 Docker) trên Render

1. Đăng nhập [Render Dashboard](https://dashboard.render.com/) → **New +** → **Web Service** → kết nối tới repo GitHub `EduGuard-AI-Proctoring`.
2. Điền thông số cấu hình:
   - **Branch:** `main` (hoặc nhánh bạn muốn test)
   - **Root Directory:** `backend`
   - **Runtime:** `Docker` (Render tự dùng `backend/Dockerfile`)
   - **Instance Type:** `Free`
   - **Health Check Path:** `/health`
3. Trong mục **Environment Variables**, thêm các biến sau:

| Key | Value gợi ý | Ghi chú |
|---|---|---|
| `ConnectionStrings__DefaultConnection` | `Server=...;Port=...;Database=defaultdb;User=...;Password=...;SslMode=Required;` | Chuỗi MySQL lấy từ Bước 1 |
| `Jwt__Key` | *(chuỗi ngẫu nhiên tối thiểu 32 ký tự)* | Nên đặt chuỗi bí mật riêng trên production |
| `Jwt__Issuer` | `ProctoringApp` | Giữ đồng bộ cấu hình JWT |
| `Jwt__Audience` | `ProctoringAppUsers` | Giữ đồng bộ cấu hình JWT |
| `Registration__TeacherInviteCode` | `EDUGUARD-TEACHER-2027` | Mã mời đăng ký tài khoản Giảng viên |
| `DefaultAdmin__Username` | `admin` | Tài khoản Admin mặc định tạo ở lần chạy đầu |
| `DefaultAdmin__Password` | `Admin@123` | Nên đổi mật khẩu mạnh hơn khi public |
| `Database__AutoMigrate` | `true` | Mặc định bật; đặt `false` nếu muốn tự chạy EF Migration thủ công |

4. Bấm **Create Web Service**.
   - Khi container khởi động lần đầu tiên, `Program.cs` sẽ tự động chạy EF Core Migrations để tạo toàn bộ bảng trên Aiven MySQL và khởi tạo tài khoản `Admin` nếu chưa có.
   - Sau khi deploy xong (`Live`), mở thử `https://<ten-service-cua-ban>.onrender.com/health` thấy `{"status":"ok",...}` là thành công. Copy lại URL gốc của service (không có `/` ở cuối).

---

## Bước 3 — Deploy Frontend (Vue 3) trên Vercel

1. Đăng nhập [Vercel Dashboard](https://vercel.com/new) → **Import Git Repository** → chọn `EduGuard-AI-Proctoring`.
2. Điền thông số cấu hình:
   - **Root Directory:** `frontend`
   - **Framework Preset:** `Vite` (Vercel tự nhận `npm run build` và output `dist`)
3. Trong mục **Environment Variables**, thêm:
   - `VITE_API_BASE_URL` = `https://<ten-service-cua-ban>.onrender.com` *(đúng URL backend từ Bước 2, không có dấu `/` ở cuối)*
4. Bấm **Deploy**. File `frontend/vercel.json` đã cấu hình sẵn SPA rewrite nên tải lại trang (F5) ở mọi route như `/teacher/classes` hay `/admin/users` đều không bị lỗi 404.

---

## Lưu ý khi sử dụng gói miễn phí (Free Tier)

- **Cold start trên Render:** Gói Free tự ngủ sau khoảng ~15 phút không có truy cập; request đầu tiên đánh thức server mất khoảng 30–50 giây. Khi cần demo/test mượt, bạn có thể dùng dịch vụ ping định kỳ miễn phí (như UptimeRobot) gọi `GET /health` mỗi 10 phút.
- **Ổ đĩa tạm trên Render:** Ảnh avatar, ảnh câu hỏi (`wwwroot/uploads/`) và ảnh/âm thanh bằng chứng giám sát (`wwwroot/snapshots/`, `wwwroot/audio_evidence/`) lưu trên ổ đĩa container sẽ bị xóa khi Render restart hoặc redeploy. Nếu sau này triển khai chính thức dài hạn, hãy chuyển phần lưu file sang Cloudinary hoặc S3.
