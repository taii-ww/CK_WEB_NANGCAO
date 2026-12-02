# TIẾN ĐỘ DỰ ÁN: QUẢN LÝ & ĐẶT LỊCH PHÒNG HỌC, PHÒNG HỌP

- **Tài liệu đặc tả gốc:** `Docs/Function_Tech_LTW.txt` *(Lưu ý: danh sách chức năng ở Phần 3 là đề xuất ban đầu, có thể điều chỉnh linh hoạt trong quá trình làm)*
- **Cập nhật lần cuối:** 2026-12-02 (rà soát thực tế source code)
- **Giai đoạn hiện tại:** Giai đoạn 3 - Giao diện (khung UI tĩnh, chưa nối backend)
- **Đang thực hiện:** Backend Web API vẫn là template trắng; cần dựng CSDL + EF Core + JWT + nghiệp vụ đặt/duyệt lịch
- **Bước tiếp theo:** Viết script SQL `dbQUANLYPHONG` (7 bảng tb*) → cài NuGet EF Core 6.0.x + JwtBearer + BCrypt → `Scaffold-DbContext` sinh Models/`AppDbContext` → `IRepository<T>`/`Repository<T>`

---

## Checklist theo 5 giai đoạn (bám sát Phần 7 — có thể thêm/bớt theo thay đổi chức năng)

### Giai đoạn 1: Nền tảng
- [ ] Thiết kế ERD & chạy script tạo CSDL `dbQUANLYPHONG` (7 bảng + index + check constraint) — **chưa có file .sql nào trong repo**
- [ ] Chèn dữ liệu mẫu (1 Admin, GV, SV, ~10 phòng, thiết bị, lịch mẫu) — **chưa có**
- [x] Tạo Solution gồm 2 project `.NET 6`: Web API & MVC — **thực tế: `SpaceBook.sln` = `SpaceBook.API` + `SpaceBook.Web`, `net6.0`**
- [ ] Cài đủ gói NuGet `6.0.x` cho API & MVC — **mới chỉ có `Swashbuckle.AspNetCore 6.5.0` ở API; thiếu EF Core, Tools, JwtBearer, BCrypt, ML**
- [ ] Chạy `Scaffold-DbContext` tạo `Models/` và `AppDbContext` — **chưa có thư mục `Models/`, chưa có `AppDbContext`**
- [ ] Xây dựng `IRepository<T>`, `Repository<T>` và đăng ký DI trong `Program.cs` — **chưa có**
- [ ] Chạy thử Swagger thành công — **API mới chỉ có `WeatherForecastController` mẫu**

### Giai đoạn 2: Lõi nghiệp vụ (Web API)
- [ ] Cấu hình JWT Bearer + `BCrypt.Net-Next` (Đăng ký, Đăng nhập, Đổi mật khẩu) — **chưa có**
- [ ] API Quản lý Người dùng (Admin: danh sách, phân quyền, khóa/mở) — **chưa có**
- [ ] API Quản lý Phòng & Thiết bị (CRUD, trạng thái, gán thiết bị, lọc + phân trang) — **chưa có**
- [ ] API Đặt phòng (`POST /api/lichdat`) kèm kiểm tra trùng lịch (`409 Conflict`), chặn quá khứ & phòng bảo trì — **chưa có**
- [ ] API Lịch đặt cá nhân & Hủy lịch trước giờ — **chưa có**
- [ ] API Duyệt / Từ chối lịch (Admin) + ghi `tbLICHSUDUYET` + tạo `tbTHONGBAO` — **chưa có**
- [ ] API Thông báo (lấy danh sách, đánh dấu đã đọc) — **chưa có**

### Giai đoạn 3: Giao diện (ASP.NET Core MVC)
- [x] Cấu hình `AddHttpClient` và `AddSession` lưu JWT phía server — **`SpaceBook.Web/Program.cs` đã có `AddSession` + `AddHttpClient("SpaceBookAPI")` + `AddHttpContextAccessor`, route mặc định `Auth/Login`**
- [x] Layout chung Bootstrap 5 + phân menu theo vai trò (Admin / GV / SV) — **`Views/Shared/_Layout.cshtml` + `site.css`; Dashboard phân nhánh `user/admin/manager` theo Session**
- [x] Trang Đăng nhập / Đăng ký / Đổi mật khẩu — **khung View `Auth/Login.cshtml` xong, nhưng `AuthController` chỉ là login giả (`demo-token`, không gọi API, không kiểm tra mật khẩu)**
- [x] Trang Danh sách phòng (bộ lọc sức chứa, loại phòng, thiết bị + phân trang) — **khung View `Rooms/Index`, `Rooms/Detail`, `Search/Index` xong với số liệu cứng (48/42/06/12); filter chưa gọi API**
- [x] Tích hợp FullCalendar xem lịch trống & form đặt phòng — **khung View `Calendar/Index`, `Booking/Index` đã có; Controllers chỉ `return View()`, chưa nối API**
- [x] Trang Lịch cá nhân & Thông báo — **khung View `MyBookings/Index`, `Profile/Index` đã có, dữ liệu tĩnh**
- [x] Khu vực Admin: Quản lý phòng, thiết bị, người dùng, duyệt/từ chối lịch — **khung View `Requests/Index|Detail|History`, `Entities/Index`, `Analytics/Index`, `Settings/Index` đã có (theo commit "hoàn thành giao diện"); toàn bộ nút bấm mới `showToast`/tĩnh**

### Giai đoạn 4: Thống kê & Học máy (ML.NET)
- [ ] API thống kê số lượt đặt theo tuần/tháng & tỷ lệ sử dụng phòng — **chưa có**
- [ ] Giao diện biểu đồ thống kê bằng Chart.js — **mới có khung trang `Analytics/Index`, chưa có Chart.js thật**
- [ ] Script/hàm sinh dữ liệu mẫu huấn luyện cho `tbLICHDAT` — **chưa có**
- [ ] Xây dựng mô hình ML.NET (`FastTree`) dự đoán mức độ kín phòng (`Cao` / `Thấp`) + đo Accuracy — **chưa có**
- [ ] API `POST /api/ai/train` & `GET /api/ai/forecast` (Admin) — **chưa có**
- [ ] Giao diện bảng/biểu đồ dự báo tuần tới cho Admin — **chưa có**

### Giai đoạn 5: Hoàn thiện & Báo cáo
- [ ] Middleware xử lý ngoại lệ toàn cục (trả JSON lỗi chuẩn) + `try-catch-finally` — **chưa có**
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
- **2026-12-02:** Tạo `Docs/Task/Tai.md` (~58%: nền tảng DB/EF + auth + đặt/duyệt lịch + thông báo + middleware lỗi + ML.NET) và `Docs/Task/Khoa.md` (~42%: API danh mục/thống kê + toàn bộ MVC nối API thật + báo cáo/slide), chia theo cụm độc lập trên 2 nhánh `feat/tai-*` / `feat/khoa-*`.
- **2026-12-02:** Rà soát toàn repo: Solution `SpaceBook.sln` có đúng 2 project `.NET 6` (`SpaceBook.API`, `SpaceBook.Web`); API nguyên template (`WeatherForecastController`, chưa EF/JWT/Repository/DTO/connection string); MVC đã cấu hình Session + HttpClient nhưng toàn bộ 12 Controllers chỉ `return View()` (riêng `AuthController` login giả `demo-token`); Views giao diện cơ bản hoàn chỉnh (Dashboard/Rooms/Requests/Calendar/Analytics/MyBookings/Entities/Search/Profile/Settings) với dữ liệu cứng; chưa có file SQL, Models, AppDbContext, JWT, Chart.js/FullCalendar thật. Cập nhật checklist phản ánh đúng hiện trạng, chuyển giai đoạn hiện tại sang Giai đoạn 3 (UI tĩnh).
- **2026-12-01:** Khởi tạo `PROGRESS.md`, `CLAUDE.md`, `.claude/skills/room-booking-dev/SKILL.md` và cập nhật `Function_Tech_LTW.txt` với lưu ý chức năng chỉ là đề xuất ban đầu.

---

## Ghi chú kỹ thuật / Lỗi cần lưu ý
- `Function_Tech_LTW.txt` nằm ở `Docs/Function_Tech_LTW.txt`, không nằm ở root — đọc đúng đường dẫn này.
- `SpaceBook.Web/Program.cs` đã đúng thứ tự `UseSession()` trước `MapControllerRoute`, route mặc định `{controller=Auth}/{action=Login}`.
- `AuthController` hiện bỏ `IHttpClientFactory`, login giả lập theo `role` → khi làm JWT thật phải viết lại hoàn toàn action này.
- API `appsettings.json` chưa có connection string / JWT key — chưa làm bước 5 của Phần 5 trong đặc tả.
- Toàn bộ gói EF Core 6.0.x / JwtBearer / BCrypt / ML.NET đều chưa cài — tuyệt đối cài bản `6.0.x`, không lấy 7.x/8.x.
