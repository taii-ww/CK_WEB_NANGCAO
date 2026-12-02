# PHÂN CÔNG CÔNG VIỆC — TÀI

**Nhánh:** `feat/tai-...`

**Phạm vi:** Nền tảng dùng chung; xác thực và hồ sơ; quản lý phòng và danh mục; tìm kiếm, đặt phòng, lịch cá nhân và lịch sử dụng; kiểm thử các cụm phụ trách. Tài nhận phần việc nhiều hơn và tự làm cả API lẫn MVC trong các cụm trên.

## Thống nhất trước khi làm song song
- Lấy các trang `SpaceBook.Web/Views` hiện có làm nguồn chính cho chức năng. Các nút/form có sẵn nhưng đang dùng dữ liệu mẫu hoặc toast là **đầu việc chưa hoàn thành**, không mặc nhiên coi đã chạy thật.
- Tài phụ trách khung chung: schema, scaffold, đăng ký DI/JWT, cấu hình session/HttpClient và layout. Khoa làm controller, DTO, view riêng của cụm mình; thống nhất hợp đồng endpoint/DTO trước, có thể làm với dữ liệu giả cục bộ trong lúc chờ nền tảng. Tài cung cấp nhánh nền tảng sớm để cả hai đồng bộ; hẹn tích hợp định kỳ, tránh cùng sửa `Program.cs`, `AppDbContext`, `site.css`, layout và schema.
- Thống nhất role và quyền thực tế, bao gồm ánh xạ `admin/manager/user` đang hiện trên UI sang các quyền API; không dùng menu hay role do client gửi làm căn cứ phân quyền. API lấy mã người dùng từ claim JWT; MVC gọi API qua `IHttpClientFactory`, JWT giữ trong Session phía server.
- Xác định mã trạng thái, DTO, cách phân trang/lọc và JSON lỗi khi triển khai; không đưa bí mật JWT hay mật khẩu thật vào Git. Schema 10 bảng hiện tại đã bao gồm tòa nhà, loại phòng, điện thoại và cài đặt; thay đổi sau này cần cập nhật script và tài liệu.
- Cả hai test trên nhánh riêng và bàn giao contract; các chức năng chạm cùng dữ liệu lịch, phòng hoặc thông báo cần phối hợp tích hợp. Không tự ý coi các quy tắc chưa rõ trên UI là quyết định nghiệp vụ đã chốt.

## TASK-01 — Nền tảng CSDL và API
- [x] Thiết kế ERD và script SQL Server `dbQUANLYPHONG`: bảng theo đặc tả, bổ sung thực thể và cột theo danh mục tòa nhà, loại phòng, tài khoản, thiết bị, cài đặt và các form hiện có. Thiết kế và script nằm trong `Docs/TASK-01-*`.
- [x] Tạo khóa, quan hệ, index kiểm tra trùng lịch, ràng buộc thời gian; dữ liệu mẫu phòng, thiết bị, lịch và tài khoản theo vai trò, mật khẩu băm; ghi cách tạo CSDL và chạy seed.
- [x] Cài các gói EF Core 6 cần cho nền tảng; scaffold Models/`AppDbContext`, cấu hình kết nối không lộ bí mật, repository async, DI, Swagger và xử lý lỗi JSON toàn cục.
- [x] Ghi schema, hướng dẫn chạy trong `Docs/TASK-01-schema.md` và đồng bộ thay đổi CSDL vào đặc tả; không yêu cầu bước bàn giao riêng. Hợp đồng endpoint nghiệp vụ được xác định khi triển khai các task tương ứng.
- **Hoàn thành khi:** tạo CSDL và seed từ đầu thành công, build/API Swagger chạy và đọc được dữ liệu thật.

## TASK-02 — Đăng nhập, phân quyền và hồ sơ cá nhân
- [ ] API đăng nhập, đăng ký, đổi mật khẩu; BCrypt, JWT Bearer, DTO/validation, kiểm tra tài khoản khóa, xác thực và phân quyền phía server. Chốt xử lý quên mật khẩu từ liên kết trên UI trước khi triển khai; không giả lập thành công.
- [ ] `Auth/Login`: xử lý email, mật khẩu, ghi nhớ theo cơ chế an toàn đã thống nhất, đăng ký và quên mật khẩu; thay `demo-token`, bỏ lựa chọn/chuyển role giả không an toàn, lưu JWT trong Session và đăng xuất xóa Session.
- [ ] `Profile/Index`: đọc và lưu tên, email, điện thoại; mã người dùng chỉ đọc; gắn chức năng đổi mật khẩu. Cập nhật thông tin hiển thị sau khi lưu.
- [ ] `_Layout` và `Dashboard`: menu theo quyền thật, chặn truy cập không đủ quyền tại MVC và API; sửa điều hướng theo vai trò, liên kết quản lý danh mục có đúng `type`; phối hợp Khoa với chuông thông báo và liên kết dự báo.
- **Hoàn thành khi:** đăng nhập đúng/sai, tài khoản khóa, đăng xuất, sửa hồ sơ và đổi mật khẩu được kiểm thử; truy cập trực tiếp URL admin bằng tài khoản thường bị từ chối, token không lộ trong trình duyệt.

## TASK-03 — Quản lý phòng và danh mục
- [ ] API + DTO + phân quyền quản lý phòng, thiết bị, tòa nhà, loại phòng và gán thiết bị; hỗ trợ thông tin/trạng thái được giao diện thể hiện, validation, tìm kiếm và phân trang. Tài khoản: API quản trị và CRUD/đổi trạng thái/phân quyền theo thao tác trên danh mục, không trả mật khẩu băm.
- [ ] `Rooms/Index`: KPI thực, tìm kiếm mã/tên, lọc tòa nhà/trạng thái; thêm, xem đúng ID, sửa, xóa có xác nhận và phản hồi lỗi; xử lý phòng có lịch liên quan theo quy tắc đã thống nhất.
- [ ] `Entities/Index`: bốn tab tài khoản/tòa nhà/loại phòng/thiết bị, tìm kiếm và lọc; modal thêm/sửa hiển thị đúng dữ liệu từng loại, lưu thật; xóa có xác nhận, thông báo lỗi và cập nhật danh sách. Sửa các liên kết menu trỏ đúng tab.
- **Hoàn thành khi:** CRUD từng danh mục và phòng chạy từ giao diện tới DB, filter và chi tiết đúng bản ghi, người không có quyền bị từ chối; test API có dữ liệu hợp lệ, sai và bản ghi không tồn tại.

## TASK-04 — Tìm phòng, xem chi tiết và đặt phòng
- [ ] `Search/Index`: tìm theo ngày, giờ bắt đầu/kết thúc, số người, tòa nhà, loại phòng và các thiết bị; sắp xếp phù hợp/sức chứa, hiển thị đúng số kết quả, trạng thái trống và lỗi.
- [ ] API danh sách/chi tiết phòng và khả dụng theo các điều kiện trên; `Rooms/Detail` nhận đúng ID, hiển thị thông tin, thiết bị, lịch theo ngày được chọn, giữ ngữ cảnh quay lại và truyền phòng/tiêu chí sang form đặt.
- [ ] `Booking/Index`: form ngày, giờ, số người, mục đích, ghi chú; cập nhật tóm tắt theo dữ liệu nhập, validate và gửi thật, phản hồi thành công hoặc lỗi; điều hướng đến lịch/yêu cầu phù hợp với vai trò.
- [ ] API tạo lịch lấy người đặt từ JWT; chặn quá khứ, bắt đầu >= kết thúc, phòng bảo trì; kiểm tra giao khoảng `batDauMoi < ketThucCu && ketThucMoi > batDauCu` đối với `ChoDuyet`/`DaDuyet`, trả `409` khi trùng. Phối hợp Khoa thống nhất trạng thái và contract lịch.
- **Hoàn thành khi:** tìm → xem đúng phòng → đặt → xem được yêu cầu thật; lọc/khả dụng đúng, validation và trùng lịch có test, kể cả hai khoảng chạm biên; không thể tạo hai lịch trùng bằng yêu cầu đồng thời.

## TASK-05 — Lịch cá nhân và lịch sử dụng phòng
- [ ] `MyBookings/Index` và `History`: dữ liệu theo đúng người dùng, tab trạng thái, tìm mã/tên phòng, lọc tòa/trạng thái, phân trang và xem chi tiết đúng ID; bổ sung hủy lịch trước giờ theo nghiệp vụ, xác nhận và báo lỗi.
- [ ] `Calendar/Index`: thay bốn sự kiện mẫu FullCalendar bằng dữ liệu từ action MVC gọi API, lọc tòa; kiểm tra nút trước/sau/hôm nay, ngày/tuần/tháng, tiêu đề và chi tiết sự kiện; không để JS gọi API trực tiếp.
- [ ] Đảm bảo API lịch chỉ trả dữ liệu phù hợp quyền; người dùng chỉ xem/hủy lịch cá nhân của mình. Phối hợp Khoa nối chi tiết yêu cầu, trạng thái duyệt/hủy và thông báo.
- **Hoàn thành khi:** danh sách và lịch phản ánh dữ liệu thật sau đặt/duyệt/hủy; lọc và điều hướng hoạt động, người khác không hủy được lịch của chủ sở hữu.

## TASK-06 — Kiểm thử và bàn giao cụm Tài
- [ ] Viết/chạy test và Postman collection cho auth, hồ sơ, tài khoản, phòng/danh mục, tìm phòng, đặt/hủy và lịch; gồm kiểm tra quyền, `400/401/403/404/409`, trùng lịch, các mốc thời gian và cạnh tranh đặt phòng.
- [ ] Ghi hướng dẫn setup DB, cấu hình local, seed, Swagger và tài khoản demo; bàn giao contract cùng bằng chứng/test cho Khoa làm báo cáo.
- [ ] Cùng Khoa chạy lại luồng tích hợp sau merge; sửa lỗi thuộc cụm Tài và cập nhật `PROGRESS.md`.
- **Hoàn thành khi:** collection/test của cụm chạy đạt trên DB seed mới, các luồng UI thực tế đi được và kết quả lỗi còn tồn tại được ghi rõ.
