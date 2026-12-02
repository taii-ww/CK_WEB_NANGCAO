# PHÂN CÔNG — TÀI (~58% khối lượng)

- **Nhánh Git:** `feat/tai-...` (mỗi TASK một commit nhỏ, merge qua PR riêng)
- **Phạm vi phụ trách:** (1) Nền tảng backend dùng chung: script CSDL, EF Core, Repository; (2) Cụm lõi đặt/duyệt lịch + thông báo (API); (3) Cụm AI/ML.NET; (4) Middleware lỗi toàn cục.

## KHUNG CHUNG (thống nhất trước khi code, tránh đụng nhau)
- CSDL `dbQUANLYPHONG`, bảng tiền tố `tb` theo `Docs/Function_Tech_LTW.txt` Phần 4. Tài tạo script SQL, Khoa chỉ đọc/dùng — không tự sửa schema, muốn đổi thì báo Tài.
- JWT claim chốt: `MaND` (`ClaimTypes.NameIdentifier`), `Email`, `VaiTro` (`ClaimTypes.Role` = `Admin`/`GV`/`SV`). Secret key trong `SpaceBook.API/appsettings.json` (không commit key thật lên public).
- Format lỗi chuẩn từ middleware: `{ "message": "...", "traceId": "..." }`. Trùng lịch → `409` + message tiếng Việt rõ ràng.
- DTO dùng chung đặt ở `SpaceBook.API/DTOs/`, tên theo `PROGRESS.md` (`LoginDto`, `RegisterDto`, `LichDatCreateDto`, `LichDatResponseDto`, `DuyetLichDto`...). Ai cần DTO mới thì tạo file riêng, không sửa file của người kia.
- API base route: `api/[controller]`; MVC gọi API qua `HttpClient "SpaceBookAPI"` + token từ Session (Khoa phụ trách phía MVC).

---

### TASK-01: Script CSDL + dữ liệu mẫu
- [ ] Viết `Docs/Database/dbQUANLYPHONG.sql`: 7 bảng (`tbNGUOIDUNG`, `tbPHONG`, `tbTHIETBI`, `tbPHONG_THIETBI`, `tbLICHDAT`, `tbLICHSUDUYET`, `tbTHONGBAO`), index `(MaPhong, ThoiGianBatDau, ThoiGianKetThuc)` cho `tbLICHDAT`, CHECK `ThoiGianBatDau < ThoiGianKetThuc`.
- [ ] Viết `Docs/Database/seed.sql`: 1 Admin, 2 GV, 2 SV (mật khẩu đã băm BCrypt), ~10 phòng, thiết bị + gán phòng, vài lịch mẫu các trạng thái.
- [ ] Chạy thử script trên SQL Server local thành công, chụp kết quả.
- **Xong khi:** chạy 2 script từ đầu tới cuối không lỗi, đủ 7 bảng + dữ liệu mẫu, Khoa dùng được connection string này để dev tiếp.

### TASK-02: EF Core + Repository + Swagger chạy được
- [ ] Cài NuGet `6.0.x` cho API: `EFCore.SqlServer`, `EFCore.Tools`, `JwtBearer`, `BCrypt.Net-Next`, `Microsoft.ML`, `Microsoft.ML.FastTree` (giữ `Swashbuckle` có sẵn).
- [ ] `Scaffold-DbContext` sinh `Models/` + `AppDbContext`; đặt connection string `dbQUANLYPHONG` trong `appsettings.json`.
- [ ] Tạo `Data/IRepository<T>`, `Data/Repository<T>` (async), đăng ký `AddDbContext` + `AddScoped` trong `Program.cs`; xóa `WeatherForecast*` mẫu.
- [ ] Chạy Swagger thành công, tạo 1 controller test đọc thử `tbPHONG`.
- **Xong khi:** build không lỗi, Swagger mở được, endpoint test trả đúng dữ liệu từ DB thật.

### TASK-03: API Auth (Đăng ký / Đăng nhập / Đổi mật khẩu)
- [ ] `POST /api/auth/register` (băm BCrypt, email unique → `400`), `POST /api/auth/login` (Verify + cấp JWT kèm 3 claim khung chung), `POST /api/auth/change-password` (`[Authorize]`, kiểm tra mật khẩu cũ).
- [ ] Cấu hình `AddAuthentication().AddJwtBearer(...)` trong `Program.cs`, `UseAuthentication()` trước `UseAuthorization()`.
- [ ] DTO: `RegisterDto`, `LoginDto` + Data Annotations; không bao giờ trả `MatKhauHash` ra ngoài.
- **Xong khi:** register → login → gọi endpoint `[Authorize]` bằng token đều `200`; sai mật khẩu → `401`; Postman test đủ 3 endpoint.

### TASK-04: API Đặt phòng + Lịch cá nhân
- [ ] `POST /api/lichdat` (`[Authorize]`): lấy `MaND` từ claim; chặn giờ quá khứ, `BatDau >= KetThuc` → `400`; phòng `BaoTri` → `400`; trùng lịch (`batDauMoi < ketThucCu && ketThucMoi > batDauCu`, chỉ xét `ChoDuyet`/`DaDuyet`) → `409 Conflict`.
- [ ] `GET /api/lichdat/mine` (lịch của chính mình, có lọc trạng thái), `DELETE /api/lichdat/{id}` (chỉ chủ lịch, chỉ khi chưa tới giờ → `403` nếu vi phạm).
- [ ] DTO: `LichDatCreateDto`, `LichDatResponseDto`.
- **Xong khi:** mọi nhánh validation trả đúng mã (`201/400/403/404/409`); test Postman có case trùng lịch bắt buộc ra `409`.

### TASK-05: API Duyệt / Từ chối + Thông báo
- [ ] `GET /api/duyet/cho` (`[Authorize(Roles="Admin")]`, danh sách chờ), `POST /api/duyet/{id}` với `DuyetLichDto { HanhDong, LyDoTuChoi }`: duyệt → `DaDuyet`, từ chối (bắt buộc lý do) → `TuChoi`; mỗi lần ghi `tbLICHSUDUYET` + tạo `tbTHONGBAO` cho người đặt.
- [ ] `GET /api/thongbao` (của chính mình, mới nhất trước), `PUT /api/thongbao/{id}/doc` (chỉ chủ sở hữu).
- **Xong khi:** duyệt/từ chối sinh đủ log + thông báo; người dùng thường gọi API admin → `403`; Postman test full luồng đặt → duyệt → nhận thông báo.

### TASK-06: Middleware ngoại lệ toàn cục
- [ ] Middleware bắt Exception chưa xử lý, log + trả JSON `{ message, traceId }`, không lộ stack trace; đăng ký đầu pipeline.
- [ ] Rà soát `try-catch-finally` ở Repository/Service chỗ cần dọn dẹp, không `catch` rỗng.
- **Xong khi:** gọi endpoint sai cố ý vẫn trả JSON gọn thay vì HTML/stack trace; Khoa dùng format này cho mọi API mới.

### TASK-07: ML.NET — Dự đoán mức độ kín phòng
- [ ] Script/hàm sinh dữ liệu mẫu huấn luyện từ `tbLICHDAT` (vài trăm–vài nghìn bản ghi, ghi rõ là dữ liệu mẫu khi báo cáo).
- [ ] Huấn luyện `FastTree` (đặc trưng: thứ trong tuần, khung giờ, loại phòng, sức chứa, có máy chiếu...; nhãn `Cao`/`Thấp`), đo Accuracy, lưu model `.zip`.
- [ ] `POST /api/ai/train` + `GET /api/ai/forecast` (`[Authorize(Roles="Admin")]`): dự báo các khung giờ tuần tới.
- **Xong khi:** `train` chạy xong trả Accuracy, `forecast` trả dự báo đúng shape đã chốt với Khoa để vẽ UI; có số liệu Accuracy đưa vào báo cáo.

### TASK-08: Kiểm thử + bàn giao cụm Tài
- [ ] Postman collection cho toàn bộ endpoint của Tài (auth, lichdat, duyet, thongbao, ai) kèm case lỗi `400/401/403/404/409`.
- [ ] Ghi chú ngắn cách chạy SQL seed + train model để Khoa/báo cáo dùng lại.
- **Xong khi:** import collection chạy pass 100% trên DB mới seed; merge PR `feat/tai-*` không conflict.
