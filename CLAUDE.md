# Quy tắc dự án: Hệ thống Quản lý & Đặt lịch Phòng học, Phòng họp

## Tài liệu tham chiếu bắt buộc
- Đặc tả kỹ thuật & kiến trúc: `Function_Tech_LTW.txt`
- Tiến độ hiện tại: `PROGRESS.md`

## Quy trình mỗi phiên làm việc
1. **Đầu phiên:** Đọc `PROGRESS.md` trước khi đề xuất hoặc sửa code để nắm đúng giai đoạn hiện tại, các file đã hoàn thành và các chức năng vừa điều chỉnh.
2. **Trong phiên:** Tuân thủ các quyết định kiến trúc cốt lõi trong `Function_Tech_LTW.txt`, đồng thời linh hoạt khi người dùng yêu cầu thêm, bớt hoặc điều chỉnh danh sách chức năng.
3. **Cuối phiên:**
   - Cập nhật `PROGRESS.md` (đánh dấu `[x]` mục đã xong, thêm/bớt đầu việc nếu phạm vi chức năng thay đổi, cập nhật mục "Đang thực hiện", "Bước tiếp theo" và "Nhật ký thay đổi gần nhất").
   - Nếu có thay đổi về phạm vi chức năng hoặc thiết kế bảng so với đề xuất ban đầu, nhắc hoặc cập nhật đồng bộ sang `Function_Tech_LTW.txt` (Phần 3 / Phần 4) để giữ nhất quán.

## Ràng buộc kỹ thuật bất biến (trừ khi người dùng chủ động đổi)
- **Framework:** .NET 6 (`ASP.NET Core 6`), toàn bộ gói NuGet dùng bản `6.0.x` (không nâng lên 7.x/8.x).
- **Kiến trúc tách 2 project:**
  - `Web API`: xử lý nghiệp vụ, truy cập SQL Server qua EF Core 6 + LINQ (`AppDbContext`, `IRepository<T>`, `Repository<T>`), dùng DTO và Data Annotations.
  - `MVC`: chỉ làm giao diện (Razor + Bootstrap 5 + FullCalendar + Chart.js), gọi API qua `IHttpClientFactory`, lưu JWT trong Session phía server. KHÔNG truy cập CSDL trực tiếp từ MVC, KHÔNG dùng React/GraphQL/ADO.NET thuần.
- **Tính linh hoạt của chức năng:** Danh sách chức năng ở Phần 3 của `Function_Tech_LTW.txt` chỉ là đề xuất ban đầu và có thể thay đổi bất kỳ lúc nào. Luôn ưu tiên yêu cầu hiện tại của người dùng khi chỉnh sửa nghiệp vụ.
- **CSDL (`dbQUANLYPHONG`):** giữ quy ước đặt tên tiền tố `tb` (`tbNGUOIDUNG`, `tbPHONG`, `tbTHIETBI`, `tbPHONG_THIETBI`, `tbLICHDAT`, `tbLICHSUDUYET`, `tbTHONGBAO`) trừ khi có điều chỉnh mới.
- **Nghiệp vụ cốt lõi:**
  - Trùng lịch: `batDauMoi < ketThucCu && ketThucMoi > batDauCu` (chỉ xét `ChoDuyet` hoặc `DaDuyet`) -> trả `409 Conflict`.
  - Chặn đặt giờ quá khứ, `ThoiGianBatDau >= ThoiGianKetThuc`, hoặc phòng `BaoTri`.
  - Lấy `MaND` từ JWT claim ở backend, không tin dữ liệu client gửi lên.