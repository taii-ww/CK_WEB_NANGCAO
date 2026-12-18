# TIẾN ĐỘ DỰ ÁN: QUẢN LÝ & ĐẶT LỊCH PHÒNG HỌC, PHÒNG HỌP

- **Tài liệu đặc tả gốc:** `Docs/Function_Tech_LTW.txt` *(Lưu ý: danh sách chức năng ở Phần 3 là đề xuất ban đầu, có thể điều chỉnh linh hoạt trong quá trình làm)*
- **Cập nhật lần cuối:** 2026-12-18 (hoàn thành Redesign toàn diện UX/UI `SpaceBook.Web` và tách 4 trang quản lý độc lập `/Entities/Accounts`, `/Entities/Buildings`, `/Entities/RoomTypes`, `/Entities/Equipment`)
- **Giai đoạn hiện tại:** Giai đoạn 2–4 (nền tảng đã ổn định; cụm Khoa TASK-01, TASK-02, TASK-03 đã xong)
- **Đang thực hiện:** Đợt 1B hoàn thành và nghiệm thu đạt.
- **Bước tiếp theo:** Triển khai TASK-04 (đặt phòng & tìm phòng trống phía Tài, hoặc ML.NET `FastTree` theo `Docs/TASK-04-ML-Design.md` phía Khoa) sau khi có xác nhận.

---

## Checklist theo 5 giai đoạn (bám sát Phần 7 — có thể thêm/bớt theo thay đổi chức năng)

### Giai đoạn 1: Nền tảng
- [x] Thiết kế ERD & chạy script tạo CSDL `dbQUANLYPHONG` — **đã tạo 10 bảng, index và check constraint trên SQL Server local; ERD Mermaid và script trong Docs**.
- [x] Chèn dữ liệu mẫu — **4 tài khoản demo (Admin/Manager/GV/SV), 10 phòng, thiết bị và 2 lịch; seed chạy lại không nhân đôi**.
- [x] Tạo Solution gồm 2 project `.NET 6`: Web API & MVC — **thực tế: `SpaceBook.sln` = `SpaceBook.API` + `SpaceBook.Web`, `net6.0`**
- [x] Cài đủ gói NuGet cho các giai đoạn — **đã cài EF Core SQL Server/Design/Tools 6.0.36, JwtBearer 6.0.0, BCrypt.Net-Next 4.0.3, Microsoft.ML 2.0.1 & Microsoft.ML.FastTree 2.0.1**.
- [x] Chạy scaffold tạo `Models/` và `AppDbContext` — **10 bảng từ SQL Server, không ghi chuỗi kết nối vào code**.
- [x] Xây dựng `IRepository<T>`, `Repository<T>` và đăng ký DI trong `Program.cs`.
- [x] Chạy thử Swagger thành công — **HTTP 200; hiện chỉ có `WeatherForecastController` mẫu, chưa có endpoint nghiệp vụ**.

### Giai đoạn 2: Lõi nghiệp vụ (Web API)
- [x] Cấu hình JWT Bearer + `BCrypt.Net-Next` (Đăng ký, Đăng nhập, Đổi mật khẩu, cập nhật hồ sơ) — quên mật khẩu và Remember Me giữ mức đơn giản theo quyết định châm chước
- [x] API Quản lý Người dùng (Admin: danh sách, phân quyền, khóa/mở) — list/create/khóa mềm + đổi vai trò/trạng thái; chưa có mở khóa riêng
- [x] API Quản lý Phòng & Thiết bị (CRUD, trạng thái, gán thiết bị, tìm kiếm/lọc phòng) — phân trang và lọc server-side cho catalog/users còn nợ
- [x] API Đặt phòng (`POST /api/lichdat`) kèm kiểm tra trùng lịch (`409 Conflict`), chặn quá khứ & phòng bảo trì — **đã triển khai `LichDatController.cs` (Serializable transaction + retry deadlock), `RoomsController.cs` (`/search`, `/options`, `/{id}`), và nối MVC `Search`, `Rooms/Detail`, `Booking`**
- [ ] API Lịch đặt cá nhân & Hủy lịch trước giờ — **chưa có**
- [x] API Duyệt / Từ chối lịch (`Admin,Manager`) + ghi `tbLICHSUDUYET` + tạo `tbTHONGBAO` — **đã triển khai `SpaceBook.API/Controllers/RequestsController.cs` và nối `Requests/Index`, `Requests/Detail` ở MVC**
- [x] API Thông báo (lấy danh sách, số chưa đọc, đánh dấu đã đọc kèm kiểm tra quyền sở hữu) — **đã triển khai `SpaceBook.API/Controllers/NotificationsController.cs` và nối chuông thông báo `_Layout.cshtml` qua MVC proxy**

### Giai đoạn 3: Giao diện (ASP.NET Core MVC)
- [x] Cấu hình `AddHttpClient` và `AddSession` lưu JWT thật phía server — JWT thật trong Session, gắn Bearer khi gọi API
- [x] Layout và phân quyền thực tế — menu theo role thật + `AuthMiddleware` chặn trang Admin (lưu ý chặn cả `Manager` trong khi API cho phép)
- [x] Đăng nhập / Đăng ký / Đổi mật khẩu / Cập nhật hồ sơ — đã gọi API thật; quên MK và Remember Me giữ mức đơn giản
- [x] Danh sách, tìm kiếm và quản lý phòng + danh mục 4 tab — list/create/edit/delete thật; lọc tòa nhà/trạng thái ở UI phòng và phân trang còn nợ
- [ ] Lịch sử dụng & đặt phòng — **FullCalendar đã tích hợp với sự kiện mẫu và điều hướng lịch; form đặt phòng chưa gửi dữ liệu thật**.
- [ ] Lịch sử dụng & đặt phòng — **FullCalendar đã tích hợp với sự kiện mẫu và điều hướng lịch; form đặt phòng chưa gửi dữ liệu thật**.
- [ ] Lịch cá nhân, lịch sử và thông báo — **có giao diện mẫu, chưa nối dữ liệu, hủy lịch hoặc thông báo thực**.
- [x] Khu vực Admin — **danh mục 4 tab đã nối API list/create/edit/delete, đổi vai trò/trạng thái tài khoản qua UI**
- [x] Hoàn thiện hồ sơ cá nhân, cài đặt hệ thống (`Settings/Index` đọc/lưu `tbCAIDAT`), điều hướng theo ID; *(còn nợ xuất dữ liệu Excel/CSV)*.

### Giai đoạn 4: Thống kê & Học máy (ML.NET)
- [x] API thống kê số lượt đặt theo tuần/tháng & tỷ lệ sử dụng phòng — **đã triển khai `SpaceBook.API/Controllers/AnalyticsController.cs` (`dashboard` + `overview`)**
- [x] Giao diện biểu đồ thống kê bằng Chart.js với dữ liệu thực — **`Dashboard/Index` và `Analytics/Index` đã nối API thật (KPI, biểu đồ Chart.js, top phòng, bộ lọc ngày/tòa nhà/tuần-tháng, trạng thái trống)**
- [x] Script/hàm sinh dữ liệu mẫu huấn luyện cho `tbLICHDAT` — **đã triển khai `SimulatedBookingDataGenerator` (sinh trong bộ nhớ với Seed=42, không ghi vào DB thật)**
- [x] Xây dựng mô hình ML.NET (`FastTree`) dự đoán mức độ kín phòng (`Cao` / `Thấp`) + đo Accuracy — **đã triển khai `RoomForecastService` (`OneHotEncoding` + `FastTreeBinaryTrainer`), lưu `.zip` & `model-metrics.json`**
- [x] API `POST /api/ai/train` & `GET /api/ai/forecast` (Admin) — **đã triển khai `SpaceBook.API/DTOs/AiDTOs.cs` và `SpaceBook.API/Controllers/AiController.cs` (`[Authorize(Roles = "Admin")]`)**
- [x] Giao diện bảng/biểu đồ dự báo tuần tới cho Admin — **đã tích hợp vào `Analytics/Index.cshtml` (nút huấn luyện lại, trạng thái, Accuracy/Precision/Recall/F1/AUC, biểu đồ Chart.js, bảng dự báo & bộ lọc tòa nhà/ngày/mức độ kín, chỉ dành cho `Admin`)**

### Giai đoạn 5: Hoàn thiện & Báo cáo
- [ ] Middleware xử lý ngoại lệ toàn cục (trả JSON lỗi chuẩn) + `try-catch-finally` — **đã thêm middleware JSON và logging; chưa kiểm thử đầy đủ các luồng lỗi nghiệp vụ**.
- [x] Kiểm thử toàn bộ endpoint bằng Postman — **đã tạo `Docs/SpaceBook-Khoa-API.postman_collection.json` và chạy kiểm thử E2E API + AI + MVC đạt kết quả trong `Docs/TEST-REPORT.md`**
- [ ] Viết báo cáo (Tên đề tài, Use case tổng quát & phân rã, ERD, Phát triển API/MVC/ML) — **chỉ có đặc tả trong `Docs/`**
- [ ] Chuẩn bị kịch bản & tài khoản demo — **hiện demo bằng role giả trong Session (`admin/user/manager`), chưa có tài khoản DB thật**

---

## Quy ước tên đã chốt trong code (cập nhật dần khi tạo file)
- **Tên Project API:** `SpaceBook.API`
- **Tên Project MVC:** `SpaceBook.Web`
- **Nhóm DTO chính (dự kiến):** `LoginDto`, `RegisterDto`, `PhongFilterDto`, `LichDatCreateDto`, `LichDatResponseDto`, `DuyetLichDto` — **chưa tạo file nào**

---

## Nhật ký thay đổi gần nhất
- **2026-12-18 (UX/UI Redesign toàn diện):** Thiết kế lại toàn bộ giao diện `SpaceBook.Web` theo chuẩn Enterprise SaaS Dashboard:
  - **Design System & Layout (`site.css`, `_Layout.cshtml`, `site.js`):** Xây dựng hệ thống CSS Variables (`#2563EB`, `#F5F7FB`, typography Inter `14px`/`15px` nội dung, tối thiểu `12px`), thiết kế lại Sidebar 4 nhóm theo Role (chỉ highlight đúng 1 mục active), Header có breadcrumb, popover thông báo thật, nút hamburger (`#btnHamburger`) + backdrop overlay (`#sidebarBackdrop`) cho Tablet/Mobile.
  - **Tách 4 trang quản lý độc lập (`EntitiesController.cs`, `AuthMiddleware.cs`, `Views/Entities/`):** Xóa `Views/Entities/Index.cshtml` dạng 4 tab, tạo `Accounts.cshtml`, `Buildings.cshtml`, `RoomTypes.cshtml`, `Equipment.cshtml` và Partial `_EntitiesSearchToolbar.cshtml` với URL riêng (`/Entities/Accounts`, `/Entities/Buildings`, `/Entities/RoomTypes`, `/Entities/Equipment`), giữ redirect tương thích từ `/Entities/Index?type=...`; giữ kiểm tra quyền Admin-only cho `Accounts` ở cả `AuthMiddleware` và `EntitiesController`.
  - **Chuẩn hóa toàn bộ Razor Views còn lại:** Áp dụng Design System thống nhất cho `Dashboard/Index`, `Analytics/Index`, `Settings/Index`, `Profile/Index`, `Requests/Index|Detail|History`, `Rooms/Index|Detail`, `Search/Index`, `Booking/Index`, `Calendar/Index`, `MyBookings/Index|Detail`, `Auth/Login|Register` (giữ nguyên toàn bộ luồng API, Chart.js, FullCalendar, ML.NET).
  - **Build & Kiểm thử:** `dotnet build SpaceBook.sln -c Release` thành công (0 Error, 4 Warning `NETSDK1138` EOL `net6.0`); kiểm thử HTTP/E2E đạt: 4 URL `/Entities/*` + redirect cũ hoạt động, CRUD Tòa nhà (Tạo/Sửa/Xóa) + tìm kiếm đạt, phân quyền Admin/Manager/SV đạt, toàn bộ route chính trả HTTP 200 với `active=1`. Lưu ý tồn đọng: `chrome_devtools` MCP không khả dụng trong môi trường nên cần kiểm tra trực quan bằng trình duyệt thực (Desktop/Tablet/Mobile).
- **2026-12-18 (Khoa TASK-06 QA):** Tạo Postman Collection (`Docs/SpaceBook-Khoa-API.postman_collection.json`) và báo cáo kiểm thử (`Docs/TEST-REPORT.md`). Build Release 0 Error; chạy kiểm thử tích hợp toàn diện cụm Khoa (`TASK-01`..`TASK-05`) + luồng E2E đặt phòng đạt (401/403/404/409/400, ma trận quyền, AI FastTree, MVC 7 trang + fallback khi API tắt). Ghi nhận tồn đọng: khôi phục 4 endpoint TASK-05 của Tài trong `LichDatController.cs` và nối `MyBookings`/`Calendar` trước khi hoàn tất toàn dự án.
- **2026-12-18 (Khoa TASK-05):** Hoàn thiện chức năng Cài đặt hệ thống: tạo `SpaceBook.API/DTOs/CaiDatDTOs.cs` và `SpaceBook.API/Controllers/SettingsController.cs` (`[Authorize(Roles = "Admin")]`, `GET`/`PUT /api/settings` đọc/ghi `tbCAIDAT`); áp dụng quy tắc `SoNgayDatTruocToiDa` và `GioMoCua`/`GioDongCua` vào `LichDatController.Create` (`GuiThongBaoDuyet` và `GioMoCua`/`GioDongCua` cũng đã được áp dụng trong `RequestsController` & `AnalyticsController`); nối MVC `SettingsViewModel`, `SettingsController.cs`, `Settings/Index.cshtml` qua `IHttpClientFactory`. Build Release 0 Error và kiểm thử đạt 6/6 case (phân quyền `403`, validation `400`, lưu/tải lại giữ nguyên giá trị, quy tắc áp dụng thực tế khi đặt phòng). Chú ý: quy tắc `SoGioHuyTruoc` cần phối hợp áp dụng khi Tài triển khai/khôi phục endpoint hủy lịch ở TASK-05.
- **2026-12-18 (Khoa TASK-04 AI UI):** Bổ sung metrics đầy đủ vào `AiForecastResponseDto`, thêm `TrainAi` (`[HttpPost]`) và tải `GET /api/ai/forecast` cho riêng `Admin` trong `SpaceBook.Web/Controllers/AnalyticsController.cs`, hoàn thiện `Analytics/Index.cshtml` (khu vực điều khiển huấn luyện, bảng metrics Accuracy/Precision/Recall/F1/AUC/Train-Test, biểu đồ Chart.js dự báo theo ngày, bảng dự báo tuần tới có phân trang và bộ lọc tòa nhà/ngày/mức độ kín). Build Release 0 Error; kiểm thử E2E MVC+API đạt 5/5 case (Admin xem/lọc đạt, Manager không thấy khu vực AI, SV bị redirect `/Dashboard/Index`).
- **2026-12-18 (Khoa TASK-04 AI API):** Triển khai `SpaceBook.API/DTOs/AiDTOs.cs` (`AiTrainResponseDto`, `AiForecastItemDto`, `AiForecastResponseDto`) và `SpaceBook.API/Controllers/AiController.cs` (`[Authorize(Roles = "Admin")]`: `POST /api/ai/train` và `GET /api/ai/forecast`), bổ sung xử lý file `.zip` hỏng trong `RoomForecastService.cs`. Build Release 0 Error; kiểm thử API đạt 100% (`Manager`/`GV`/`SV` bị chặn `403`, chưa có model/model hỏng trả `HasModel=false`, không có phòng hoạt động trả `400`, Admin train `Accuracy=0.8714` & forecast `490` slot tuần tới). Chưa tích hợp UI `Analytics/Index`.
- **2026-12-18 (Khoa TASK-04 ML Core):** Cài `Microsoft.ML` 2.0.1 và `Microsoft.ML.FastTree` 2.0.1 cho `SpaceBook.API`. Tạo `SpaceBook.API/ML/RoomOccupancyModels.cs`, `SimulatedBookingDataGenerator.cs` (Seed=42, 20 tuần: 1–4 khởi tạo lịch sử, 5–16 Train 5.880 mẫu, 17–20 Test 1.960 mẫu, chống Data Leakage), `Services/IRoomForecastService.cs`, `Services/RoomForecastService.cs` (`OneHotEncoding` + `FastTreeBinaryTrainer`), đăng ký DI trong `Program.cs`. Build Release 0 Error; kiểm thử thực tế lưu `MLModels/room-occupancy-model.zip` & `model-metrics.json` đạt `Accuracy=0.8714`, `Precision=0.8987`, `Recall=0.8943`, `F1=0.8965`, `AUC=0.9621`, `tbLICHDAT` không đổi, nạp lại `.zip` dự đoán 490 slot thành công. Chưa làm Controller và UI.
- **2026-12-18 (Khoa TASK-04A):** Hoàn thành phân tích CSDL `dbQUANLYPHONG` và thiết kế chuẩn bị dữ liệu ML.NET (`Docs/TASK-04A-data-analysis.md`): đối chiếu tên cột/kiểu dữ liệu 6 bảng liên quan, xác định 6 đặc trưng (`ThuTrongTuan`, `KhungGio`, `LoaiPhong` OneHotEncoding, `SucChua`, `CoMayChieu`, `TyLeSuDungLichSu`), thiết kế mô phỏng 20 tuần trong bộ nhớ (`Random(42)`), chia Train (tuần 5–16) / Test (tuần 17–20) chống Data Leakage. Chưa viết code ML.NET.
- **2026-12-17 (Tài TASK-04):** Triển khai tìm phòng khả dụng (`GET /api/rooms/search`, `GET /api/rooms/options`), chi tiết phòng kèm lịch ẩn danh (`GET /api/rooms/{id}?ngay=...`), và đặt phòng (`SpaceBook.API/DTOs/BookingDTOs.cs`, `SpaceBook.API/Controllers/LichDatController.cs`: `POST /api/lichdat` lấy `MaND` từ JWT, dùng `IsolationLevel.Serializable` + deadlock retry chống đặt trùng đồng thời). Hoàn thiện MVC `SearchController`, `RoomsController.Detail`, `BookingController`, `RoomSearchModels.cs`. Build Release 0 Error và chạy đạt 15/15 test case (bao gồm chạm biên 10:00–12:00 và 2 request đồng thời `201`/`409`).
- **2026-12-17 (Đợt 1B):**
  - **Phần A (Profile):** Thêm `GET /api/auth/profile` (`UserProfileDto`), xóa `AuthController.UpdateProfile` thừa ở MVC, nối `ProfileController.Index` gọi API thật qua `IHttpClientFactory`, sửa `Profile/Index.cshtml` hiển thị đúng dữ liệu DB và xử lý `401` về `/Auth/Login`.
  - **Phần B (Phân quyền):** Sửa `AuthMiddleware.cs` (hết `CS8602`), đồng bộ quyền MVC với API (`GV`/`SV` bị chặn khu vực quản trị; `Manager` được vào `/analytics`, `/requests`, `/entities?type=buildings|types|equipment`, bị chặn `/settings` và tab `accounts`).
  - **Phần C (Tài khoản & Danh mục):** Bỏ mật khẩu hard-code `123456`, thêm `AdminCreateUserDto`, tách `lock`/`unlock` ở `UsersController` (chặn tự khóa/hạ quyền Admin đang đăng nhập), kiểm tra trùng `KyHieu` và validate ở `CatalogController`, sửa modal tạo/sửa tài khoản ở `Entities/Index.cshtml`.
  - **Phần D (Rooms):** Tách `GanThietBiDto` sang `CatalogDTOs.cs`, thêm kiểm tra FK `MaToa`/`MaLoai`, `TrangThai`, và tham số `sortBy` thực tế ở `RoomsController.cs` (API); mã hóa URL và đọc lỗi JSON sạch ở `RoomsController.cs` (MVC).
  - **Phần E (Bảo mật):** Xóa `Jwt:Key` khỏi `SpaceBook.API/appsettings.json`, chuyển sang `.NET User Secrets` với khóa mới ngẫu nhiên 64 ký tự và kiểm tra startup ở `Program.cs`. Build Release 0 Error và kiểm thử API đạt 12/12 case.
- **2026-12-17 (Khoa TASK-03):** Triển khai API thống kê (`SpaceBook.API/DTOs/AnalyticsDTOs.cs`, `SpaceBook.API/Controllers/AnalyticsController.cs`: `GET /api/analytics/dashboard`, `GET /api/analytics/overview` `[Authorize(Roles = "Admin,Manager")]`), loại bỏ lịch `Huy`, định nghĩa rõ công thức tỷ lệ sử dụng phòng (`Tổng giờ DaDuyet / (Phòng hoạt động × Giờ mở cửa/ngày × Số ngày)`), hỗ trợ lọc `fromDate`, `toDate`, `maToa`, `groupBy=week|month`. Nối `Dashboard/Index` và `Analytics/Index` qua `IHttpClientFactory` + Chart.js dữ liệu thực. Build Release đạt (0 Error) và đối chiếu số liệu API khớp SQL Server `dbQUANLYPHONG`.
- **2026-12-17 (Khoa TASK-02):** Triển khai lịch sử xét duyệt (`GET /api/requests/history` tìm mã/người xử lý, lọc hành động/ngày, phân trang) và thông báo (`SpaceBook.API/Controllers/NotificationsController.cs`: `GET /api/notifications`, `GET /api/notifications/unread-count`, `POST /api/notifications/{id}/read` kiểm tra quyền sở hữu `403`). Nối `Requests/History.cshtml`, tạo MVC proxy `SpaceBook.Web/Controllers/NotificationsController.cs`, cập nhật chuông thông báo thật và badge chưa đọc trong `_Layout.cshtml` + `site.js` (xóa badge `12` và nội dung mẫu). Build Release đạt (0 Error) và kiểm thử API + SQL Server đạt (duyệt/từ chối tạo thông báo đúng người đặt, tài khoản khác bị chặn `403`, đánh dấu đã đọc cập nhật `DaDoc = 1`).
- **2026-12-17 (Khoa TASK-01):** Triển khai API xét duyệt yêu cầu (`SpaceBook.API/DTOs/RequestDTOs.cs`, `SpaceBook.API/Controllers/RequestsController.cs`) với phân quyền `Admin,Manager`, lọc trạng thái/tòa nhà, tìm kiếm mã/người/phòng, phân trang, xem chi tiết kèm lịch trong ngày/trùng lịch/timeline, duyệt (`POST /api/requests/{id}/approve`) và từ chối (`POST /api/requests/{id}/reject`) trong transaction kèm ghi `tbLICHSUDUYET` và `tbTHONGBAO`. Hoàn thiện MVC `SpaceBook.Web/Models/RequestModels.cs`, `SpaceBook.Web/Controllers/RequestsController.cs`, `Requests/Index.cshtml`, `Requests/Detail.cshtml`. Build Release đạt (0 Error) và kiểm thử API đạt các case 403, 404, 400 (thiếu lý do, duyệt lặp), duyệt/từ chối thành công và lưu `tbLICHSUDUYET`.
- **2026-12-17 (Đợt 1A):** Sửa [SpaceBook.Web/Views/Shared/_Layout.cshtml](SpaceBook.Web/Views/Shared/_Layout.cshtml) (xóa thẻ `<footer>` và `</main>` bị lặp, chuyển link `AIForecast` trên menu Admin sang `/Analytics/Index` tránh 404); hoàn thiện cấu trúc HTML/CSS, hiển thị lỗi `ViewBag.Error` và validation cho [SpaceBook.Web/Views/Auth/Register.cshtml](SpaceBook.Web/Views/Auth/Register.cshtml) đồng bộ với `Login.cshtml`. Build `SpaceBook.Web` và `SpaceBook.sln` ở chế độ Release thành công (0 Error). Còn tồn tại các lỗi logic cho Đợt 1B (`Profile/Index`, `AuthController.UpdateProfile`, `Entities/Index`, `AuthMiddleware`, `CatalogController`).
- **2026-12-02:** Chấp nhận bản sửa task-02/task-03 (chưa commit): thêm `PUT api/auth/profile`, CRUD + tìm kiếm phòng/danh mục, sửa/xóa, gán thiết bị; build đạt. Tick `[x]` TASK-02/TASK-03 trong `Docs/Task/Tai.md` với ghi chú châm chước quên MK + Remember Me và các điểm vệ sinh code còn lại.
- **2026-12-02:** Rà soát commit task-02 (`1a13155`) và task-03 (`7f5e555`): build đạt, JWT/BCrypt/API phòng-danh mục-người dùng và MVC login/danh sách đã chạy thật; nhưng chưa đủ điều kiện nghiệm thu `Tai.md` (thiếu cập nhật hồ sơ, quên mật khẩu, sửa/xóa phòng và sửa/tìm kiếm/phân trang danh mục). Giữ nguyên checkbox `Tai.md`, chỉ cập nhật hiện trạng `PROGRESS.md`, chưa tick hoàn thành.
- **2026-12-02:** Theo yêu cầu, chốt thiết kế CSDL đã triển khai mà không chờ thống nhất; đánh dấu hoàn thành mục ERD/script, bỏ yêu cầu bàn giao riêng. Hướng dẫn và thiết kế tiếp tục lưu trong `Docs`; API nghiệp vụ và phân quyền chưa được triển khai.
- **2026-12-02:** TASK-01: thêm `Docs/TASK-01-schema.sql`, `TASK-01-seed.sql`, `TASK-01-ERD.mmd`, `TASK-01-schema.md`; bổ sung schema 10 bảng vào đặc tả; tạo CSDL local và seed, scaffold `SpaceBook.API/Models`, thêm EF Core 6.0.36, repository và middleware, cấu hình DI/kết nối. Build solution thành công, Swagger HTTP 200, EF đọc 10 phòng; seed chạy lại không nhân đôi. Thiết kế/quyền và contract chưa được nhóm thống nhất, chưa render ảnh ERD.
- **2026-12-02:** Rà soát tĩnh các Razor view và JS, phân công lại `Docs/Task/Tai.md` và `Docs/Task/Khoa.md` theo tương tác UI và cụm API–MVC; Tài nhận nền tảng, tài khoản, phòng và đặt lịch; Khoa nhận xét duyệt, thông báo, thống kê, AI, cài đặt và báo cáo. Sửa checklist để phân biệt giao diện mẫu với chức năng hoàn chỉnh; FullCalendar và Chart.js đã tích hợp nhưng dùng dữ liệu mẫu. Các chức năng/tables phát sinh từ UI cần được thống nhất và cập nhật đặc tả khi chốt thiết kế.
- **2026-12-02:** Tạo `Docs/Task/Tai.md` (~58%: nền tảng DB/EF + auth + đặt/duyệt lịch + thông báo + middleware lỗi + ML.NET) và `Docs/Task/Khoa.md` (~42%: API danh mục/thống kê + toàn bộ MVC nối API thật + báo cáo/slide), chia theo cụm độc lập trên 2 nhánh `feat/tai-*` / `feat/khoa-*`.
- **2026-12-02:** Rà soát toàn repo: Solution `SpaceBook.sln` có đúng 2 project `.NET 6` (`SpaceBook.API`, `SpaceBook.Web`); API nguyên template (`WeatherForecastController`, chưa EF/JWT/Repository/DTO/connection string); MVC đã cấu hình Session + HttpClient nhưng toàn bộ 12 Controllers chỉ `return View()` (riêng `AuthController` login giả `demo-token`); Views giao diện cơ bản hoàn chỉnh (Dashboard/Rooms/Requests/Calendar/Analytics/MyBookings/Entities/Search/Profile/Settings) với dữ liệu cứng; chưa có file SQL, Models, AppDbContext, JWT; Chart.js và FullCalendar dùng dữ liệu mẫu. Cập nhật checklist phản ánh đúng hiện trạng, chuyển giai đoạn hiện tại sang Giai đoạn 3 (UI tĩnh).
- **2026-12-01:** Khởi tạo `PROGRESS.md`, `CLAUDE.md`, `.claude/skills/room-booking-dev/SKILL.md` và cập nhật `Function_Tech_LTW.txt` với lưu ý chức năng chỉ là đề xuất ban đầu.

---

## Ghi chú kỹ thuật / Lỗi cần lưu ý
- `Function_Tech_LTW.txt` nằm ở `Docs/Function_Tech_LTW.txt`, không nằm ở root — đọc đúng đường dẫn này.
- `SpaceBook.Web/Program.cs` đã đúng thứ tự `UseSession()` trước `MapControllerRoute`, route mặc định `{controller=Auth}/{action=Login}`.
- `AuthController` hiện bỏ `IHttpClientFactory`, login giả lập theo `role` → khi làm JWT thật phải viết lại hoàn toàn action này.
- API `appsettings.json` có connection string local Windows Authentication; JWT key và cấu hình xác thực chưa có. Tài khoản seed và mật khẩu demo công khai chỉ dùng local.
- EF Core SQL Server/Design/Tools 6.0.36 đã cài; JwtBearer, BCrypt và ML.NET chưa được thêm vào API. Tuân thủ quy định phiên bản gói trong `CLAUDE.md`.
