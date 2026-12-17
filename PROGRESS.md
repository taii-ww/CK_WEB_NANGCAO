# TIẾN ĐỘ DỰ ÁN: QUẢN LÝ & ĐẶT LỊCH PHÒNG HỌC, PHÒNG HỌP

- **Tài liệu đặc tả gốc:** `Docs/Function_Tech_LTW.txt` *(Lưu ý: danh sách chức năng ở Phần 3 là đề xuất ban đầu, có thể điều chỉnh linh hoạt trong quá trình làm)*
- **Cập nhật lần cuối:** 2026-12-17 (hoàn thành Đợt 1B — vá toàn bộ lỗi nền tảng Profile, AuthController, Entities, AuthMiddleware, Catalog, Rooms và bảo mật JWT User Secrets)
- **Giai đoạn hiện tại:** Giai đoạn 2–4 (nền tảng đã ổn định; cụm Khoa TASK-01, TASK-02, TASK-03 đã xong)
- **Đang thực hiện:** Đợt 1B hoàn thành và nghiệm thu đạt.
- **Bước tiếp theo:** Triển khai TASK-04 (đặt phòng & tìm phòng trống phía Tài, hoặc ML.NET `FastTree` theo `Docs/TASK-04-ML-Design.md` phía Khoa) sau khi có xác nhận.

---

## Checklist theo 5 giai đoạn (bám sát Phần 7 — có thể thêm/bớt theo thay đổi chức năng)

### Giai đoạn 1: Nền tảng
- [x] Thiết kế ERD & chạy script tạo CSDL `dbQUANLYPHONG` — **đã tạo 10 bảng, index và check constraint trên SQL Server local; ERD Mermaid và script trong Docs**.
- [x] Chèn dữ liệu mẫu — **4 tài khoản demo (Admin/Manager/GV/SV), 10 phòng, thiết bị và 2 lịch; seed chạy lại không nhân đôi**.
- [x] Tạo Solution gồm 2 project `.NET 6`: Web API & MVC — **thực tế: `SpaceBook.sln` = `SpaceBook.API` + `SpaceBook.Web`, `net6.0`**
- [ ] Cài đủ gói NuGet cho các giai đoạn — **đã cài EF Core SQL Server/Design/Tools 6.0.36; JWT, BCrypt và ML chưa cài vào API**.
- [x] Chạy scaffold tạo `Models/` và `AppDbContext` — **10 bảng từ SQL Server, không ghi chuỗi kết nối vào code**.
- [x] Xây dựng `IRepository<T>`, `Repository<T>` và đăng ký DI trong `Program.cs`.
- [x] Chạy thử Swagger thành công — **HTTP 200; hiện chỉ có `WeatherForecastController` mẫu, chưa có endpoint nghiệp vụ**.

### Giai đoạn 2: Lõi nghiệp vụ (Web API)
- [x] Cấu hình JWT Bearer + `BCrypt.Net-Next` (Đăng ký, Đăng nhập, Đổi mật khẩu, cập nhật hồ sơ) — quên mật khẩu và Remember Me giữ mức đơn giản theo quyết định châm chước
- [x] API Quản lý Người dùng (Admin: danh sách, phân quyền, khóa/mở) — list/create/khóa mềm + đổi vai trò/trạng thái; chưa có mở khóa riêng
- [x] API Quản lý Phòng & Thiết bị (CRUD, trạng thái, gán thiết bị, tìm kiếm/lọc phòng) — phân trang và lọc server-side cho catalog/users còn nợ
- [ ] API Đặt phòng (`POST /api/lichdat`) kèm kiểm tra trùng lịch (`409 Conflict`), chặn quá khứ & phòng bảo trì — **chưa có**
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
- [ ] Hoàn thiện hồ sơ cá nhân, điều hướng theo ID, xuất dữ liệu và cài đặt theo các điều khiển hiện có trên giao diện.

### Giai đoạn 4: Thống kê & Học máy (ML.NET)
- [x] API thống kê số lượt đặt theo tuần/tháng & tỷ lệ sử dụng phòng — **đã triển khai `SpaceBook.API/Controllers/AnalyticsController.cs` (`dashboard` + `overview`)**
- [x] Giao diện biểu đồ thống kê bằng Chart.js với dữ liệu thực — **`Dashboard/Index` và `Analytics/Index` đã nối API thật (KPI, biểu đồ Chart.js, top phòng, bộ lọc ngày/tòa nhà/tuần-tháng, trạng thái trống)**
- [ ] Script/hàm sinh dữ liệu mẫu huấn luyện cho `tbLICHDAT` — **chưa có**
- [ ] Xây dựng mô hình ML.NET (`FastTree`) dự đoán mức độ kín phòng (`Cao` / `Thấp`) + đo Accuracy — **chưa có**
- [ ] API `POST /api/ai/train` & `GET /api/ai/forecast` (Admin) — **chưa có**
- [ ] Giao diện bảng/biểu đồ dự báo tuần tới cho Admin — **chưa có**

### Giai đoạn 5: Hoàn thiện & Báo cáo
- [ ] Middleware xử lý ngoại lệ toàn cục (trả JSON lỗi chuẩn) + `try-catch-finally` — **đã thêm middleware JSON và logging; chưa kiểm thử đầy đủ các luồng lỗi nghiệp vụ**.
- [ ] Kiểm thử toàn bộ endpoint bằng Postman — **chưa có endpoint nghiệp vụ để test**
- [ ] Viết báo cáo (Tên đề tài, Use case tổng quát & phân rã, ERD, Phát triển API/MVC/ML) — **chỉ có đặc tả trong `Docs/`**
- [ ] Chuẩn bị kịch bản & tài khoản demo — **hiện demo bằng role giả trong Session (`admin/user/manager`), chưa có tài khoản DB thật**

---

## Quy ước tên đã chốt trong code (cập nhật dần khi tạo file)
- **Tên Project API:** `SpaceBook.API`
- **Tên Project MVC:** `SpaceBook.Web`
- **Nhóm DTO chính (dự kiến):** `LoginDto`, `RegisterDto`, `PhongFilterDto`, `LichDatCreateDto`, `LichDatResponseDto`, `DuyetLichDto` — **chưa tạo file nào**

---

## Nhật ký thay đổi gần nhất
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
