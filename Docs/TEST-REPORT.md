# BÁO CÁO KIỂM THỬ TÍCH HỢP — SPACEBOOK (CỤM KHOA & LUỒNG E2E)

- **Ngày kiểm thử:** 2026-12-18
- **Phạm vi:** `TASK-01` (Xét duyệt), `TASK-02` (Lịch sử & Thông báo), `TASK-03` (Dashboard & Thống kê), `TASK-04` (AI ML.NET FastTree), `TASK-05` (Cài đặt hệ thống) và luồng tích hợp E2E với đặt phòng.
- **Postman Collection:** [Docs/SpaceBook-Khoa-API.postman_collection.json](SpaceBook-Khoa-API.postman_collection.json)
- **Kết quả Build Solution (`dotnet build SpaceBook.sln -c Release`):** **Thành công** (`0 Error(s)`, `4 Warning(s)` EOL `net6.0`).

---

## 1. Kết quả Kiểm thử API, Phân quyền & Trạng thái HTTP

| Nhóm / Test Case | Kết quả thực tế | Trạng thái |
|---|---|---|
| `401 Unauthorized` (Gọi `/api/requests` không có JWT) | HTTP `401` | PASS |
| `403 Forbidden` (Ma trận quyền `Manager` / `GV` / `SV`) | `Manager`: `requests=200`, `analytics=200`, `ai=403`, `settings=403`. `SV`/`GV`: chặn `403` toàn bộ API quản trị & duyệt | PASS |
| `404 Not Found` (`GET /api/requests/999999`, `POST /api/notifications/999999/read`) | HTTP `404` | PASS |
| `400 Bad Request` (Từ chối thiếu lý do, duyệt lặp lần 2, `GioMoCua >= GioDongCua`, không có phòng hoạt động khi train AI) | HTTP `400` kèm thông báo tiếng Việt rõ ràng | PASS |
| `409 Conflict` (Đặt trùng khung giờ đã có lịch `ChoDuyet`/`DaDuyet`, và 2 request đồng thời) | HTTP `409` (`req1=201`, `req2=409`) | PASS |
| Quyền sở hữu thông báo (`GV` đánh dấu đọc thông báo của `SV`) | HTTP `403 Forbidden`; `GET /api/notifications` của `GV` không thấy thông báo của `SV` | PASS |
| Đánh dấu đã đọc cập nhật SQL Server | `POST /api/notifications/{id}/read` cập nhật `tbTHONGBAO.DaDoc = 1`, giảm `unreadCount` | PASS |
| Thống kê đối chiếu SQL Server & trường hợp rỗng | Khớp `tbPHONG=10`, `tbLICHDAT (khác Huy)`, tỷ lệ sử dụng; khoảng `2099-01-01..31` trả `0` | PASS |
| Áp dụng cấu hình `tbCAIDAT` vào đặt phòng | Đặt quá `SoNgayDatTruocToiDa` hoặc trước `GioMoCua` bị chặn `400` | PASS |

---

## 2. Kết quả Kiểm thử AI (ML.NET `FastTreeBinaryTrainer`)

| Hạng mục kiểm thử | Kết quả thực tế | Trạng thái |
|---|---|---|
| Tính tái lập bộ dữ liệu mô phỏng (`Seed = 42`) | `Deterministic = True` (`Train=5880`, `Test=1960`) | PASS |
| Phân bố nhãn & chống Data Leakage | Train (`High=3667, Low=2213`), Test (`High=1220, Low=740`); chia theo thời gian (Tuần 5–16 / Tuần 17–20) | PASS |
| Không ghi dữ liệu mô phỏng vào `tbLICHDAT` | `tbLICHDAT` trước và sau train giữ nguyên | PASS |
| Chỉ số đánh giá trên tập Test (dữ liệu mô phỏng) | `Accuracy=0.8714`, `Precision=0.8987`, `Recall=0.8943`, `F1=0.8965`, `AUC=0.9621` | PASS |
| Lưu & đọc lại mô hình `.zip` | Lưu `MLModels/room-occupancy-model.zip` & `model-metrics.json`; dự báo `490` slot tuần tới (`Cao=315, Thap=175`) | PASS |
| Chưa có model / File model bị hỏng | `GET /api/ai/forecast` trả `200 OK` với `HasModel=false` kèm thông báo hướng dẫn, không văng `500` | PASS |
| Phân quyền AI | `Manager`, `GV`, `SV` gọi `/api/ai/train` & `/api/ai/forecast` đều bị chặn `403` | PASS |

---

## 3. Kết quả Kiểm thử Giao diện MVC & Luồng E2E

- **Luồng E2E (SV → Đặt phòng → Admin duyệt → Lịch sử → Thông báo → Chi tiết):**
  - `SV` tìm phòng (`GET /api/rooms/search?soNguoi=20`) → đặt phòng (`POST /api/lichdat`) tạo lịch `ChoDuyet` (`201`).
  - `Admin` duyệt (`POST /api/requests/{id}/approve`) → ghi `tbLICHSUDUYET` (`hist=1`), tạo `tbTHONGBAO` cho `SV` → `SV` đánh dấu đã đọc (`unreadAfterRead` giảm đúng).
- **Kiểm tra các trang MVC (`SpaceBook.Web`):**
  - `/Dashboard/Index`, `/Analytics/Index`, `/Requests/Index`, `/Requests/History`, `/Requests/Detail/{id}`, `/Settings/Index`, `/Notifications/List` đều trả HTTP `200` với dữ liệu thật từ API.
  - `Manager` mở `/Analytics/Index` xem được thống kê nhưng **không** thấy khu vực AI; `SV` mở `/Analytics/Index` bị chuyển hướng về `/Dashboard/Index`.
- **Kiểm thử API phụ thuộc ngừng hoạt động:** Khi tắt `SpaceBook.API`, mở `/Requests/Index` và `/Analytics/Index` trên `SpaceBook.Web` vẫn trả HTTP `200` và hiển thị thông báo lỗi kết nối thân thiện, không crash ứng dụng.

---

## 4. Danh sách Lỗi đã phát hiện, Đã sửa và Còn tồn tại

### Đã phát hiện & Đã sửa trong quá trình triển khai
1. **Lỗi `400 Bad Request` ở `AnalyticsController.GetOverview`:** Tham số `[FromQuery] string groupBy = "month"` bị `[ApiController]` coi là bắt buộc do `Nullable: enable` → đã sửa thành `string? groupBy = "month"`.
2. **Lỗi không hiển thị đầy đủ metrics AI sau khi F5 `Analytics/Index`:** Đã bổ sung `PositivePrecision`, `PositiveRecall`, `F1Score`, `AreaUnderRocCurve`, `TrainCount`, `TestCount` vào `AiForecastResponseDto`.
3. **Lỗi đọc file `.zip` hỏng có thể gây `500`:** Đã bọc `try-catch` khi load `.zip` trong `RoomForecastService.GetForecastAsync()` để trả `HasModel = false` an toàn.

### Còn tồn tại / Ngoài phạm vi cụm Khoa (cần lưu ý khi bàn giao)
1. ~~**Cụm Tài `TASK-05` (`MyBookings`, `Calendar`)**~~ → **Đã khôi phục và nghiệm thu ngày 2026-12-18** (xem Mục 5 bên dưới).
2. **Chức năng xuất file Excel/CSV** ở `Requests/Index`, `Requests/History`, `Analytics/Index`: chưa triển khai.
3. **Kiểm thử trực quan trên trình duyệt (Chrome DevTools):** Các kịch bản đã kiểm thử đầy đủ bằng HTTP/E2E script thực tế trên `SpaceBook.Web` + `SpaceBook.API` + SQL Server; `chrome_devtools` MCP chưa khả dụng trong môi trường để bấm chuột trực tiếp trên trình duyệt cho FullCalendar/Chart.js/modal.

---

## 5. Kết quả Kiểm thử Khôi phục Lịch đặt cá nhân & Calendar (2026-12-18)

| Nhóm / Test Case | Kết quả thực tế | Trạng thái |
|---|---|---|
| Không có JWT (`mine`, `mine/{id}`, `cancel`, `calendar`) | Cả 4 endpoint trả HTTP `401` | PASS |
| Sinh viên `sv@demo.local` (`GET /api/lichdat/mine`, `/MyBookings/Index`, `/Detail/{id}`) | Chỉ nhận lịch của SV (gồm seed `A101`, `MaLich=1`), không thấy lịch GV (`MaLich=2`); `mine/2` trả `404`; `Detail/2` redirect `/MyBookings/Index`; `page=0` trả `400` | PASS |
| Giảng viên `gv@demo.local` (`GET /api/lichdat/mine`, `/MyBookings/Index`) | Chỉ nhận lịch của GV (gồm seed `B101`, `MaLich=2`), không thấy lịch SV (`MaLich=1`) | PASS |
| Lịch sử đặt phòng (`/MyBookings/History`) | Lịch tương lai không xuất hiện trong History; lịch đã hủy (`Huy`) và lịch đã kết thúc xuất hiện trong History; khi rỗng hiển thị `"Không có lịch đặt phù hợp."` | PASS |
| Hủy lịch & `SoGioHuyTruoc` (`PUT /api/lichdat/{id}/cancel`, `/MyBookings/Cancel`) | Hủy lịch hợp lệ cập nhật `TrangThai='Huy'` trong SQL Server (không xóa dòng); hủy lại lần 2 trả `400`; hủy lịch người khác trả `404`; đặt `SoGioHuyTruoc=48` khiến `CoTheHuy=false`, ẩn nút Hủy trên UI và API trả `400`; lịch đã bắt đầu `CoTheHuy=false` và trả `400` | PASS |
| Danh sách tòa nhà & sự kiện Calendar (`GET /api/rooms/options`, `GET /api/lichdat/calendar`, `/Calendar/Index`, `/Calendar/Events`) | Dropdown tòa nhà nạp đủ 3 tòa (`Tòa A`, `Tòa B`, `Tòa C`); SV/GV/Manager/Admin xem được `calendar` (`200`) và `/Calendar/Events` (`200`); khoảng `2030-10-25..27` trả `[1, 2]`; lọc `maToa=1` còn `A101`; khoảng trống `2099-01-01..31` trả `200 []`; không lộ PII (`mucDich`, `tenND`, `email`, `maND`, `ghiChu`) | PASS |
