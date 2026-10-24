# 🛡️ EduGuard - AI Proctoring & Examination System
> **Hệ Thống Tổ Chức Thi Trực Tuyến & Giám Sát Khảo Thí Tích Hợp Trí Tuệ Nhân Tạo (AI)**  
> **Đồ Án Tốt Nghiệp Đại Học (DATN 2026 - 2027) &bull; Chuyên ngành Kỹ thuật Phần mềm**

[![.NET 9](https://img.shields.io/badge/.NET-9.0-purple.svg)](https://dotnet.microsoft.com/)
[![Vue 3](https://img.shields.io/badge/Vue.js-3.x-emerald.svg)](https://vuejs.org/)
[![Vite](https://img.shields.io/badge/Vite-6.x-blueviolet.svg)](https://vitejs.dev/)
[![Tailwind CSS](https://img.shields.io/badge/TailwindCSS-v4-blue.svg)](https://tailwindcss.com/)
[![MySQL](https://img.shields.io/badge/MySQL-Database-orange.svg)](https://www.mysql.com/)
[![Face API](https://img.shields.io/badge/AI-Face--API.js-red.svg)](https://github.com/vladmandic/face-api)

---

## 📖 1. Giới Thiệu Dự Án

**EduGuard** là nền tảng khảo thí và tổ chức thi trực tuyến thông minh hoạt động **100% trên nền Web** (không yêu cầu cài đặt phần mềm bên thứ ba), giải quyết triệt để các vấn đề gian lận thi cử trong môi trường giáo dục đại học và viện đào tạo:

* 👁️ **Giám sát khuôn mặt thời gian thực (Client-Side AI):** Sử dụng mô hình `TinyFaceDetector` & `FaceLandmark68` chạy trực tiếp trên trình duyệt thí sinh, tự động phát hiện khi mất mặt khỏi khung hình, có từ 2 người trở lên hoặc quay mặt góc nghiêng.
* 🔒 **Khóa toàn màn hình & Chống gian lận trình duyệt:** Bắt buộc chế độ Fullscreen, vô hiệu hóa phím F12, DevTools, copy/paste và chuột phải. Tự động ghi nhận và đình chỉ sau 3 lần thoát tab/màn hình.
* 🆔 **Xác minh danh tính 3 lớp & Chống thi hộ (Impersonation):** Cơ chế đối soát ảnh thẻ sinh viên gốc trong hồ sơ với ảnh quét khuôn mặt lúc điểm danh vào thi (Face Check-in Onboarding).
* 🎲 **Xáo trộn đề độc bản (Deterministic Seeded PRNG):** Thuật toán Fisher-Yates xáo trộn thứ tự câu hỏi và thứ tự đáp án (A, B, C, D) riêng biệt cho từng thí sinh nhưng bảo toàn 100% khi rớt mạng hoặc F5 tải lại trang.
* 📜 **Biên bản sự vụ A4 chuẩn thể thức Bộ GD&ĐT:** Tự động tổng hợp thời gian, loại lỗi và ảnh chụp bằng chứng webcam để in hoặc xuất file PDF phục vụ Hội đồng kỷ luật.
* 📊 **Đo lường chất lượng đề thi sư phạm (Psychometrics CTT):** Áp dụng Lý thuyết Khảo thí Cổ điển với phương pháp **Kelley 27%**, tự động tính độ khó ($P$-value), độ phân cách ($D$-index), cảnh báo câu hỏi đảo chiều ($D < 0$) và quy đổi điểm hệ 10 sang thang chữ (A, B, C, D, F) & GPA 4.0.
* 📋 **Quản lý danh sách sinh viên theo lớp tín chỉ (Whitelist):** Khóa phòng thi theo danh sách MSSV, chỉ cho phép sinh viên hợp lệ truy cập.

---

## 🏗️ 2. Kiến Trúc & Công Nghệ

```
EduGuard-AI-Proctoring/
├── backend/                  # ASP.NET Core 9 Web API
│   ├── Controllers/          # API Endpoints (Auth, Exam, Session, CheatingLog, Public...)
│   ├── Data/                 # Entity Framework DbContext
│   ├── DTOs/                 # Data Transfer Objects
│   ├── Migrations/           # EF Core Database Migrations
│   ├── Models/               # Domain Models (Exam, User, CheatingLog, StudentAnswer...)
│   └── wwwroot/              # Lưu trữ ảnh Avatar & Snapshot vi phạm
├── frontend/                 # Vue 3 Single Page Application (SPA)
│   ├── public/models/        # Trọng số mô hình AI Face-API (TinyFace, Landmark 68)
│   ├── src/
│   │   ├── api/              # Cấu hình Axios Interceptors
│   │   ├── components/       # UI Components (MainLayout, WelcomeToast, TimelinePlayer...)
│   │   ├── router/           # Vue Router & Role-based Navigation Guards
│   │   ├── stores/           # Pinia State Management (Auth Store)
│   │   └── views/            # Các trang giao diện chính
└── README.md                 # Hướng dẫn cài đặt & sử dụng
```

### Công nghệ sử dụng:
* **Frontend:** Vue 3 (Composition API, `<script setup lang="ts">`), TypeScript, Vite, Tailwind CSS, Pinia, Vue Router, Chart.js, `@vladmandic/face-api`.
* **Backend:** ASP.NET Core 9 Web API (.NET 9), Entity Framework Core (Code-First), BCrypt.Net (Bảo mật băm mật khẩu), JWT Bearer Token (Xác thực phân quyền).
* **Database:** MySQL 8.x / MariaDB.

---

## ⚙️ 3. Yêu Cầu Hệ Thống (Prerequisites)

Trước khi cài đặt, hãy đảm bảo máy tính đã cài đặt các công cụ sau:
1. **[.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)** (hoặc .NET 8 trở lên)
2. **[Node.js](https://nodejs.org/)** (Khuyến nghị phiên bản LTS `v18.x` hoặc `v20.x`) & `npm`
3. **MySQL Server** (Có thể dùng qua [XAMPP](https://www.apachefriends.org/), Laragon, Docker hoặc MySQL Server độc lập) đang chạy ở cổng mặc định `3306`.
4. Trình duyệt Web hiện đại hỗ trợ WebRTC & Camera: Google Chrome, Microsoft Edge, Brave, v.v.

---

## 🚀 4. Hướng Dẫn Cài Đặt Từng Bước (Installation Guide)

### Bước 1: Clone Repository từ GitHub
```bash
git clone https://github.com/DiemManhNguyen/EduGuard-AI-Proctoring.git
cd EduGuard-AI-Proctoring
```

---

### Bước 2: Cấu hình Cơ sở dữ liệu (MySQL)
1. Khởi động MySQL Server (ví dụ bật MySQL trên XAMPP hoặc Laragon).
2. Kiểm tra chuỗi kết nối trong tệp `backend/appsettings.json`:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=localhost;Port=3306;Database=proctoring_db;User=root;Password=;"
   }
   ```
   *(Nếu MySQL của bạn có mật khẩu `Password`, hãy điền vào `Password=mat_khau_cua_ban;`)*

3. Mở Terminal, di chuyển vào thư mục `backend` và chạy Migration để tự động tạo cơ sở dữ liệu:
   ```bash
   cd backend
   dotnet ef database update
   ```
   > **Lưu ý:** Nếu máy tính chưa cài đặt công cụ `dotnet-ef`, bạn có thể cài nhanh bằng lệnh:  
   > `dotnet tool install --global dotnet-ef`

---

### Bước 3: Khởi động Backend Web API (.NET 9)
Trong thư mục `backend`, chạy lệnh:
```bash
dotnet run
```
* Backend Web API sẽ khởi chạy tại: **`http://localhost:5038`**
* Tài liệu Swagger API tương tác: **`http://localhost:5038/swagger`**

---

### Bước 4: Cài đặt và Khởi động Frontend (Vue 3)
Mở một cửa sổ Terminal mới, di chuyển vào thư mục `frontend`:
```bash
cd frontend
npm install
npm run dev
```
* Ứng dụng Frontend sẽ khởi chạy tại: **`http://localhost:5173`**
* Mở trình duyệt và truy cập: **`http://localhost:5173`** để bắt đầu trải nghiệm!

---

## 👥 5. Tài Khoản Thử Nghiệm Mẫu (Demo Credentials)

Hệ thống cho phép đăng ký tài khoản mới trực tiếp với vai trò mong muốn hoặc sử dụng tài khoản mẫu:

| Vai trò (Role) | Email đăng nhập | Mật khẩu | Chức năng chính |
| :--- | :--- | :--- | :--- |
| **Giảng viên / Giám thị** | `teacher@eduguard.edu.vn` *(hoặc tự tạo)* | `123456` | Tạo đề thi, giám sát trực tiếp, xem nhật ký vi phạm, in biên bản A4, đo lường CTT |
| **Thí sinh / Sinh viên** | `student@eduguard.edu.vn` *(hoặc tự tạo)* | `123456` | Điểm danh camera AI, làm bài thi toàn màn hình, xem kết quả & bảng vàng |

---

## 🖥️ 6. Hướng Dẫn Sử Dụng Chi Tiết (User Manual)

### A. Dành cho Giảng viên (Giám thị ca thi)

#### 1. Tạo và cấu hình đề thi mới:
1. Đăng nhập với tài khoản Giảng viên và truy cập **Bảng điều khiển** (`/teacher`).
2. Bấm nút **"Tạo đề thi mới"** (`/teacher/create-exam`):
   * **Thông tin ca thi:** Tên bài thi, thời gian làm bài (phút), mã PIN 6 số để sinh viên vào thi.
   * **Bảo mật ca thi:** Bật/Tắt tính năng *Xáo trộn câu hỏi*, *Xáo trộn đáp án*, *Khóa danh sách MSSV (Whitelist)*.
   * **Khung giờ mở thi:** Thiết lập thời gian bắt đầu, kết thúc ca thi và số phút cho phép vào muộn.
   * **Nhập câu hỏi (Smart Word Parser):** Bạn có thể copy - paste trực tiếp toàn bộ đề thi từ Microsoft Word/Text (hệ thống tự động nhận diện `Câu 1:`, `A.`, `B.`, `Đáp án: C`).

#### 2. Quản lý danh sách sinh viên (Whitelist):
* Tại trang chi tiết đề thi, bấm **"Danh sách Whitelist"** để dán danh sách Mã số sinh viên (MSSV) của lớp tín chỉ.
* Khi kích hoạt Whitelist, chỉ sinh viên có MSSV trong danh sách mới có thể nhập mã PIN vào phòng thi.

#### 3. Giám sát ca thi trực tiếp (Live Monitoring - `/teacher/exam/:id/live`):
* Cập nhật tự động trạng thái của tất cả thí sinh trong phòng mỗi 4 giây.
* **Đối chiếu ảnh sinh trắc:** Hiển thị song song ảnh thẻ sinh viên trong hồ sơ đào tạo với ảnh chụp quét mặt lúc vào phòng thi.
* **Tương tác khẩn cấp:** Gửi tin nhắn cảnh báo trực tiếp lên màn hình thí sinh hoặc bấm **"Đình chỉ thi"** nếu phát hiện gian lận nghiêm trọng.

#### 4. Xem Nhật ký vi phạm & In Biên bản sự vụ A4 (`/teacher/logs`):
* Danh sách chi tiết các sự vụ vi phạm kèm ảnh bằng chứng webcam (phát hiện 2 người, chuyển tab, mất khuôn mặt).
* Bấm vào thí sinh để mở **Biên bản Xác nhận Sự vụ Vi phạm Quy chế Thi** chuẩn mẫu văn bản hành chính Bộ GD&ĐT, hỗ trợ bấm nút **In ấn / Xuất file PDF khổ A4** (`Ctrl + P`).

#### 5. Đánh giá chất lượng đề thi CTT & Xuất bảng điểm tín chỉ (`/teacher/exam/:id/leaderboard`):
* Xem biểu đồ phân phối phổ điểm hình chuông Gauss.
* Phân tích chỉ số độ khó ($P$-value) và độ phân cách ($D$-index) theo chuẩn Kelley 27% cho từng câu hỏi.
* Xuất bảng điểm tổng hợp sinh viên ra file **Excel / CSV** chuẩn UTF-8 BOM hiển thị tiếng Việt trọn vẹn.

---

### B. Dành cho Sinh viên (Thí sinh dự thi)

#### 1. Cập nhật hồ sơ ảnh thẻ:
* Sau khi đăng nhập, truy cập mục **Hồ sơ cá nhân** (`/profile`).
* Chụp webcam hoặc tải lên ảnh chân dung chính chủ để làm căn cứ đối soát sinh trắc học khi vào phòng thi.

#### 2. Tham gia ca thi bằng mã PIN:
* Vào **Phòng thi của tôi** (`/student`), nhập **Mã PIN 6 số** do giảng viên cung cấp.

#### 3. Quy trình vào thi 2 bước (Check-in Onboarding):
* **Bước 1:** Đọc và đồng ý với Quy chế thi trực tuyến và cam kết trung thực.
* **Bước 2 (Điểm danh AI):** Cho phép trình duyệt truy cập Webcam, căn chỉnh mặt vào khung hình tròn và bấm **"Chụp ảnh & Bắt đầu thi"**.

#### 4. Làm bài thi và nộp bài:
* Trình duyệt tự động chuyển sang chế độ **Toàn màn hình (Fullscreen)**.
* **Lưu ý quy chế:** Không nhấn phím F12, không chuyển tab, không mở ứng dụng khác và không để người lạ xuất hiện trước webcam. Mọi vi phạm quá 3 lần sẽ tự động nộp bài và khóa phiên thi.
* **Tự động lưu bài (Auto-save):** Hệ thống tự lưu câu trả lời tức thời. Nếu gặp sự cố mất mạng hoặc vô tình tắt trình duyệt, khi mở lại bài làm sẽ được khôi phục nguyên vẹn thời gian và đáp án.
* Bấm **"Nộp bài thi"** để xem kết quả điểm số tức thời.

---

## 🛡️ 7. Cơ Chế Chống Gian Lận Đa Tầng (Multi-Layer Anti-Cheat)

1. **AI Face Detection (Thị giác máy tính):**
   * Sử dụng mạng nơ-ron tích chập nhẹ (Lightweight CNN) chạy trên WebAssembly/WebGL.
   * Thuật toán lọc nhiễu thông minh (Debounce Filter): Yêu cầu mất mặt $\ge 4$ giây hoặc có 2 người $\ge 3$ giây mới kích hoạt cảnh báo, tránh phạt oan khi thí sinh chớp mắt hoặc cúi đầu đọc đề.
2. **Khóa môi trường trình duyệt:**
   * Bắt các sự kiện `fullscreenchange`, `visibilitychange`, `window.onblur`.
   * Chặn hoàn toàn phím tắt: `F12`, `Ctrl+Shift+I/J/C`, `Ctrl+U`, `Ctrl+P`, `Ctrl+S`, `Ctrl+C/V/X` và chuột phải.
3. **Bảo mật API Đề thi:**
   * API `/api/Exam/{id}` tự động ẩn trường đáp án đúng `CorrectAnswer` khi tài khoản gửi request là `Student`, chống rò rỉ đề qua F12 Network Tab.
4. **Bằng chứng số bất khả chối cãi:**
   * Mỗi sự vụ vi phạm đều được chụp snapshot webcam thực tế, đánh dấu mốc thời gian (timestamp) chính xác đến từng giây lưu trên máy chủ làm chứng cứ pháp lý.

---

## 📊 8. Lý Thuyết Khảo Thí Cổ Điển (CTT - Psychometrics)

Hệ thống tích hợp thuật toán phân tích sư phạm tự động theo chuẩn khảo thí quốc tế:
* **Chỉ số Độ khó ($P$-value):**
  $$P = \frac{R}{N}$$
  *(Với $R$ là số thí sinh trả lời đúng, $N$ là tổng số thí sinh dự thi).*
  * $0.25 \le P \le 0.75$: Câu hỏi đạt chuẩn phân loại học lực.
  * $P > 0.75$: Câu hỏi quá dễ.
  * $P < 0.25$: Câu hỏi quá khó hoặc có lỗi diễn đạt.

* **Chỉ số Độ phân cách ($D$-index theo chuẩn Kelley 27%):**
  $$D = P_{High} - P_{Low}$$
  *(Với $P_{High}$ là tỷ lệ làm đúng của nhóm 27% điểm cao nhất, $P_{Low}$ là tỷ lệ làm đúng của nhóm 27% điểm thấp nhất).*
  * $D \ge 0.40$: Phân biệt sinh viên xuất sắc - kém rất tốt.
  * $0.30 \le D < 0.39$: Câu hỏi tốt.
  * $0.20 \le D < 0.29$: Cần tinh chỉnh lại các phương án gây nhiễu.
  * $D < 0$: **Báo động đảo chiều** (nhóm điểm thấp lại làm đúng nhiều hơn nhóm giỏi $\rightarrow$ Cảnh báo lỗi nhập nhầm đáp án).

---

## 📜 9. Bản Quyền & Giấy Phép

* **Dự án:** EduGuard - AI Proctoring System
* **Bản quyền:** © 2026 - 2027 Nhóm tác giả Đồ án Tốt nghiệp Đại học Chuyên ngành Kỹ thuật Phần mềm.
* **Mục đích:** Nghiên cứu khoa học, chuyển đổi số khảo thí và ứng dụng thực tiễn trong các kỳ thi đại học trực tuyến.
