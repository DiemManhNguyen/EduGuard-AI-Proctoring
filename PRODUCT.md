# Product

<!-- impeccable:product-schema 1 -->

## Platform

web

## Users

- **Giám thị / Giảng viên Đại học (Primary operator):** Tạo đề thi trắc nghiệm theo lớp học phần, cấu hình mã phòng 6 chữ số và danh sách Whitelist theo MSSV, giám sát trực tiếp phòng thi qua lưới webcam AI, kiểm duyệt bằng chứng vi phạm, xuất biên bản kỷ luật mẫu A4 và đánh giá chất lượng đề thi sau kỳ thi bằng chỉ số tâm trắc học CTT.
- **Thí sinh / Sinh viên Đại học (Exam taker):** Tham gia phòng thi bằng mã PIN trên trình duyệt web (Chrome, Edge, Brave) mà không cần cài phần mềm; thực hiện kiểm tra quyền camera/micro trước khi vào chế độ toàn màn hình và làm bài thi trắc nghiệm có giám sát thời gian thực.

## Product Purpose

EduGuard tổ chức kỳ thi trực tuyến chuẩn khảo thí đại học chính quy, đảm bảo công bằng và minh bạch học thuật thông qua giám sát AI 3 lớp trực tiếp trên trình duyệt web, kết hợp đo lường chất lượng đề thi theo lý thuyết khảo thí cổ điển (CTT). Thành công có nghĩa là giảng viên có bằng chứng xác thực rõ ràng (không báo oan sinh viên khi mới cấp quyền thiết bị) và có hồ sơ biên bản chuẩn để gửi Hội đồng khảo thí.

## Positioning

Khác với các nền tảng làm bài trắc nghiệm thông thường hoặc phần mềm chống gian lận phải cài đặt ứng dụng khóa máy nặng nề, EduGuard vận hành hoàn toàn trên trình duyệt web với cơ chế bằng chứng 3 kênh tách biệt (chụp màn hình tức thời khi rời tab, chụp webcam khi mất mặt hoặc phát hiện nhiều người, và ghi âm VAD khi phát hiện tiếng nhắc bài), gắn trực tiếp với biên bản xử lý vi phạm mẫu A4 và phân tích độ khó P / độ phân cách D theo phương pháp Kelley 27%.

## Operating Context

- **Bối cảnh vận hành:** Phòng thi trực tuyến của trường đại học / học viện (thi giữa kỳ, cuối kỳ, đánh giá năng lực học phần).
- **Thiết bị & trình duyệt:** Máy tính cá nhân của sinh viên và giảng viên chạy trình duyệt hiện đại (Chrome, Edge, Brave) có webcam và micro.
- **Tài liệu & quy trình đời thực:** Danh sách MSSV (Whitelist), mã phòng 6 chữ số, quy chế phòng thi đại học, biên bản vi phạm quy chế thi mẫu A4 của Bộ GD&ĐT, bảng phổ điểm thang 10 quy đổi GPA 4.0.

## Capabilities and Constraints

- **Kiến trúc kỹ thuật hiện hữu:** Frontend Vue 3 + Vite + Tailwind CSS v4; Backend .NET 9 Web API + SignalR thời gian thực; Face-API (SSD Mobilenet V1) chạy phía trình duyệt.
- **Chức năng cốt lõi đã xây dựng:**
  - Cấp quyền camera/micro/chia sẻ màn hình trước khi kích hoạt khóa toàn màn hình để tránh ghi nhận vi phạm oan.
  - Giám sát trực tiếp qua lưới webcam, cảnh báo AI (mất mặt, nhiều người, quay mặt, chuyển tab, âm thanh bất thường).
  - Kho bằng chứng 3 lớp (ảnh màn hình rời tab, ảnh webcam, file ghi âm) và xuất biên bản kỷ luật A4.
  - Đo lường tâm trắc học CTT (độ khó `p-value`, độ phân biệt `D-index` theo Kelley 27%, điểm chữ và GPA 4.0).
  - Cổng thông tin Landing Page (`/`) có mô phỏng phòng thi AI tương tác (3 kịch bản: 1 người, 2 người, thoát tab), mô phỏng làm bài trắc nghiệm, bảng đo lường CTT, bảng vàng mẫu, xem trước nhật ký bằng chứng và hỏi đáp quy chế.
- **Ràng buộc:** Không chế biến số liệu thương mại giả (số trường đại học, số sinh viên giả định, lời chứng thực bịa đặt); giữ nguyên toàn bộ định tuyến, API và luồng nghiệp vụ hiện có.

## Brand Commitments

- **Tên sản phẩm cố định:** `EduGuard`
- **Ngôn ngữ & thuật ngữ cố định:** Tiếng Việt học thuật chính quy (`Giám thị`, `Thí sinh`, `Phòng thi`, `Mã phòng`, `Whitelist`, `Đo lường CTT`, `Biên bản A4`, `Nhật ký vi phạm`).
- **Tự do thị giác:** Màu sắc, phông chữ và phong cách thiết kế hoàn toàn mở để thiết lập một thế giới thị giác mới có bản sắc riêng, tránh phong cách AI tạo hàng loạt.

## Evidence on Hand

- Ứng dụng thật đang chạy cục bộ (`frontend/` Vue 3 trên cổng `5173`, `backend/` .NET 9 API trên cổng `5038`).
- Dữ liệu thống kê thực tế từ API `/Public/stats` và các màn hình tương tác thật trong mã nguồn (`Landing.vue`, `TeacherDashboard.vue`, `StudentDashboard.vue`, `ExamTaking.vue`, `TeacherCheatingLogs.vue`, `TeacherLiveMonitoring.vue`).
- **Không có sẵn (không được bịa đặt):** Logo đối tác các trường đại học, lời chứng thực khách hàng, bảng giá thương mại, hay số liệu tăng trưởng chưa đo đạc.

## Product Principles

1. **Minh bạch và công bằng trước tiên:** Mọi cảnh báo vi phạm đều đi kèm bằng chứng cụ thể đúng ngữ cảnh (rời tab chụp màn hình, nhiều người chụp webcam, nhắc bài ghi âm) để bảo vệ cả thí sinh lẫn giảng viên.
2. **Nghiêm túc học thuật, không phô trương:** Giao diện thể hiện sự chuẩn mực của tổ chức khảo thí đại học, rõ ràng về thứ bậc thông tin, tuyệt đối tránh hiệu ứng lòe loẹt kiểu trò chơi hay quảng cáo AI chung chung.
3. **Vận hành tức thì trên trình duyệt:** Giảm tối đa ma sát kỹ thuật khi vào phòng thi, mọi quy chế và trạng thái thiết bị đều tường minh.
4. **Dữ liệu dẫn dắt quyết định khảo thí:** Từ phòng thi đến bảng điểm và phân tích câu hỏi CTT đều nhất quán, dễ tra cứu và sẵn sàng in ấn thành hồ sơ chính thức.

## Accessibility & Inclusion

- Hỗ trợ đầy đủ dấu tiếng Việt trên mọi cấp chữ hiển thị và nội dung.
- Độ tương phản rõ ràng (WCAG AA/AAA) phù hợp cả thí sinh làm bài tập trung kéo dài và giảng viên giám sát nhiều giờ liền; hỗ trợ điều hướng bàn phím và `prefers-reduced-motion`.
