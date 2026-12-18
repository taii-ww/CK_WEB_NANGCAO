# Phân quyền SpaceBook

Tài liệu này tổng hợp từ `[Authorize(Roles = ...)]` trong Web API, `AuthMiddleware.cs` và menu trong `Views/Shared/_Layout.cshtml`.

## Admin

- Truy cập dashboard và toàn bộ khu vực quản trị.
- Quản lý tài khoản: danh sách, tạo, khóa/mở khóa, đổi vai trò/trạng thái.
- Quản lý phòng, tòa nhà, loại phòng và thiết bị.
- Xem, duyệt/từ chối yêu cầu đặt phòng và lịch sử xét duyệt.
- Xem báo cáo thống kê và dự báo kín phòng bằng ML.NET; được huấn luyện mô hình AI.
- Đọc/lưu cài đặt hệ thống.
- Sử dụng các chức năng đặt phòng, lịch cá nhân, hồ sơ và thông báo như người dùng.

## Manager

- Truy cập dashboard dành cho nhân viên quản lý.
- Quản lý phòng, tòa nhà, loại phòng và thiết bị.
- Xem, duyệt/từ chối yêu cầu đặt phòng và lịch sử xét duyệt.
- Xem báo cáo thống kê.
- Không quản lý tài khoản, không truy cập cài đặt hệ thống và không dùng chức năng dự báo/huấn luyện AI.
- Có hồ sơ cá nhân và thông báo.

## GV — Giảng viên

- Xem dashboard cá nhân.
- Tìm kiếm phòng và xem lịch sử dụng phòng.
- Tạo, xem, xem chi tiết và hủy lịch đặt của chính mình theo quy định.
- Xem lịch đặt phòng cá nhân, lịch sử đặt phòng, hồ sơ và thông báo.
- Không truy cập khu vực quản trị, yêu cầu xét duyệt, báo cáo hoặc cài đặt hệ thống.

## SV — Sinh viên

- Quyền trên giao diện tương tự GV: dashboard cá nhân, tìm phòng và xem lịch sử dụng.
- Tạo, xem, xem chi tiết và hủy lịch đặt của chính mình theo quy định.
- Xem lịch cá nhân, lịch sử đặt phòng, hồ sơ và thông báo.
- Không truy cập khu vực quản trị, yêu cầu xét duyệt, báo cáo hoặc cài đặt hệ thống.

## Ghi chú

- API yêu cầu JWT; các endpoint không có vai trò riêng vẫn yêu cầu `[Authorize]` ở cấp controller hoặc action.
- API giới hạn theo vai trò: Admin quản lý tài khoản/cài đặt/AI; Admin và Manager quản lý danh mục, phòng, xét duyệt và báo cáo.
- MVC `AuthMiddleware` chặn GV/SV khỏi `/Entities`, `/Settings`, `/Analytics`, `/Requests`; riêng quản lý tài khoản và cài đặt chỉ dành cho Admin.
- Menu MVC ẩn các nhóm chức năng không thuộc vai trò, nhưng quyền thực tế vẫn phải được kiểm tra ở API.
