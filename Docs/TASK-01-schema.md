# TASK-01 — Thiết kế CSDL

Schema hiện tại đã được triển khai trên SQL Server local; việc có schema không có nghĩa các chức năng nghiệp vụ đã được triển khai. Nguồn: `Function_Tech_LTW.txt` phần 4 và các view Entities, Rooms, Search, Booking, Profile, Requests, Settings. SQL là nguồn chính cho kiểu, nullability, mặc định và constraint; `TASK-01-ERD.mmd` là Mermaid ERD rút gọn.

## Chạy

Dùng SQL Server và SSMS hoặc `sqlcmd`, chạy `TASK-01-schema.sql` theo thứ tự, sau đó chạy `TASK-01-seed.sql`. Hai file SQL được lưu UTF-8 có BOM; khi dùng `sqlcmd` cần chỉ rõ input code page UTF-8 để giữ nguyên tiếng Việt:

```bash
sqlcmd -S localhost -E -C -f 65001 -i Docs/TASK-01-schema.sql
sqlcmd -S localhost -E -C -f 65001 -i Docs/TASK-01-seed.sql
```

Trong SSMS, mở file với encoding `UTF-8 with BOM` (hoặc chọn đúng mã hóa UTF-8) trước khi Execute. Tài khoản kết nối cần quyền tạo database và tạo đối tượng. Schema chỉ dành cho CSDL chưa có bất kỳ bảng mục tiêu nào: chạy lại sẽ báo lỗi, không phải migration. Seed tuần tự có thể chạy lại: chỉ thêm bản ghi thiếu theo khóa nghiệp vụ, không sửa bản ghi có sẵn; không bảo đảm an toàn khi chạy đồng thời. Các lệnh không xóa dữ liệu. Không chạy trên CSDL sản xuất mà chưa rà soát và sao lưu.

## Schema và giả định

- Bảy bảng gốc giữ tên đặc tả. Thêm `tbTOANHA`, `tbLOAIPHONG` cho danh mục UI; `tbCAIDAT` một dòng ID 1 cho các trường Settings. Đây là mở rộng so với đề xuất Phần 4 và đã được ghi nhận trong đặc tả.
- Khóa chính số identity (trừ bảng nối và singleton); `KyHieu` là mã hiển thị duy nhất cho phòng/tòa/loại/thiết bị. Mã người dùng hiển thị có thể suy ra từ `MaND`, `MaDinhDanh` là mã SV/NV tùy chọn, duy nhất khi có giá trị. Email duy nhất theo collation database; ứng dụng cần chuẩn hóa và xác thực email. Điện thoại tùy chọn.
- Phòng có tòa, loại, tầng, sức chứa, mô tả và URL ảnh tùy chọn. Tổng phòng/tòa là COUNT, không lưu dư. Trạng thái bận/trống theo khoảng giờ được tính từ lịch, không lưu vào trạng thái phòng. Tầng và số tầng chưa ràng buộc chéo. Danh mục có trạng thái hoạt động/tạm ngưng; phòng chỉ hoạt động/bảo trì.
- Thiết bị được gán phòng qua khóa kép và số lượng dương. Lịch lưu số người, mục đích, ghi chú; trạng thái `ChoDuyet`, `DaDuyet`, `TuChoi`, `Huy`. Lịch sử duyệt lưu người xử lý và ghi chú; thông báo có thể không gắn lịch. Không tự động xóa dây chuyền: quan hệ mặc định NO ACTION, cần chính sách xóa/lưu lịch sử do nhóm quyết định.
- Vai trò `Admin`, `GV`, `SV` theo đặc tả; bổ sung `Manager` chỉ để biểu diễn UI, **chưa cấp quyền hay ánh xạ** `manager/user` sang JWT. Thẩm quyền duyệt và vai trò đăng ký phải được thống nhất và kiểm tra tại API. Mã `MaAdmin` biểu thị người xử lý, FK không tự kiểm tra vai trò.
- Cấu hình là dữ liệu dự kiến, chưa áp dụng nghiệp vụ: số ngày đặt trước tối đa, số giờ hủy, giờ mở/đóng, bật thông báo. Việc áp dụng, múi giờ, cho phép qua ngày và chính sách hủy cần nhóm quyết định. `datetime2` không chứa múi giờ; quy ước tạm là giờ địa phương thống nhất của hệ thống, không tự chuyển UTC.
- Constraint kiểm tra thứ tự thời gian và các giá trị cơ bản; không kiểm tra tự động phòng bảo trì, quá khứ, sức chứa, quyền hay giao lịch. Backend phải kiểm tra các điều kiện này. Index phòng/thời gian chỉ tăng tốc, **không ngăn hai giao dịch đặt trùng**. Khi tạo/duyệt lịch cần transaction với khóa phù hợp hoặc `SERIALIZABLE`, đọc kiểm tra và ghi trong cùng transaction, xử lý deadlock/retry an toàn; test đồng thời và giao biên. Chỉ `ChoDuyet`/`DaDuyet` chiếm phòng: bắt đầu mới < kết thúc cũ và kết thúc mới > bắt đầu cũ.

## Seed và giới hạn kiểm chứng

Seed gồm 3 tòa, 3 loại phòng, 10 phòng, 4 thiết bị, gán thiết bị, cấu hình, 4 tài khoản và 2 lịch mẫu. Các tài khoản `admin@demo.local`, `manager@demo.local`, `gv@demo.local`, `sv@demo.local` dùng mật khẩu demo công khai `SpaceBookDemo123!`; hash BCrypt đã được tạo và kiểm tra bằng BCrypt.Net-Next. Chỉ sử dụng trên môi trường phát triển, tuyệt đối không sử dụng lại trong môi trường thật. Hiện chưa có API đăng nhập.

Đã chạy schema và seed trên SQL Server local, chạy seed lần hai không nhân đôi; EF Core scaffold 10 bảng và truy vấn được 10 phòng, Swagger trả HTTP 200. Chưa kiểm thử toàn bộ constraint/FK và luồng đặt lịch đồng thời. Chưa render ảnh ERD; mã nguồn Mermaid tại `TASK-01-ERD.mmd`.

## Kết nối API

`SpaceBook.API/appsettings.json` mặc định dùng `localhost`, Windows Integrated Security và database `dbQUANLYPHONG`; đổi bằng cấu hình môi trường hoặc user-secrets khi SQL Server dùng instance/tài khoản khác. Không commit mật khẩu. Sau khi chạy script, `dotnet run --project SpaceBook.API` và mở Swagger ở địa chỉ trong launch profile. Cấu hình EF Core và repository tại `Program.cs`; Models scaffold với `--no-onconfiguring` để không ghi chuỗi kết nối vào mã nguồn.

## Hợp đồng nền tảng tạm thời

API nghiệp vụ chưa có. JWT claim, quyền `Manager`, DTO và endpoint cụ thể cần thống nhất ở các task nghiệp vụ; không suy diễn schema là hợp đồng API đã chốt. Middleware lỗi chưa xử lý trả `500` JSON `{ "message": "Đã xảy ra lỗi máy chủ.", "traceId": "..." }`, không trả stack trace. Các lỗi nghiệp vụ và mã HTTP sẽ được định nghĩa tại endpoint tương ứng.
