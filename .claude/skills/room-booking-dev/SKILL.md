---
name: room-booking-dev
description: Quy trình phát triển tính năng, điều chỉnh yêu cầu linh hoạt và cập nhật tiến độ nhất quán cho dự án Quản lý & Đặt lịch Phòng (.NET 6 Web API + MVC) dựa trên Function_Tech_LTW.txt và PROGRESS.md.
---

# Quy trình triển khai & đồng bộ tiến độ

Khi được yêu cầu code tính năng mới, điều chỉnh chức năng đề xuất, sửa lỗi hoặc tiếp tục công việc dang dở:

## Bước 1: Kiểm tra ngữ cảnh & tiến độ
- Đọc `PROGRESS.md` để xác định giai đoạn hiện tại, các API/View đã có và tên class/DTO đã dùng.
- Đối chiếu với `Function_Tech_LTW.txt`. Lưu ý rằng danh sách chức năng ở Phần 3 chỉ là đề xuất ban đầu và có thể thay đổi bất kỳ lúc nào theo yêu cầu người dùng.

## Bước 2: Triển khai đúng chuẩn kiến trúc .NET 6
- **Tầng API:**
  - Tạo/cập nhật DTO riêng (không trả thẳng Entity ra ngoài, đặc biệt `tbNGUOIDUNG`).
  - Dùng `async/await` với EF Core (`ToListAsync`, `FirstOrDefaultAsync`, `SaveChangesAsync`).
  - Trả đúng mã HTTP (`200`, `201`, `204`, `400`, `401`, `403`, `404`, `409`).
  - Áp dụng `[Authorize]` / `[Authorize(Roles = "Admin")]` đúng phân quyền.
- **Tầng MVC:**
  - Gọi API qua `HttpClient` đã cấu hình token từ Session; không gọi thẳng Web API từ JS trình duyệt.

## Bước 3: Cập nhật `PROGRESS.md` & giữ nhất quán sau khi hoàn thành
Sau mỗi lần tạo/sửa code xong:
1. Chuyển `[ ]` thành `[x]` trong `PROGRESS.md` cho đầu việc đã hoàn tất.
2. Nếu người dùng vừa thêm, bớt hoặc sửa đổi chức năng so với đề xuất ban đầu:
   - Cập nhật lại danh sách đầu việc tương ứng trong `PROGRESS.md`.
   - Cập nhật đồng bộ Phần 3 (hoặc Phần 4 nếu đổi CSDL) trong `Function_Tech_LTW.txt` để tài liệu luôn khớp với code thực tế.
3. Ghi rõ file mới tạo hoặc file vừa sửa vào mục **Nhật ký thay đổi gần nhất** (kèm ngày và tóm tắt ngắn).
4. Cập nhật **Bước tiếp theo** để phiên sau tiếp tục liền mạch.