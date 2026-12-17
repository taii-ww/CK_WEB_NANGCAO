# PHÂN CÔNG CÔNG VIỆC — KHOA

**Nhánh:** `feat/khoa-...`

**Phạm vi:** Cụm xét duyệt yêu cầu và thông báo; thống kê, dự báo và cài đặt hệ thống; kiểm thử tích hợp, báo cáo và slide. Mỗi cụm gồm API, MVC, giao diện và test tương ứng.

## Thống nhất trước khi làm song song
- Chức năng ưu tiên đối chiếu từ view và tương tác hiện có, không coi các nút toast/dữ liệu giả là nghiệp vụ đã hoàn thành. Dùng đặc tả để bổ sung yêu cầu nền tảng và AI.
- Tài phụ trách schema, scaffold, cấu hình API/MVC, auth, layout và cụm phòng/đặt lịch; Khoa chủ động làm controller/DTO/view riêng, thống nhất hợp đồng API và trạng thái lịch trước. Trong lúc chờ có thể dùng mock cục bộ; tích hợp lại sau khi Tài bàn giao nhánh nền tảng. Hạn chế sửa đồng thời `Program.cs`, schema, `AppDbContext`, layout và CSS chung.
- Thống nhất quyền thật và ánh xạ `admin/manager/user` đang có trên giao diện với role JWT; không tin vai trò hoặc mã người dùng do client gửi. API lấy mã người dùng từ claim, MVC gọi API qua HttpClient và giữ JWT trong Session.
- Chốt định dạng lỗi, dữ liệu phân trang, danh sách trạng thái và hợp đồng phòng/lịch/thông báo; những bổ sung như xuất file, cài đặt hoặc dữ liệu dự báo cần thống nhất nội dung và schema với Tài. Các thay đổi thiết kế được ghi vào tài liệu thay vì tự giả định đã có sẵn.

## TASK-01 — Danh sách và chi tiết xét duyệt
- [x] API danh sách yêu cầu và chi tiết theo ID: quyền truy cập đúng vai trò (`Admin,Manager`); hỗ trợ tab tất cả/chờ/đã duyệt/từ chối/hủy, tìm mã/người/phòng, lọc tòa nhà/trạng thái, phân trang và số lượng `PendingCount` đúng dữ liệu.
- [x] `Requests/Index`: nối các tab, tìm kiếm, bộ lọc tòa nhà/trạng thái, phân trang và link chi tiết mang đúng ID (nút xuất dữ liệu chưa triển khai ở bước này).
- [x] `Requests/Detail`: thông tin người đặt, phòng, thời gian, mục đích, lịch phòng trong ngày/kiểm tra trùng lịch và timeline theo dữ liệu thực; duyệt/từ chối qua modal, xác nhận thao tác, bắt buộc và gửi lý do từ chối, hiển thị lý do từ chối.
- [x] API duyệt/từ chối có phân quyền (`Admin,Manager`), kiểm tra trạng thái hợp lệ (`ChoDuyet`, chặn thao tác lặp), kiểm tra trùng lịch `DaDuyet` trong transaction; thay đổi trạng thái, ghi `tbLICHSUDUYET` và tạo `tbTHONGBAO` cho người đặt.
- **Hoàn thành khi:** từ danh sách lọc được yêu cầu, mở đúng chi tiết, duyệt/từ chối thật; thiếu lý do bị chặn, thao tác lặp hoặc không đủ quyền được xử lý, lịch sử và thông báo phản ánh đúng kết quả.

## TASK-02 — Lịch sử xét duyệt và thông báo
- [x] API lịch sử xét duyệt (`GET /api/requests/history`) có tìm mã/người xử lý, lọc hành động/ngày, phân trang; `Requests/History` nối các điều khiển này và mở đúng yêu cầu theo ID (`/Requests/Detail/{MaLich}`).
- [x] API lấy thông báo của người đang đăng nhập (`GET /api/notifications`, `GET /api/notifications/unread-count`) và đánh dấu đã đọc (`POST /api/notifications/{id}/read`), kiểm tra quyền sở hữu (`403 Forbidden`); UI chuông trong `_Layout.cshtml` + `site.js` thay số `12` và nội dung mẫu bằng dữ liệu thật qua MVC proxy `NotificationsController`, nhấn thông báo đánh dấu đã đọc và mở đúng trang yêu cầu/lịch đặt.
- [x] Duyệt/từ chối từ TASK-01 tạo thông báo đúng người đặt; chỉ trả thông tin người dùng được phép xem.
- **Hoàn thành khi:** sau khi duyệt/từ chối, lịch sử và thông báo xuất hiện đúng người; lọc, xuất, phân trang và đánh dấu đã đọc hoạt động, tài khoản khác không đọc/sửa thông báo của chủ sở hữu.

## TASK-03 — Dashboard và báo cáo thống kê
- [x] API thống kê theo quyền: KPI (`TotalRooms`, `TotalBookings`, `PendingRequests`, `ApprovedBookings`, `UtilizationRatePercent`), yêu cầu gần đây, số lượt đặt theo tuần/tháng, tỷ lệ sử dụng/top phòng; bộ lọc `fromDate`, `toDate`, `maToa`, `groupBy`; không tính lịch `Huy`, định nghĩa rõ công thức tỷ lệ sử dụng phòng.
- [x] `Dashboard/Index`: thay ngày/KPI/bảng/biểu đồ Chart.js mẫu bằng dữ liệu API thật; chọn tuần (`Tuần này`/`Tuần trước`) cập nhật dữ liệu, sửa check role `isAdmin`/`isManager`/`isUser`, liên kết điều hướng đúng nội dung/quyền và ID.
- [x] `Analytics/Index`: áp dụng khoảng từ–đến/tòa nhà/theo tuần-tháng cho KPI, biểu đồ, top phòng; hiển thị công thức tỷ lệ sử dụng và trạng thái trống khi không có dữ liệu (giữ phần AI ở trạng thái chưa có mô hình chờ TASK-04; nút xuất file chưa triển khai).
- **Hoàn thành khi:** đối chiếu số liệu với dữ liệu DB cho các bộ lọc và trường hợp rỗng; đổi khoảng thời gian làm thay đổi kết quả, xuất được file, không còn biểu đồ/KPI hard-code.

## TASK-04 — Dự báo AI từ giao diện báo cáo
- [x] Xác nhận dùng ML.NET `FastTreeBinaryTrainer` (phân biệt rõ với C4.5 trong `Docs/TASK-04-ML-Design.md`); chuẩn bị dữ liệu mô phỏng có kiểm soát 20 tuần (`Random(42)`, không ghi vào DB thật, chống Data Leakage) trong `Docs/TASK-04A-data-analysis.md` và `SimulatedBookingDataGenerator.cs`.
- [x] API Admin huấn luyện (`POST /api/ai/train`), lưu mô hình `.zip` & `model-metrics.json` và dự báo tuần tới (`GET /api/ai/forecast`) bằng ML.NET `FastTree`; đo Accuracy/Precision/Recall/F1/AUC trên tập Test.
- [x] `Analytics/Index`: tích hợp khu vực AI chỉ dành cho `Admin` (nút huấn luyện lại, hiển thị trạng thái/lỗi/chưa có mô hình, metrics đánh giá, biểu đồ Chart.js dự báo theo ngày, bảng dự báo tuần tới kèm bộ lọc tòa nhà/ngày/mức độ kín). Liên kết sidebar đã trỏ về `Analytics/Index` từ Đợt 1A.
- **Hoàn thành khi:** Admin huấn luyện và xem được dự báo từ dữ liệu thật/mẫu được ghi rõ; có kết quả đánh giá, xử lý chưa đủ dữ liệu/chưa có mô hình và từ chối người không có quyền.

## TASK-05 — Cài đặt hệ thống
- [x] Thống nhất từ schema `tbCAIDAT` (5 cột: `SoNgayDatTruocToiDa`, `SoGioHuyTruoc`, `GioMoCua`, `GioDongCua`, `GuiThongBaoDuyet`); chỉ `Admin` được xem/sửa. Quy tắc `SoNgayDatTruocToiDa`, `GioMoCua`, `GioDongCua` đã áp dụng vào `POST /api/lichdat` và `AnalyticsController`; `GuiThongBaoDuyet` đã áp dụng trong `RequestsController`. *(Riêng `SoGioHuyTruoc` cần phối hợp Tài áp dụng khi triển khai/khôi phục endpoint hủy lịch ở TASK-05).*
- [x] Xây dựng API `GET`/`PUT /api/settings` (`SettingsController.cs`, `CaiDatDTOs.cs`), validation và phân quyền `Admin`; form MVC `SettingsController` + `Settings/Index.cshtml` tải/lưu thật qua `IHttpClientFactory`, hiển thị thông báo kết quả.
- **Hoàn thành khi:** lưu rồi tải lại vẫn còn cấu hình, đầu vào không hợp lệ bị từ chối và các quy tắc được thống nhất có hiệu lực trong luồng tương ứng.

## TASK-06 — Kiểm thử, báo cáo và bảo vệ
- [x] Viết Postman collection (`Docs/SpaceBook-Khoa-API.postman_collection.json`) và chạy kiểm thử tích hợp cho xét duyệt, lịch sử, thông báo, thống kê, AI và cài đặt (`Docs/TEST-REPORT.md`); kiểm tra `200/201/400/401/403/404/409`, quyền sở hữu và trường hợp API tắt.
- [x] Chạy kiểm thử luồng tích hợp E2E trên DB `dbQUANLYPHONG`: đăng nhập → tìm/đặt → duyệt → lịch sử/thông báo → thống kê/dự báo/cài đặt (còn ghi nhận bước `MyBookings`/`Calendar` chờ hoàn thiện ở TASK-05 của Tài).
- [ ] Chủ trì báo cáo và slide: tên đề tài, use case tổng quát/phân rã theo UI đã hoàn thiện, ERD thực tế, API/MVC, kiểm thử, AI và Accuracy, ghi rõ dữ liệu mẫu; chuẩn bị tài khoản và kịch bản bảo vệ cùng Tài.
- **Hoàn thành khi:** có kết quả test ghi rõ đạt/chưa đạt, demo tích hợp chạy được, báo cáo/slide khớp sản phẩm và các giới hạn còn lại được nêu rõ.
