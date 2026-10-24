# BÁO CÁO BÀN GIAO TIẾN ĐỘ DỰ ÁN (PROJECT HANDOVER)
**Dự án:** EduGuard - AI Proctoring System (Hệ thống thi trực tuyến giám sát bằng AI)  
**Workspace:** `C:\DATN - 2027`  
**Ngày cập nhật:** 12/10/2026

---

## 1. Kiến trúc & Công nghệ (Tech Stack)
* **Frontend:** Vue 3, Vite, Tailwind CSS, Pinia, Vue Router, Chart.js.
* **Backend:** ASP.NET Core 9 Web API, Entity Framework Core, BCrypt.Net.
* **Database:** MySQL.
* **Mô hình AI:** Nhận diện khuôn mặt (Client-side camera), phát hiện âm thanh (Audio API), chống chuyển Tab/thu nhỏ trình duyệt.

---

## 2. Các công việc và tính năng vừa hoàn thiện

### A. Landing Page (`/` - `frontend/src/views/Landing.vue`)
* Thiết kế theo phong cách tối giản B2B SaaS (Vercel / Linear): Loại bỏ gradient màu mè, nền Dot-grid tinh tế.
* **Hero Mockup:** Khung giao diện giám sát AI thời gian thực (Live Monitoring Dashboard) mô phỏng nhận diện 2 khuôn mặt và sóng âm thanh bằng CSS sắc nét.
* **Dữ liệu thật (Real-time Stats):** Kết nối API `/api/Public/stats` đếm số lượng Giáo viên, Sinh viên, Đề thi, Lượt thi và Vi phạm từ Database.
* **Nội dung chi tiết:** Bổ sung quy trình vận hành 3 bước (How it works), khu vực Câu hỏi thường gặp (FAQ), và khối Call-To-Action (CTA) đăng ký ở cuối trang.

### B. Trang Đăng nhập & Đăng ký (`/login`, `/register`)
* Chuyển đổi sang giao diện chia đôi màn hình (Split-Screen layout) chống khoảng trắng thừa.
* Bổ sung nút quay lại Trang chủ ("Quay lại trang chủ") căn chỉnh chuẩn xác với form.
* Bổ sung icon con mắt ẩn/hiện mật khẩu (Password visibility toggle).
* Backend: Thêm `.Trim()` trong `AuthController.cs` để tránh lỗi khoảng trắng khi hash BCrypt.

### C. Bảng điều khiển Giảng viên (`/teacher` - `frontend/src/views/TeacherDashboard.vue`)
* **Dãy chỉ số chính (Key Metrics Row):** 4 thẻ KPI (Tổng đề thi, Lượt làm bài, Cảnh báo AI, Tỷ lệ vi phạm) kèm hiệu ứng phát sáng mờ (Ambient Glow).
* **Tỷ lệ 2/3 - 1/3:** 
  * 2/3: Danh sách đề thi đã xuất bản, hiển thị mã phòng rõ ràng và nút xem Bảng xếp hạng.
  * 1/3: Biểu đồ hình tròn phân tích tỷ lệ an toàn/vi phạm với chỉ số % hiển thị ở tâm vòng tròn.
* **Banner Trung tâm Cảnh báo:** Đặt liên kết trực tiếp sang trang Nhật ký vi phạm chuyên biệt.

### D. Trang Nhật ký Vi phạm Chuyên biệt (`/teacher/logs` - `frontend/src/views/TeacherCheatingLogs.vue`)
* Tách biệt hoàn toàn phần nhật ký vi phạm ra trang riêng.
* Giao diện Bảng dữ liệu (Data Table) chuyên nghiệp, có ô tìm kiếm lọc nhanh theo tên thí sinh, bài thi hoặc loại vi phạm.
* Cột hiển thị: Bằng chứng AI (Thumbnail hoặc Icon nếu là vi phạm âm thanh/tab), Thí sinh & Bài thi, Loại vi phạm (Badge đỏ), Thời gian.
* **Lightbox Modal:** Bấm vào ảnh bằng chứng sẽ phóng to toàn màn hình trên nền đen để giảng viên kiểm tra chi tiết.

### E. Nền tảng thi an toàn & Trải nghiệm phòng thi (Priority 1)
* **Tự động lưu bài & Khôi phục sự cố (Auto-Save & Crash Recovery):**
  * Tự động lưu đáp án tức thời vào `localStorage` (0ms latency).
  * Đồng bộ ngầm lên Backend (`POST /api/ExamSession/save-progress`) định kỳ.
  * Khi thí sinh gặp sự cố rớt mạng hoặc F5, hệ thống tự động kiểm tra phiên dở dang (`GET /api/ExamSession/current/{examId}`), khôi phục bài làm, số vi phạm và thời gian làm bài chuẩn xác theo đồng hồ máy chủ.
* **Bảng điều hướng câu hỏi (Question Navigation Palette):**
  * Cột bên phải hiển thị danh mục câu hỏi dạng lưới ô vuông (`1, 2, ... N`), đổi màu trực quan: Đã làm (xanh dương), Đánh dấu xem lại (vàng cờ), Chưa làm (xám).
  * Thanh tiến độ phần trăm câu hỏi hoàn thành (`X/Y câu (Z%)`).
  * Nhảy mượt (smooth scroll) trực tiếp đến câu hỏi khi bấm vào ô số.
  * Hộp thoại xác nhận trước khi nộp bài: cảnh báo số câu chưa làm để tránh nộp nhầm.
* **Bộ lọc AI chống phạt oan (Smart AI Debounce Filter):**
  * Không phạt ngay khi mất khuôn mặt thoáng qua; yêu cầu mất mặt liên tục `>= 4 giây` mới ghi nhận vi phạm.
  * Phát hiện nhiều người yêu cầu duy trì `>= 3 giây`.
  * Bộ lọc âm thanh loại bỏ tiếng gõ phím/click chuột, chỉ cảnh báo khi âm lượng lớn liên tục 2 chu kỳ.
* **Chuẩn hóa Typography & Cô lập phiên (F5 Isolation):**
  * Chuẩn hóa cỡ chữ toàn dự án (`html { font-size: 14px; }`).
  * Cô lập phiên từng tab bằng `sessionStorage`, phân giải quyền trực tiếp từ Payload JWT.

### G. Phòng Giám Sát Trực Tiếp Ca Thi (Priority 2 - Live Proctoring Monitoring)
* **Trang Giám sát Thời gian thực (`/teacher/exam/:id/live` - `frontend/src/views/TeacherLiveMonitoring.vue`):**
  * Tự động đồng bộ dữ liệu phòng thi mỗi 4 giây (có công tắc Bật/Tắt làm mới tự động).
  * Thanh KPI thống kê tức thời: Tổng ghi danh, Đang làm bài, Có cảnh báo AI, Đã nộp bài, Đã bị đình chỉ.
  * **Lưới Thí sinh (Classroom Grid):** Thẻ từng thí sinh hiển thị họ tên, MSSV, thanh tiến độ câu hỏi (`X/Y câu`), huy hiệu trạng thái, và khối cảnh báo AI kèm thumbnail ảnh bằng chứng chụp tức thời.
  * **Tương tác Giám thị thời gian thực:**
    * **Gửi tin nhắn cảnh báo:** Giám thị chọn mẫu hoặc gõ thông điệp nhắc nhở -> Thông điệp hiển thị dạng banner cảnh báo nổi bật kèm âm thanh trên màn hình của thí sinh.
    * **Đình chỉ thi (Disqualify):** Giám thị đình chỉ thí sinh vi phạm nghiêm trọng -> Hệ thống lập tức hủy phiên làm bài và đẩy thí sinh ra khỏi phòng thi.

### H. Quản Trị Ca Thi, Báo Cáo & Biên Bản Vi Phạm (Priority 3)
* **Biên bản Xác nhận Sự vụ Vi phạm Quy chế Thi (`/teacher/incident-report/:sessionId` - `frontend/src/views/TeacherIncidentReport.vue`):**
  * Thiết kế văn bản hành chính quy chuẩn theo thể thức của Bộ GD&ĐT: Quốc hiệu, Tiêu ngữ, Tên Hội đồng thi, Thông tin thí sinh, Cán bộ giám thị.
  * Bảng tổng hợp diễn biến sự vụ chi tiết đến từng giây: Loại vi phạm AI ghi nhận, Ảnh chụp bằng chứng AI (Snapshot).
  * Kết luận xử lý và Khung ký tên xác nhận 3 bên (Thí sinh vi phạm, Giám thị 1, Giám thị 2).
  * Nút In ấn / Xuất file PDF khổ A4 (`window.print()`).
* **Bảng điểm & Xuất Excel / CSV (`/teacher/exam/:id/leaderboard` - `frontend/src/views/TeacherLeaderboard.vue`):**
  * Khắc phục lỗi ẩn bảng dữ liệu, hiển thị đồng thời cả Biểu đồ Phổ điểm Bar Chart và Bảng danh sách chi tiết.
  * Tính năng **Xuất file Excel / CSV** chuẩn UTF-8 BOM hiển thị tiếng Việt trọn vẹn trong Microsoft Excel.
  * Liên kết trực tiếp sang trang Giám sát trực tiếp và Biên bản sự vụ cho từng thí sinh.
* **Cổng Thí Sinh (`/student` - `frontend/src/views/StudentDashboard.vue`):**
  * Nhập mã PIN 6 số dẫn thẳng vào đúng phòng thi của mã đó ("Mỗi mã là 1 đề").
  * Phân loại trực quan trạng thái từng bài: *Đã nộp bài (kèm điểm)*, *Đang làm dở*, *Sẵn sàng*.
  * Hỗ trợ nút *Xem kết quả*, *Thi lại (Thử nghiệm DATN)* và *Rời phòng thi*.

### J. Nhóm 1: Tính Năng Khảo Thí Đại Học & Viện Đào Tạo (Hoàn thành)
* **Xáo trộn Câu hỏi & Đáp án (Shuffle Questions & Options):**
  * Tùy chọn độc lập khi tạo đề thi: *Xáo trộn câu hỏi* (`ShuffleQuestions`) và *Xáo trộn đáp án* (`ShuffleOptions`).
  * **Thuật toán PRNG Xác định (Deterministic Seeded PRNG):** Sử dụng `seed = CandidateUserId * 10007 + ExamId`. Đảm bảo mỗi thí sinh nhận đề thi với trật tự câu hỏi và thứ tự đáp án (A, B, C, D) hoàn toàn khác nhau.
  * Khi thí sinh gặp sự cố mạng hoặc F5 tải lại trang, đề thi tái lập 100% trật tự ban đầu mà không bị xáo lại, bảo toàn câu trả lời đã chọn.
  * Ánh xạ tự động `originalKey` và `displayLetter`: Thí sinh bấm chọn đáp án hiển thị (A/B/C/D), hệ thống tự động lưu và chấm điểm theo đáp án gốc của đề thi (`studentAnswer == CorrectAnswer`), tỷ lệ chính xác tuyệt đối.
  * Bảo mật: API `/api/Exam/{id}` tự động ẩn trường `CorrectAnswer` khi tài khoản có vai trò `Student`, ngăn chặn gian lận xem trước đáp án qua F12 Network tab.
* **Bộ Phân Tích Cú Pháp Đề Thi Word / Text Đa Định Dạng (Smart Word Parser):**
  * Hỗ trợ Giảng viên copy - paste trực tiếp văn bản đề thi từ Microsoft Word hoặc file text.
  * Tự động nhận diện đa định dạng cú pháp: `Câu 1:`, `Câu 1.`, `1.`, `1:`, `Question 1:`, các lựa chọn `A.`, `B.`, `C.`, `D.`, và dòng đáp án `Đáp án: B`, `Answer: C`.
  * Hỗ trợ nút *Nạp đề mẫu thử nghiệm* và *Xem trước kết quả phân tích trực quan* trước khi chèn vào đề thi.
  * Tính năng nhập từ file Excel với mẫu tải về sẵn có.
* **Điểm Danh Khuôn Mặt Đầu Vào & Hệ Thống Đối Soát Danh Tính Chống Thi Hộ (Ground Truth Identity Verification):**
  * **Giải quyết triệt để lỗ hổng "Thi hộ" (Impersonation):** Nếu không có ảnh chuẩn ban đầu, một người thi hộ ngồi trước máy tính quét mặt từ đầu sẽ qua mặt AI. EduGuard giải quyết bằng cơ chế neo danh tính với **Ảnh thẻ sinh viên gốc (Ground Truth Student ID Portrait)** lưu trong `Users.AvatarUrl`.
  * **Trang Hồ sơ Cá nhân (`/profile` - `Profile.vue`):** Thí sinh hoặc Phòng Đào tạo cập nhật ảnh thẻ chính chủ thông qua tải file (.jpg, .png) hoặc chụp trực tiếp từ Webcam, lưu trữ tại `POST /api/Auth/upload-avatar` (`wwwroot/avatars/`).
  * **Quy trình 2 bước trước khi vào thi (`ExamTaking.vue`):**
    * *Bước 1:* Đọc nội quy, cam kết làm bài trung thực và xem các chế độ đề thi (Xáo trộn câu hỏi, xáo trộn đáp án).
    * *Bước 2:* Điểm danh khuôn mặt đầu vào (Face Check-in Onboarding):
      * Thí sinh ngồi trước camera để mô hình `TinyFaceDetector` căn chỉnh khuôn mặt (`checkinFaceCount === 1`).
      * Hiển thị ảnh đại diện hồ sơ bên cạnh khung webcam để thí sinh kiểm tra.
      * Khi bấm "Chụp ảnh & Bắt đầu thi", hệ thống chụp snapshot webcam lưu vào `CheckinSnapshotUrl` của phiên thi và cho phép thí sinh vào làm bài bình thường.
      * Không chặn thi tự động bằng AI: Việc xác minh tính chính chủ được giao cho Cán bộ giám thị đối chiếu trực quan bằng mắt trên màn hình giám sát, vừa linh hoạt vừa tránh các rủi ro nhận diện sai do điều kiện ánh sáng hoặc góc nghiêng của thí sinh.
  * **Phòng Giám sát Trực tiếp (`TeacherLiveMonitoring.vue`):** 
    * Thẻ mỗi thí sinh tích hợp **Khung so sánh khuôn mặt đôi (Dual-Photo Comparison Widget)**: Hiển thị song song thumbnail `Hồ sơ` (Ảnh thẻ SV gốc - viền xanh dương) và `Vào thi` (Ảnh quét mặt webcam - viền xanh lá), cùng huy hiệu `Đã gán ID` và `✓ Đã điểm danh`.
    * **Hub Đối Chiếu Danh Tính 3 Lớp (Modal Chi tiết):** Giám sát viên phóng to đối chiếu 3 nguồn: *1. Ảnh thẻ SV gốc*, *2. Ảnh quét mặt vào thi*, *3. Ảnh chụp camera vi phạm lúc làm bài*.
    * Bổ sung nút khẩn cấp **"Đình chỉ: Nghi vấn thi hộ"** và mẫu tin nhắn nhắc nhở trực tiếp gửi tới màn hình thí sinh.
  * **Biên bản Vi phạm Chuẩn Bộ GD&ĐT (`TeacherIncidentReport.vue`):** 
    * Mục II hiển thị song song 2 khung chân dung khổ lớn: *1. Ảnh thẻ SV gốc (Hồ sơ Nhà trường)* và *2. Quét mặt vào thi (Webcam AI Check-in)*. 
    * Mọi sai lệch khuôn mặt giữa hồ sơ đào tạo và người ngồi thi thực tế trở thành bằng chứng pháp lý xác thực hành vi thi hộ để Hội đồng kỷ luật xử lý theo Quy chế thi của Bộ GD&ĐT.

### K. Nhóm 2: Siết Chặt Bảo Mật Phòng Thi & Quản Lý Khung Giờ Ca Thi Chuẩn Đại Học (Hoàn thành)
* **Khóa Toàn Diện Lỗ Hổng Trình Duyệt & DevTools:**
  * Chặn triệt để: `F12`, `Ctrl+Shift+I/J/C`, `Ctrl+U`, `Ctrl+P`, `Ctrl+S`, `Ctrl+C/V/X`.
  * Vô hiệu hóa Menu chuột phải (Context Menu) trên toàn bộ trang thi.
  * Phát hiện sự kiện Blur / Mất Focus / Rời Tab / Thu nhỏ cửa sổ: Tự động chụp Snapshot khuôn mặt bằng webcam gửi về nhật ký vi phạm tức thời.
* **Quản Lý Khung Giờ Ca Thi & Phòng Chờ Đếm Ngược (Countdown Waiting Room):**
  * Hỗ trợ khung giờ mở ca thi (`StartTime`) và đóng ca thi (`EndTime`).
  * Phòng chờ đếm ngược trực quan hiển thị Giờ : Phút : Giây; tự động chuyển vào thi khi hết đếm ngược.
  * Cấu hình linh hoạt thời gian cho phép vào trễ `LateToleranceMinutes`:
    * `0`: Cho phép vào thi tự do (phù hợp với bài tập ngày/tuần).
    * `> 0`: Khóa cửa phòng thi sau đúng số phút quy định theo quy chế thi tập trung chuẩn Đại học.

### L. Nhóm 3: Hậu Kiểm Khảo Thí, Phân Tích Chỉ Số Sư Phạm (Psychometrics CTT) & Quản Trị Lớp Tín Chỉ MSSV (Hoàn thành)
* **Chuẩn Hóa Thang Điểm Đào Tạo Tín Chỉ & Phổ Điểm Gauss (`TeacherLeaderboard.vue`):**
  * Quy đổi tự động từ thang 10 sang thang điểm chữ (A, B, C, D, F) và thang 4 (GPA 4.0) theo chuẩn Bộ GD&ĐT.
  * Biểu đồ phổ điểm hình chuông (Gauss Distribution) phân bổ theo từng thang điểm chữ.
  * Bảng điểm tổng hợp học phần chi tiết: Mã SV, Họ tên, Điểm gốc, Điểm 10, Điểm chữ, Điểm 4, Xếp loại, Trạng thái (Đạt/Học lại).
  * Tính năng **Xuất Bảng Điểm Tín Chỉ (Excel / CSV)** đầy đủ các cột quy chuẩn phục vụ phòng Đào tạo và lưu trữ khảo thí.
* **Phân Tích Chỉ Số Sư Phạm & Đo Lường Đề Thi (Item Analysis & Psychometrics CTT):**
  * Áp dụng Lý thuyết Trắc nghiệm Cổ điển (Classical Test Theory - CTT) với phương pháp phân nhóm **Kelley 27%** (nhóm 27% điểm cao nhất vs nhóm 27% điểm thấp nhất).
  * **Độ khó câu hỏi ($P$-value):** Tự động tính tỷ lệ $P = R / N$ kèm nhãn trực quan (*Rất dễ, Dễ vừa, Đạt chuẩn ĐH, Khó, Quá khó/Nguy cơ lỗi đề*).
  * **Độ phân cách câu hỏi ($D$-index):** Tính toán $D = P_{High} - P_{Low}$. Đánh giá độ phân hóa sinh viên giỏi - kém (*Xuất sắc, Tốt, Tạm được, Kém*). Đặc biệt gắn cờ cảnh báo đỏ **BÁO ĐỘNG ĐẢO CHIỀU ($D < 0$)** để phát hiện các câu hỏi bị nhập sai đáp án hoặc đề bài gây bẫy oan.
  * **Phân tích Phương Án Nhiễu (Distractor Frequency Analysis):** Thống kê số lượng và tỷ lệ % chọn của từng phương án A, B, C, D và Chưa chọn. Cảnh báo các phương án nhiễu vô hiệu (0% người chọn).
  * **Khuyến nghị Sư phạm tự động:** Hướng dẫn giảng viên tinh chỉnh và hoàn thiện ngân hàng câu hỏi.
* **Quản Trị Danh Sách Thí Sinh Theo Lớp Tín Chỉ & Khóa Phòng MSSV (Whitelist Enrollment):**
  * Bảng dữ liệu `ExamWhitelists` và thuộc tính `RequireWhitelist` trong `Exams`.
  * Công tắc chuyển đổi linh hoạt chế độ khóa phòng theo lớp tín chỉ (`POST /api/Exam/{id}/whitelist/toggle`).
  * Modal nhập danh sách sinh viên nhanh bằng cách dán văn bản (MSSV, Họ tên, Lớp sinh hoạt) kèm nút nạp danh sách mẫu.
  * Thống kê chuyên cần ca thi: Tổng sĩ số, Số lượng có mặt/đang thi, Đã nộp bài, Vắng thi không phép, Tỷ lệ chuyên cần (%).
  * Bảng danh sách sinh viên tích hợp ảnh quét mặt webcam đầu vào (`checkinSnapshotUrl`) và trạng thái làm bài thực tế.
  * Cơ chế bảo mật: Khi bật chế độ Whitelist, mọi thí sinh không có trong danh sách sẽ bị từ chối vào thi ngay tại cổng nhập PIN với mã lỗi `NOT_IN_WHITELIST`.

### M. Tái Thiết Kế Toàn Diện Trung Tâm Giám Sát & Nhật Ký Vi Phạm Khảo Thí (`TeacherCheatingLogs.vue`)
* **Khắc Phục Vấn Đề Triệt Để Cho Giám Thị:**
  * Khắc phục tình trạng danh sách phẳng bị loãng do một thí sinh rời tab nhiều lần sinh ra hàng chục dòng sự vụ trùng lặp gây khó hiểu cho giám thị.
  * Tích hợp 4 Thẻ Phân Loại Rủi Ro (Proctor Risk KPI Tiles): Tổng sự vụ, Số thí sinh có vi phạm (kèm cờ nguy cơ cao $\ge 3$ lỗi), Báo động Đỏ Sinh trắc AI (Khuôn mặt), Cảnh báo Vàng Trình duyệt (Thoát fullscreen, rời tab).
* **Hai Chế Độ Xem Chuyên Nghiệp (Dual View Modes):**
  * **Chế độ "Theo Thí Sinh (Hồ Sơ Giám Sát)" [Mặc định]:** Gom nhóm vi phạm theo từng thí sinh dự thi. Hiển thị Họ tên, MSSV, Tên bài thi, Ca thi, Trạng thái (Đang thi / Đã nộp / Đã đình chỉ), Mức độ rủi ro (Nguy cơ cao / Cảnh báo / Nhắc nhở), Phân loại số lượng từng lỗi vi phạm (`3x Chuyển Tab`, `4x Không thấy mặt`, `5x Thoát màn hình`), Dải ảnh bằng chứng vi phạm thu nhỏ xếp theo mốc thời gian, nút Lập biên bản và Đình chỉ thi trực tiếp.
  * **Chế độ "Dòng sự kiện (Timeline Feed)":** Bảng chi tiết từng mốc thời gian sự vụ kèm phân loại mức độ nghiêm trọng, badge sinh trắc/màn hình, thời gian tương đối ("Vừa xong", "5 phút trước") và các nút thao tác nhanh.
* **Bộ Lọc Nâng Cao & Tự Động Đồng Bộ:**
  * Lọc theo Đề thi (Exam Dropdown), Phân loại sự vụ (Tất cả, Sinh trắc AI, Màn hình & Tab, Nguy cơ cao $\ge 3$ lỗi), Tìm kiếm tức thì theo Tên, MSSV, Bài thi.
  * Tính năng **Auto-sync (15s)** tự động làm mới nhật ký theo thời gian thực phục vụ giám sát trực tiếp.
* **Modal Đối Soát Danh Tính 3 Chiều Chống Thi Hộ (Triple-Photo Forensic Inspector):**
  * Đối chiếu trực quan 3 khung hình: (1) Ảnh chụp tại khoảnh khắc xảy ra sự vụ vi phạm, (2) Ảnh quét mặt lúc vào phòng thi (`checkinSnapshotUrl`), (3) Ảnh thẻ hồ sơ tài khoản sinh viên chính chủ (`studentAvatar`).
  * Khuyến nghị sư phạm và xử lý kỷ luật tự động theo chuẩn Bộ GD&ĐT.
  * Thao tác trực tiếp: Lập biên bản kỷ luật A4, Hủy sự vụ do báo sai (`DELETE /api/CheatingLog/{id}`), Tải ảnh bằng chứng HD.
* **Quy Chế Kỷ Luật Rút Gọn:** Banner hướng dẫn khung xử lý kỷ luật 3 mức độ (Mức 1: Nhắc nhở, Mức 2: Cảnh cáo trừ 25-50%, Mức 3: Đình chỉ hủy kết quả điểm 0).

---

## 3. Lệnh khởi chạy hệ thống
* **Khởi động Backend:** `dotnet run --project backend` (Port mặc định: 5038)
* **Khởi động Frontend:** `npm run dev` (trong thư mục `frontend/`, Port: 5173)

---

## 4. Hướng dẫn cho Trợ lý AI trong Antigravity IDE
Khi người dùng chat trong Antigravity IDE:
* Đọc file này để nắm trọn vẹn ngữ cảnh và tiến độ phát triển của dự án.
* Tiếp tục giải quyết các yêu cầu tiếp theo của người dùng (tạo thêm tính năng cho học sinh, mở rộng báo cáo điểm thi, hoặc hoàn thiện các logic thi cử khác).

