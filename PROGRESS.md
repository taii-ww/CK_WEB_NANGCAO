# TIẾN ĐỘ DỰ ÁN: QUẢN LÝ & ĐẶT LỊCH PHÒNG HỌC, PHÒNG HỌP

- **Tài liệu đặc tả gốc:** `Function_Tech_LTW.txt` *(Lưu ý: danh sách chức năng ở Phần 3 là đề xuất ban đầu, có thể điều chỉnh linh hoạt trong quá trình làm)*
- **Cập nhật lần cuối:** 2026-12-01
- **Giai đoạn hiện tại:** Giai đoạn 1 - Nền tảng
- **Đang thực hiện:** Khởi tạo CSDL `dbQUANLYPHONG` và cấu trúc 2 project `.NET 6`
- **Bước tiếp theo:** Chạy `Scaffold-DbContext` sinh Models & `AppDbContext`, cài đặt `IRepository<T>` / `Repository<T>`

---

## Checklist theo 5 giai đoạn (bám sát Phần 7 — có thể thêm/bớt theo thay đổi chức năng)

### Giai đoạn 1: Nền tảng
- [ ] Thiết kế ERD & chạy script tạo CSDL `dbQUANLYPHONG` (7 bảng + index + check constraint)
- [ ] Chèn dữ liệu mẫu (1 Admin, GV, SV, ~10 phòng, thiết bị, lịch mẫu)
- [ ] Tạo Solution gồm 2 project `.NET 6`: Web API & MVC
- [ ] Cài đủ gói NuGet `6.0.x` cho API & MVC
- [ ] Chạy `Scaffold-DbContext` tạo `Models/` và `AppDbContext`
- [ ] Xây dựng `IRepository<T>`, `Repository<T>` và đăng ký DI trong `Program.cs`
- [ ] Chạy thử Swagger thành công

### Giai đoạn 2: Lõi nghiệp vụ (Web API)
- [ ] Cấu hình JWT Bearer + `BCrypt.Net-Next` (Đăng ký, Đăng nhập, Đổi mật khẩu)
- [ ] API Quản lý Người dùng (Admin: danh sách, phân quyền, khóa/mở)
- [ ] API Quản lý Phòng & Thiết bị (CRUD, trạng thái, gán thiết bị, lọc + phân trang)
- [ ] API Đặt phòng (`POST /api/lichdat`) kèm kiểm tra trùng lịch (`409 Conflict`), chặn quá khứ & phòng bảo trì
- [ ] API Lịch đặt cá nhân & Hủy lịch trước giờ
- [ ] API Duyệt / Từ chối lịch (Admin) + ghi `tbLICHSUDUYET` + tạo `tbTHONGBAO`
- [ ] API Thông báo (lấy danh sách, đánh dấu đã đọc)

### Giai đoạn 3: Giao diện (ASP.NET Core MVC)
- [ ] Cấu hình `AddHttpClient` và `AddSession` lưu JWT phía server
- [ ] Layout chung Bootstrap 5 + phân menu theo vai trò (Admin / GV / SV)
- [ ] Trang Đăng nhập / Đăng ký / Đổi mật khẩu
- [ ] Trang Danh sách phòng (bộ lọc sức chứa, loại phòng, thiết bị + phân trang)
- [ ] Tích hợp FullCalendar xem lịch trống & form đặt phòng
- [ ] Trang Lịch cá nhân & Thông báo
- [ ] Khu vực Admin: Quản lý phòng, thiết bị, người dùng, duyệt/từ chối lịch

### Giai đoạn 4: Thống kê & Học máy (ML.NET)
- [ ] API thống kê số lượt đặt theo tuần/tháng & tỷ lệ sử dụng phòng
- [ ] Giao diện biểu đồ thống kê bằng Chart.js
- [ ] Script/hàm sinh dữ liệu mẫu huấn luyện cho `tbLICHDAT`
- [ ] Xây dựng mô hình ML.NET (`FastTree`) dự đoán mức độ kín phòng (`Cao` / `Thấp`) + đo Accuracy
- [ ] API `POST /api/ai/train` & `GET /api/ai/forecast` (Admin)
- [ ] Giao diện bảng/biểu đồ dự báo tuần tới cho Admin

### Giai đoạn 5: Hoàn thiện & Báo cáo
- [ ] Middleware xử lý ngoại lệ toàn cục (trả JSON lỗi chuẩn) + `try-catch-finally`
- [ ] Kiểm thử toàn bộ endpoint bằng Postman
- [ ] Viết báo cáo (Tên đề tài, Use case tổng quát & phân rã, ERD, Phát triển API/MVC/ML)
- [ ] Chuẩn bị kịch bản & tài khoản demo

---

## Quy ước tên đã chốt trong code (cập nhật dần khi tạo file)
- **Tên Project API:** *(điền tên project thực tế, vd: `QuanLyPhong.API`)*
- **Tên Project MVC:** *(điền tên project thực tế, vd: `QuanLyPhong.Web`)*
- **Nhóm DTO chính:** `LoginDto`, `RegisterDto`, `PhongFilterDto`, `LichDatCreateDto`, `LichDatResponseDto`, `DuyetLichDto`

---

## Nhật ký thay đổi gần nhất
- **2026-12-01:** Khởi tạo `PROGRESS.md`, `CLAUDE.md`, `.claude/skills/room-booking-dev/SKILL.md` và cập nhật `Function_Tech_LTW.txt` với lưu ý chức năng chỉ là đề xuất ban đầu.

---

## Ghi chú kỹ thuật / Lỗi cần lưu ý
- *(Ghi lại các lỗi EF Core, tên cột sinh ra từ Scaffold-DbContext, hoặc lưu ý của giảng viên tại đây để phiên sau không lặp lại.)*