# PHÂN CÔNG — KHOA (~42% khối lượng)

- **Nhánh Git:** `feat/khoa-...` (mỗi TASK một commit nhỏ, merge qua PR riêng)
- **Phạm vi phụ trách:** (1) API danh mục: người dùng, phòng, thiết bị + thống kê; (2) Toàn bộ MVC: nối HttpClient từ Views tĩnh hiện có sang API thật (auth, phòng, booking, duyệt, thông báo, thống kê/AI); (3) Báo cáo + slide bảo vệ.

## KHUNG CHUNG (thống nhất với Tài trước khi code, tránh đụng nhau)
- Không tự ý sửa CSDL — dùng script + seed của Tài (`Docs/Database/*.sql`). Cần thêm cột/bảng thì báo Tài sửa, rồi chạy lại `Scaffold-DbContext -Force`.
- JWT: Tài cấp token với claim `MaND`/`Email`/`VaiTro`; phía MVC (Khoa) chỉ lưu token vào Session (`JwtToken`, `FullName`, `Role`) và gắn header `Authorization: Bearer <token>` khi gọi API — không tự sinh/giải mã token ở MVC.
- Format lỗi API: `{ "message": "...", "traceId": "..." }` do middleware của Tài trả về — MVC hiển thị `message` này cho người dùng.
- DTO ở `SpaceBook.API/DTOs/` là của Tài quản lý; Khoa cần shape mới thì nhắn Tài thêm, không sửa file DTO đang dùng.
- Route API: `api/[controller]`; trùng lịch → `409` (Khoa hiển thị thông báo thân thiện thay vì lỗi thô).

---

### TASK-01: API Quản lý Người dùng (Admin)
- [ ] `GET /api/nguoidung` (lọc vai trò/trạng thái + phân trang `Skip/Take`), `PUT /api/nguoidung/{id}/vaitro`, `PUT /api/nguoidung/{id}/khoa` — tất cả `[Authorize(Roles="Admin")]`, không trả `MatKhauHash`.
- [ ] Test Postman: user thường gọi → `403`; khóa user rồi login → `401`.
- **Xong khi:** đủ 3 endpoint chạy đúng phân quyền, phân trang đúng, response không lộ mật khẩu.

### TASK-02: API Phòng + Thiết bị + Thống kê
- [ ] CRUD `api/phong` (xóa khi còn lịch `ChoDuyet`/`DaDuyet` → `400`; `TrangThai HoatDong/BaoTri`), CRUD `api/thietbi`, gán thiết bị `POST /api/phong/{id}/thietbi`; `GET /api/phong` lọc sức chứa/loại/thiết bị + phân trang.
- [ ] `GET /api/thongke/luotdat` (theo tuần/tháng) + `GET /api/thongke/tyle-sudung` (phòng đặt nhiều nhất), phục vụ Chart.js.
- **Xong khi:** CRUD + lọc/phân trang đúng; endpoint thống kê trả đúng shape đã chốt để vẽ biểu đồ; Postman test đủ case `200/201/204/400/404`.

### TASK-03: MVC Auth thật (thay login giả)
- [ ] Viết lại `AuthController`: `Login`/`Register`/`ChangePassword` gọi API của Tài qua `HttpClient "SpaceBookAPI"`, lưu JWT vào Session; `Logout` xóa Session; xóa logic `demo-token` + `SwitchRole` giả hiện tại.
- [ ] Views `Auth/*`: giữ layout, gắn validation + hiển thị `message` lỗi từ API.
- **Xong khi:** login sai → ở lại form + báo lỗi; login đúng 3 vai trò → vào Dashboard đúng menu; F12 không thấy token lộ ở client.

### TASK-04: MVC Phòng + Tìm kiếm + FullCalendar
- [ ] `RoomsController` + `SearchController` + `BookingController`: gọi `GET /api/phong` (lọc + phân trang), `GET detail`, `POST /api/lichdat`; thay số liệu cứng (48/42/06/12) bằng dữ liệu API.
- [ ] `CalendarController` + `Views/Calendar/Index`: FullCalendar tải sự kiện qua Action MVC (Action gọi tiếp sang API, JS không gọi API trực tiếp); form đặt phòng báo rõ `409` trùng lịch / phòng bảo trì.
- **Xong khi:** lọc + phân trang hoạt động với DB thật; đặt phòng trùng giờ hiện thông báo thân thiện; không còn số liệu tĩnh.

### TASK-05: MVC Lịch cá nhân + Duyệt + Thông báo
- [ ] `MyBookingsController` (xem/hủy lịch của mình), `RequestsController` (Admin duyệt/từ chối kèm lý do, xem `History`/`Detail`), `ProfileController` + badge thông báo (đánh dấu đã đọc).
- [ ] Phân quyền View: user thường không vào được trang Admin (chặn ở Controller, không chỉ ẩn menu).
- **Xong khi:** đi hết luồng user đặt → admin duyệt → user nhận thông báo → user hủy (trước giờ) trên giao diện thật.

### TASK-06: MVC Admin danh mục + Thống kê/AI
- [ ] `EntitiesController` (`accounts/buildings/types/equipment`), `DashboardController`, `SettingsController`: nối sang API TASK-01/02 của Khoa.
- [ ] `AnalyticsController` + `Views/Analytics/Index`: Chart.js vẽ 2 endpoint thống kê; bảng/biểu đồ dự báo tuần tới từ `GET /api/ai/forecast` của Tài (+ nút gọi `POST /api/ai/train` cho Admin).
- **Xong khi:** biểu đồ thống kê + dự báo hiển thị bằng dữ liệu thật; toàn bộ trang Admin hết dữ liệu cứng.

### TASK-07: Kiểm thử + Báo cáo + Slide bảo vệ
- [ ] Postman test toàn bộ endpoint của Khoa + chạy lại collection của Tài sau khi merge 2 nhánh.
- [ ] Viết báo cáo (tên đề tài, use case tổng quát + phân rã, ERD, phần API/MVC/ML) + slide + kịch bản demo (tài khoản Admin/GV/SV, luồng đặt → duyệt → thông báo → dự báo AI).
- **Xong khi:** demo end-to-end không lỗi trên DB mới seed; báo cáo/slide nộp đúng hạn, merge PR `feat/khoa-*` sạch.
