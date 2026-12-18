# REVIEW DỰ ÁN SPACEBOOK

- **Ngày rà soát:** 2026-12-18
- **Branch/commit rà soát:** `main`, `9d525eb` (`git status` còn `D Full_Source_Code.md`; không có thay đổi mã nguồn chưa commit).
- **Build:** `dotnet build SpaceBook.sln -c Release` — **0 Error, 0 Warning**.
- **Phạm vi thực tế:** đã đọc code API/MVC, tài liệu task, tiến độ, schema, ML và báo cáo kiểm thử. Chưa chạy lại API/E2E trên SQL Server trong phiên này; kết quả chạy thực tế được ghi nhận theo build và bằng chứng kiểm thử đã có trong repo. Không sửa code, tài liệu hay CSDL; chỉ tạo file này.

## 1. KẾT LUẬN TỔNG QUAN

Dự án đã có nền tảng .NET 6, JWT/BCrypt, EF Core, đặt phòng, duyệt lịch, thông báo, thống kê, ML.NET và giao diện MVC gọi API thật. Luồng đặt phòng và duyệt lịch có triển khai transaction Serializable, kiểm tra trùng lịch và trả lỗi nghiệp vụ. Tuy nhiên, cụm lịch cá nhân của Tài chưa hoàn tất ở backend: MVC đang gọi bốn route không tồn tại trong API, nên người dùng không thể xem lịch cá nhân, chi tiết, hủy lịch hoặc nạp Calendar. Quy tắc `SoGioHuyTruoc` cũng chưa có nơi áp dụng. Các tiêu chí bắt buộc về xuất file và báo cáo/slide chưa hoàn thành dù một số checklist cấp task đã được tick. Tiến độ chứa nhiều nội dung lịch sử mâu thuẫn với code hiện tại, làm tài liệu bàn giao không đáng tin cậy. Dự án **chưa nên coi là hoàn tất để nộp** cho đến khi xử lý các hạng mục bắt buộc trên.

| Mức độ | Số vấn đề |
|---|---:|
| Nghiêm trọng | 0 |
| Cao | 4 |
| Trung bình | 4 |
| Thấp | 4 |

### PHẢI SỬA TRƯỚC KHI NỘP

1. Bổ sung và kiểm thử các API `mine`, `mine/{id}`, `cancel`, `calendar` trong `LichDatController`.
2. Trong endpoint hủy, lấy người dùng từ JWT claim, kiểm tra sở hữu, trạng thái hợp lệ và áp dụng `tbCAIDAT.SoGioHuyTruoc`; ghi trạng thái/lịch sử/thông báo theo thiết kế.
3. Chạy lại luồng MyBookings và Calendar sau khi API có thật, gồm kiểm tra tài khoản khác không xem/hủy được lịch.
4. Triển khai xuất Excel/CSV cho Requests, Requests/History và Analytics, hoặc điều chỉnh rõ phạm vi/tiêu chí nghiệm thu.
5. Hoàn thiện báo cáo, slide, kịch bản demo và tài liệu tài khoản/setup bàn giao.
6. Đồng bộ `PROGRESS.md` với code và các file phân công; loại bỏ các ghi chú lịch sử đang bị trình bày như trạng thái hiện tại.

## 2. ĐỐI CHIẾU TASK VỚI CODE

### Cụm Tài

| Task | Hạng mục | Kết luận | Bằng chứng | Ghi chú |
|---|---|---|---|---|
| TASK-01 | ERD/schema, seed, EF/repository, Swagger | ĐẠT MỘT PHẦN | `Docs/Task/Tai.md:15-19`; `Docs/TASK-01-schema.md:5-27` | Có schema/tài liệu và build; chưa chạy lại DB từ đầu trong phiên này. |
| TASK-02 | Auth, đăng ký, BCrypt/JWT, hồ sơ, đổi mật khẩu, khóa tài khoản | ĐẠT | `SpaceBook.API/Controllers/AuthController.cs:27-74,76-139`; `SpaceBook.API/Controllers/UsersController.cs:12-135` | Đăng ký mặc định `SV`, mã người dùng lấy từ claim ở các API cần user. |
| TASK-03 | CRUD phòng/danh mục/tài khoản | ĐẠT | `SpaceBook.API/Controllers/RoomsController.cs:19-68,270-368`; `CatalogController.cs`; `UsersController.cs` | API và MVC tồn tại, build đạt. |
| TASK-04 | Tìm phòng, chi tiết, đặt phòng, chống trùng | ĐẠT | `SpaceBook.API/Controllers/RoomsController.cs:71-268`; `LichDatController.cs:24-131`; `BookingController.cs:88-151` | Có kiểm tra biên thời gian, phòng bảo trì, sức chứa, `409`, Serializable/retry. |
| TASK-05 | MyBookings, History, Calendar, hủy và quyền sở hữu | **KHÔNG ĐẠT** | `SpaceBook.Web/Controllers/MyBookingsController.cs:28-40,68-90`; `CalendarController.cs:29-59`; `SpaceBook.API/Controllers/LichDatController.cs:24-133` | MVC gọi `api/lichdat/mine`, `mine/{id}`, `{id}/cancel`, `calendar`, nhưng API hiện chỉ có `POST /api/lichdat`. Calendar không còn event mẫu, nhưng proxy gọi route không tồn tại. |
| TASK-06 | Test/Postman/bàn giao cụm Tài | **KHÔNG ĐẠT** | `Docs/Task/Tai.md:47-51`; `Docs/TEST-REPORT.md:59-62` | Chỉ thấy collection/report của Khoa; không có bằng chứng collection/test bàn giao đầy đủ cho auth, profile, users, rooms, booking, cancel, calendar của Tài. |

**Tỷ lệ thực tế ước tính của Tài:** TASK-01 đạt một phần, TASK-02–04 đạt, TASK-05–06 không đạt; khoảng **3/6 task đạt đầy đủ**, chưa tính các điều kiện môi trường chưa chạy lại.

### Cụm Khoa

| Task | Hạng mục | Kết luận | Bằng chứng | Ghi chú |
|---|---|---|---|---|
| TASK-01 | Danh sách/chi tiết, duyệt/từ chối, transaction, lịch sử/thông báo liên quan | ĐẠT | `SpaceBook.API/Controllers/RequestsController.cs:23-407`; `Docs/TEST-REPORT.md:10-23` | Có role, lọc, trạng thái, lý do từ chối, lịch sử và thông báo. |
| TASK-02 | Lịch sử xét duyệt, thông báo, sở hữu | ĐẠT MỘT PHẦN | `NotificationsController.cs:28-101`; `Docs/Task/Khoa.md:20-24` | API/UI và kiểm tra sở hữu có; tiêu chí “xuất” chưa được triển khai. |
| TASK-03 | Dashboard/Analytics, bộ lọc, tỷ lệ sử dụng, xuất file | ĐẠT MỘT PHẦN | `AnalyticsController.cs:133-269`; `Docs/Task/Khoa.md:26-30`; `Docs/TEST-REPORT.md:61` | Thống kê thực và bộ lọc có; xuất Excel/CSV chưa có, nên tiêu chí “Hoàn thành khi” chưa đạt đủ. |
| TASK-04 | FastTree, dữ liệu mô phỏng, train/test, metrics, UI Admin | ĐẠT | `SimulatedBookingDataGenerator.cs:11-106`; `RoomForecastService.cs:48-123`; `AiController.cs:10-110`; `Docs/TEST-REPORT.md:26-36` | Có Seed 42, chia tuần, không ghi DB, model/metrics và xử lý model hỏng. |
| TASK-05 | 5 cấu hình, API/UI Admin, áp dụng nghiệp vụ | ĐẠT MỘT PHẦN | `SettingsController.cs:11-87`; `LichDatController.cs:40-53`; `RequestsController.cs:334-345,391-402`; `Docs/Task/Khoa.md:38-41` | 4 trường có điểm áp dụng; `SoGioHuyTruoc` chỉ có DTO/schema/UI, chưa thể áp dụng vì endpoint hủy chưa tồn tại. |
| TASK-06 | Postman/E2E và báo cáo/slide/demo | ĐẠT MỘT PHẦN | `Docs/SpaceBook-Khoa-API.postman_collection.json`; `Docs/TEST-REPORT.md:1-63`; `Docs/Task/Khoa.md:43-47` | Test/report Khoa có; báo cáo hoàn chỉnh, slide, tài khoản/kịch bản demo chưa có. Chỉ có template `Docs/MAUBAOCAO_LAPTRINHWEBNANGCAO.doc`. |

**Tỷ lệ thực tế ước tính của Khoa:** TASK-01 và TASK-04 đạt; TASK-02, TASK-03, TASK-05 và TASK-06 đạt một phần do thiếu xuất file, phụ thuộc TASK-05 Tài và thiếu báo cáo/slide; khoảng **2/6 task đạt đầy đủ**.

## 3. TÍNH CHÍNH XÁC CỦA PROGRESS.md VÀ CÁC FILE PHÂN CÔNG

Các mâu thuẫn/lỗi thời đã xác minh:

| Vị trí | Hiện trạng trong tài liệu | Đối chiếu code/thực tế | Đề xuất |
|---|---|---|---|
| `PROGRESS.md:4-7` | Đợt 1B đang thực hiện, bước tiếp theo TASK-04 | Nhật ký `:66-72` đã ghi TASK-04, TASK-05 và QA hoàn thành | Sửa header sang trạng thái hoàn thiện hiện tại; ghi rõ còn TASK-05 Tài, export, báo cáo/slide. |
| `PROGRESS.md:20` | Swagger chỉ có WeatherForecast, chưa có nghiệp vụ | Có nhiều controller nghiệp vụ; nhật ký `:66-81` cũng ghi đã triển khai | Bỏ mô tả template cũ hoặc chuyển vào lịch sử. |
| `PROGRESS.md:24-26` | Chưa có unlock và đặt phòng/API chưa hoàn chỉnh | `UsersController.cs:114-135` có unlock; `LichDatController.cs:24-131` có đặt phòng | Cập nhật checklist theo code hiện tại. |
| `PROGRESS.md:36-38` | Form đặt chưa gửi thật, Calendar mẫu, thông báo/lịch cá nhân chưa nối | Booking gửi API tại `BookingController.cs:88-151`; Calendar/Notifications có proxy, nhưng bốn API lịch cá nhân còn thiếu | Tách rõ phần đã nối proxy và defect route backend; bỏ câu “toàn bộ dùng mẫu”. |
| `PROGRESS.md:40` | Settings xong nhưng còn nợ export | Export vẫn chưa có theo `Docs/TEST-REPORT.md:61` | Giữ ghi chú nợ export và đánh dấu TASK-02/03 Khoa chưa đủ tiêu chí. |
| `PROGRESS.md:51-55` | Middleware/report/demo được mô tả như chưa làm | Middleware có; test report có; báo cáo/slide và demo handoff vẫn thiếu | Tách trạng thái đã làm khỏi việc còn thiếu. |
| `PROGRESS.md:61` | DTO chính “chưa tạo file nào” | Có `BookingDTOs.cs`, `RequestDTOs.cs`, `CaiDatDTOs.cs`, `AiDTOs.cs` và nhiều DTO đang dùng | Sửa hoặc xóa dòng stale. |
| `PROGRESS.md:66-72` | Nhật ký ghi bốn endpoint TASK-05 cần khôi phục | Current `LichDatController.cs:133` kết thúc sau POST, route chưa tồn tại | Ghi defect là chưa khôi phục, không ghi như việc đã hoàn tất. |
| `PROGRESS.md:97-100` | Auth giả, JWT/BCrypt/ML chưa thêm | `AuthController.cs`, JWT trong `Program.cs`, BCrypt và ML hiện có | Đưa toàn bộ đoạn vào lịch sử hoặc xóa khỏi mục ghi chú hiện tại. |
| `PROGRESS.md:36-37` | “Lịch sử dụng & đặt phòng” bị lặp | Hai dòng giống nhau | Xóa một dòng, giữ một mục có phạm vi rõ. |
| `Docs/Task/Khoa.md:15,24,29-30` | Task được tick nhưng ghi nút xuất chưa triển khai / tiêu chí yêu cầu xuất | Không có action/controller export; `TEST-REPORT.md:61` xác nhận thiếu | Bỏ tick phần export hoặc sửa tiêu chí/phạm vi trước khi nghiệm thu. |
| `Docs/Task/Khoa.md:39` | TASK-05 tick dù ghi `SoGioHuyTruoc` còn nợ | Không có endpoint hủy để áp dụng trường này | Để “đạt một phần” cho đến khi có endpoint hủy và test. |
| `Docs/Task/Khoa.md:46` và `Tai.md:48-50` | Báo cáo/slide và bàn giao Tài còn unchecked | Không có report hoàn chỉnh, slide, test collection Tài | Giữ unchecked; chỉ tick sau khi bàn giao và chạy test thực tế. |

## 4. VẤN ĐỀ NGHIÊM TRỌNG & CAO

### [C-01] API lịch cá nhân, calendar và hủy lịch không tồn tại — Cao — Chung/Tài
- **Vị trí:** `SpaceBook.API/Controllers/LichDatController.cs:24-133`; các caller tại `SpaceBook.Web/Controllers/MyBookingsController.cs:28-40,68-90` và `CalendarController.cs:29-59`.
- **Mô tả & bằng chứng:** `LichDatController` chỉ khai báo `[HttpPost]` ở dòng 24 và kết thúc ở dòng 133. MVC gọi `GET api/lichdat/mine`, `GET api/lichdat/mine/{id}`, `PUT api/lichdat/{id}/cancel` và `GET api/lichdat/calendar`, nhưng không có action tương ứng.
- **Kịch bản gây lỗi / tác động:** Sau khi đăng nhập, MyBookings nhận 404 hoặc lỗi dịch vụ; Detail/Cancel không thực hiện được; Calendar proxy nhận 404 và không hiển thị lịch. Đây là hỏng toàn bộ chức năng TASK-05 sau luồng đặt phòng.
- **Cách sửa đề xuất:** Thêm route với `MaND` lấy từ `ClaimTypes.NameIdentifier`; trả dữ liệu chỉ của chủ sở hữu; kiểm tra ID và trạng thái; thêm query calendar theo khoảng thời gian/tòa; viết test 200/401/403/404/409.
- **Trạng thái:** ĐÃ XÁC MINH.

### [C-02] Không thể hủy lịch và chưa áp dụng `SoGioHuyTruoc` — Cao — Chung/Tài/Khoa
- **Vị trí:** `SpaceBook.API/Models/TbCaidat.cs:10`; `SpaceBook.API/Controllers/SettingsController.cs:33-87`; `SpaceBook.Web/Controllers/MyBookingsController.cs:84-96`; không có action cancel trong `LichDatController.cs:24-133`.
- **Mô tả & bằng chứng:** `SoGioHuyTruoc` được đọc/ghi trong Settings nhưng không xuất hiện trong bất kỳ luồng nghiệp vụ hủy nào vì endpoint hủy không tồn tại. MVC chỉ gọi route chưa có.
- **Kịch bản gây lỗi / tác động:** Người dùng không thể hủy lịch qua UI/API; đồng thời cài đặt số giờ hủy không có hiệu lực. Không thể xác nhận quyền sở hữu, trạng thái hợp lệ, thông báo hay lịch sử hủy.
- **Cách sửa đề xuất:** Implement cancel trong transaction; kiểm tra claim sở hữu, chỉ cho `ChoDuyet`/`DaDuyet`, so sánh thời gian còn lại với `SoGioHuyTruoc`, cập nhật `Huy`, ghi lịch sử/thông báo theo contract và kiểm thử user khác không hủy được.
- **Trạng thái:** ĐÃ XÁC MINH.

### [C-03] Thiếu chức năng xuất dữ liệu bắt buộc — Cao — Khoa
- **Vị trí:** `Docs/Task/Khoa.md:15,24,29-30`; `Docs/TEST-REPORT.md:59-62`; các controller `SpaceBook.Web/Controllers/RequestsController.cs:42-237` và `AnalyticsController.cs:32-159` không có action export.
- **Mô tả & bằng chứng:** Checklist tiêu chí “Hoàn thành khi” của lịch sử, Requests và Analytics yêu cầu xuất file, nhưng tài liệu kiểm thử xác nhận Excel/CSV chưa triển khai; grep controller chỉ có Index/History/Detail/Approve/Reject và Analytics Index/TrainAi, không có export action.
- **Kịch bản gây lỗi / tác động:** Người dùng không thể bàn giao báo cáo dữ liệu theo yêu cầu task; đánh dấu hoàn thành hiện tại là không đúng với tiêu chí đã nêu.
- **Cách sửa đề xuất:** Chốt định dạng và phạm vi; thêm action MVC/API xuất dữ liệu đã lọc, đặt tên file/content type đúng, hoặc sửa tiêu chí/task và bỏ tick cho đến khi triển khai.
- **Trạng thái:** ĐÃ XÁC MINH.

### [C-04] Calendar gọi sai endpoint tải danh sách tòa — Cao — Tài
- **Vị trí:** `SpaceBook.Web/Controllers/CalendarController.cs:20-25`; API tương ứng tại `SpaceBook.API/Controllers/RoomsController.cs:71-72`.
- **Mô tả & bằng chứng:** Calendar gọi `api/rooms/search-options`, nhưng API chỉ công bố `GET api/rooms/options`. Lỗi được bắt ở `CalendarController.cs:23-25`, khiến danh sách tòa không tải được và bộ lọc Calendar rỗng.
- **Kịch bản gây lỗi / tác động:** Người dùng mở Calendar nhưng không có lựa chọn tòa nhà; đây là lỗi route độc lập với feed sự kiện đang thiếu ở C-01.
- **Cách sửa đề xuất:** Đồng bộ URL thành `api/rooms/options` và kiểm thử HTTP 200 khi mở Calendar.
- **Trạng thái:** ĐÃ XÁC MINH.

## 5. VẤN ĐỀ TRUNG BÌNH

### [M-03] API Settings quảng bá mặc định nhưng booking không áp dụng khi thiếu dòng cấu hình — Trung bình — Khoa
- **Vị trí:** `SpaceBook.API/Controllers/SettingsController.cs:24-37`; `SpaceBook.API/Controllers/LichDatController.cs:40-53`.
- **Mô tả & bằng chứng:** `GET /api/settings` trả DTO mặc định khi `tbCAIDAT` không có dòng `MaCaiDat=1`, nhưng `LichDatController.Create` chỉ áp dụng giới hạn ngày/giờ bên trong `if (caiDat != null)`. Vì vậy cùng trạng thái CSDL, Settings hiển thị chính sách mặc định nhưng đặt phòng không bị ràng buộc bởi chính sách đó.
- **Tác động:** Cấu hình hiển thị và nghiệp vụ có thể lệch nhau trên DB thiếu seed hoặc sau khi dòng cấu hình bị xóa.
- **Cách sửa đề xuất:** Bắt buộc seed/khởi tạo singleton trước khi phục vụ, hoặc dùng cùng giá trị mặc định trong `Create`; thêm test khi `tbCAIDAT` không có dòng.
- **Trạng thái:** ĐÃ XÁC MINH.

### [M-04] Thống kê tỷ lệ sử dụng không cắt lịch theo biên khoảng lọc — Trung bình — Khoa
- **Vị trí:** `SpaceBook.API/Controllers/AnalyticsController.cs:160-186,201-221`.
- **Mô tả & bằng chứng:** Query lọc lịch theo `ThoiGianBatDau` nhưng tổng giờ ở dòng 217 dùng toàn bộ `ThoiGianKetThuc - ThoiGianBatDau`, không cắt theo `fromDate/toDate`. Lịch bắt đầu trong ngày cuối nhưng kết thúc sau biên kỳ sẽ bị tính dư giờ; lịch bắt đầu trước kỳ bị loại hoàn toàn dù có thể giao một phần kỳ.
- **Tác động:** `UtilizationRatePercent` không phản ánh đúng khoảng ngày người dùng chọn, có thể làm sai KPI/báo cáo.
- **Cách sửa đề xuất:** Lọc theo điều kiện giao khoảng và tính `max(start, periodStart)` đến `min(end, periodEnd)` cho từng lịch; kiểm tra thêm khoảng đảo ngày bằng 400.
- **Trạng thái:** ĐÃ XÁC MINH.

### [M-05] Dashboard cho user thường trả cả số lượng tài khoản và tồn kho phòng toàn hệ thống — Trung bình — Khoa
- **Vị trí:** `SpaceBook.API/Controllers/AnalyticsController.cs:29-42,116-130`.
- **Mô tả & bằng chứng:** `GET /api/analytics/dashboard` chỉ yêu cầu `[Authorize]`, rồi tính `totalAccounts`, `totalRooms`, `activeRooms`, `maintenanceRooms` trước khi giới hạn lịch theo claim ở dòng 50-52. Các giá trị này được trả cho cả GV/SV.
- **Tác động:** Người dùng thường có thể gọi trực tiếp API và biết số lượng tài khoản/phòng/bảo trì toàn hệ thống; MVC ẩn card không thay thế phân quyền backend.
- **Cách sửa đề xuất:** Giới hạn dashboard theo role ở API hoặc chỉ trả các trường staff cho Admin/Manager; kiểm thử trực tiếp bằng JWT GV/SV.
- **Trạng thái:** ĐÃ XÁC MINH.

### [M-01] Thiếu báo cáo, slide, kịch bản demo và handoff hoàn chỉnh — Trung bình — Khoa/Chung
- **Vị trí:** `Docs/Task/Khoa.md:43-47`; `Docs/Task/Tai.md:47-51`; `Docs/TEST-REPORT.md:59-62`.
- **Mô tả:** Repo có test report của Khoa, collection của Khoa và template `Docs/MAUBAOCAO_LAPTRINHWEBNANGCAO.doc`, nhưng chưa có báo cáo hoàn chỉnh, slide, script demo, hoặc test/bàn giao riêng của Tài.
- **Tác động:** Không đủ sản phẩm bàn giao/bảo vệ theo yêu cầu ngoài code; cần ghi rõ là chưa hoàn thành thay vì suy ra từ test report Khoa.
- **Cách sửa đề xuất:** Bổ sung report/slide gồm tên đề tài, use case, ERD thực tế, API/MVC, kiểm thử, AI/Accuracy và dữ liệu mẫu; bổ sung tài khoản/kịch bản demo và evidence cụm Tài.
- **Trạng thái:** ĐÃ XÁC MINH.

### [M-02] `PROGRESS.md` trình bày trạng thái lịch sử như trạng thái hiện tại — Trung bình — Chung
- **Vị trí:** `PROGRESS.md:4-7,20,24-26,36-38,51-61,97-100`.
- **Mô tả:** Nhiều dòng nói JWT/BCrypt/ML chưa có, Swagger chỉ có WeatherForecast, Auth giả, DTO chưa tạo, trong khi code hiện tại đã có các thành phần này. Ngược lại, nhật ký ghi khôi phục endpoint TASK-05 nhưng code chưa có.
- **Tác động:** Người nghiệm thu có thể đánh giá sai phạm vi đã hoàn thành và bỏ sót các route lịch cá nhân thực sự chưa có.
- **Cách sửa đề xuất:** Di chuyển ghi chú cũ vào lịch sử, cập nhật checklist/header theo code, và ghi riêng defect C-01/C-02.
- **Trạng thái:** ĐÃ XÁC MINH.

## 6. LỖI LOGIC NGHIỆP VỤ ĐÃ KIỂM TRA

| Hạng mục kiểm tra | Kết quả | Ghi chú |
|---|---|---|
| Chặn bắt đầu >= kết thúc | Đúng | `LichDatController.cs:31-32`. |
| Chặn đặt quá khứ | Đúng | `LichDatController.cs:34-35`. |
| Phòng bảo trì/không hoạt động | Đúng | `LichDatController.cs:64-72`. |
| Vượt sức chứa | Đúng | `LichDatController.cs:71-72`. |
| Trùng khoảng thời gian | Đúng | `LichDatController.cs:74-81`, công thức giao khoảng đúng; chạm biên không trùng. |
| Chống đặt đồng thời | Đúng | Serializable + retry deadlock tại `LichDatController.cs:55-62,118-131`; chưa chạy lại trong phiên này. |
| Duyệt lặp | Đúng | `RequestsController.cs:305-306,373-374`. |
| Trùng khi duyệt | Đúng | `RequestsController.cs:311-319`, kiểm tra `DaDuyet` trong transaction. |
| Ghi lịch sử/thông báo duyệt-từ chối | Đúng | `RequestsController.cs:325-348,382-405`; cùng SaveChanges/transaction. |
| `GuiThongBaoDuyet` | Đúng | `RequestsController.cs:334-345,391-402`. |
| `SoNgayDatTruocToiDa`, giờ mở/đóng | Đúng | `LichDatController.cs:40-53`; chỉ cho cùng ngày, không hỗ trợ qua nửa đêm. |
| `SoGioHuyTruoc` | **Sai/thiếu** | Chưa có endpoint hủy để áp dụng; xem C-02. |
| Quyền thông báo | Đúng | `NotificationsController.cs:22-25,41-54,84-101`, lọc claim và kiểm tra sở hữu. |
| Đăng ký tự chọn Admin | Đúng | `AuthController.cs:58-65` gán mặc định `SV`. |
| Mã người dùng từ client trong đặt lịch | Đúng | `LichDatController.cs:27-29,84-88` lấy claim. |
| JWT/BCrypt/khóa tài khoản | Đúng | `AuthController.cs:30-38,62`; `Program.cs:18-37`. |
| Xuất Excel/CSV | **Sai/thiếu** | Chưa có action/file export theo `TEST-REPORT.md:61`. |
| Tỷ lệ sử dụng và loại lịch Huy | Đúng một phần | `AnalyticsController.cs:172-221` loại Huy và có công thức; chưa có export. |
| Khoảng ngày đảo ngược | Không rõ | Có fallback `periodDays`, nhưng không có validation rõ trả lỗi cho `fromDate > toDate`; chưa chạy API case này. |
| Xử lý API tắt ở MVC | Đúng một phần | Một số controller có fallback; MyBookings/Calendar phụ thuộc route thiếu nên chức năng vẫn hỏng khi API hiện tại. |
| Dữ liệu mẫu FullCalendar | Đúng | View dùng proxy `Calendar/Events` tại `Calendar/Index.cshtml:132-146`, không còn bốn event literal; backend route vẫn thiếu. |
| Múi giờ | Không rõ | Code dùng `DateTime.Now`/`DateTime.Today`; schema ghi giờ địa phương, chưa có test môi trường khác múi giờ. |

## 7. MA TRẬN PHÂN QUYỀN

Ký hiệu: **✓** cho phép theo attribute/code hiện tại, **—** bị chặn/không áp dụng, **P** phụ thuộc proxy MVC hoặc cần kiểm tra runtime.

| Nhóm endpoint | Admin | Manager | GV | SV | Ẩn danh | Bằng chứng |
|---|---:|---:|---:|---:|---:|---|
| `POST /api/auth/login`, `/register` | ✓ | ✓ | ✓ | ✓ | ✓ | `AuthController.cs:27-74` |
| Auth profile/change password | ✓ | ✓ | ✓ | ✓ | — | `AuthController.cs:76-139` |
| Rooms GET/search/options/detail | ✓ | ✓ | ✓ | ✓ | — | `RoomsController.cs:9-12,19-268` |
| Rooms CRUD/gán thiết bị | ✓ | ✓ | — | — | — | `RoomsController.cs:270-368` |
| Catalog toàn bộ | ✓ | ✓ | — | — | — | `CatalogController.cs:11` |
| Users | ✓ | — | — | — | — | `UsersController.cs:12` |
| `POST /api/lichdat` | ✓ | ✓ | ✓ | ✓ | — | `LichDatController.cs:14,24` |
| My bookings/detail/cancel/calendar API | — | — | — | — | — | Route chưa tồn tại trong `LichDatController.cs:24-133`; MVC caller có nhưng không thay thế authorization backend. |
| Requests list/history/detail/approve/reject | ✓ | ✓ | — | — | — | `RequestsController.cs:13,23-407` |
| Notifications của chính user | ✓ | ✓ | ✓ | ✓ | — | `NotificationsController.cs:12,22-101` |
| Dashboard | ✓ | ✓ | ✓ | ✓ | — | `AnalyticsController.cs:29-130`, lọc user thường theo claim. |
| Analytics overview | ✓ | ✓ | — | — | — | `AnalyticsController.cs:133-139` |
| AI train/forecast | ✓ | — | — | — | — | `AiController.cs:10,39,72` |
| Settings | ✓ | — | — | — | — | `SettingsController.cs:11` |
| MVC `/entities`, `/settings`, `/analytics`, `/requests` | ✓ | P | — | — | — | `SpaceBook.Web/Middleware/AuthMiddleware.cs:23-57`; Manager được vào analytics/requests, bị chặn settings/accounts. |

**Điểm lệch đáng chú ý:** MVC proxy có các action MyBookings/Calendar nhưng backend chưa có route tương ứng; đây không phải lỗ hổng bypass vì API endpoint chưa tồn tại, nhưng là lỗi chức năng và cho thấy ma trận quyền của luồng này chưa thể nghiệm thu end-to-end.

## 8. KẾT QUẢ CHẠY THỰC TẾ

| Lệnh/phạm vi | Kết quả |
|---|---|
| `git status`, `git branch -a`, `git log --oneline -30` | Branch `main`; working tree có `D Full_Source_Code.md`; commit hiện tại `9d525eb`; không có file mã nguồn modified. |
| Kiểm tra conflict | Không có marker merge conflict thực sự trong code; chuỗi `====` trong tài liệu/License là nội dung văn bản, không phải marker đầy đủ `<<<<<<<`/`>>>>>>>`. |
| `dotnet build SpaceBook.sln -c Release` | **Thành công, 0 Error, 0 Warning**, thời gian khoảng 7 giây. |
| Chạy SQL Server/API/E2E lại | **Chưa chạy trong phiên này**; không tự suy đoán kết quả. Đã đối chiếu báo cáo có sẵn tại `Docs/TEST-REPORT.md`, trong đó build của ngày 2026-12-18 ghi 0 lỗi và 4 warning EOL net6.0, khác với build hiện tại 0 warning. |
| Newman/Postman | Chưa chạy lại; đã kiểm tra collection/report Khoa tồn tại. Không có collection riêng của Tài được xác minh. |

## 9. VIỆC CÒN THIẾU NGOÀI CODE

- Báo cáo hoàn chỉnh theo yêu cầu; hiện chỉ có template `Docs/MAUBAOCAO_LAPTRINHWEBNANGCAO.doc`.
- Slide thuyết trình.
- Kịch bản demo và tài liệu handoff tài khoản demo/setup cho cả hai cụm.
- Postman/test evidence riêng cho cụm Tài.
- Xuất Excel/CSV cho Requests, History và Analytics.
- Chạy lại tích hợp sau khi khôi phục MyBookings/Calendar/cancel; đặc biệt kiểm tra quyền sở hữu và `SoGioHuyTruoc`.

## 10. PHỤ LỤC — LỖI THẤP / GỢI Ý CẢI THIỆN

- Xóa hoặc đánh dấu rõ `WeatherForecastController` là endpoint mẫu nếu không dùng trong demo.
- Xóa dòng `PROGRESS.md:36-37` bị lặp.
- Cập nhật `Docs/TASK-01-schema.md:21,27,31` vì vẫn ghi “chưa có API đăng nhập/API nghiệp vụ” dù code đã có.
- Xử lý rõ `fromDate > toDate` bằng lỗi 400 hoặc quy ước được ghi trong contract.
- Chuẩn hóa tài liệu kết quả build giữa `TEST-REPORT.md` và kết quả build hiện tại.
