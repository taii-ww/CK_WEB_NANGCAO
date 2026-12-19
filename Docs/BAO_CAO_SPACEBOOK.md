# BÁO CÁO LẬP TRÌNH WEB NÂNG CAO

> **Ghi chú đối chiếu bản mẫu:** Bản báo cáo này giữ đầy đủ các phần của `Docs/MAUBAOCAO_LAPTRINHWEBNANGCAO.doc`, đồng thời chuẩn hóa lỗi hiển thị/đánh số trong bản gốc: `1.3.2`, `2.3.2`, `controller` thay cho `controler`, `RESTful` thay cho `RestFull`, và công thức ví dụ `4.b` dùng đúng điểm MVC `2,5` thay cho lỗi ghi nhầm `2.a`. Nội dung được đối chiếu với mã nguồn và tài liệu hiện có trong repository SpaceBook.

---

## TRANG BÌA

| Trường thông tin | Nội dung |
|---|---|
| **Trường** | Trường Đại học Sư phạm Kỹ thuật |
| **Khoa** | Khoa Công nghệ số |
| **Môn học** | Lập trình Web nâng cao |
| **Tên đề tài** | Xây dựng hệ thống quản lý và đặt lịch phòng học, phòng họp tích hợp AI dự báo mức độ kín phòng |
| **Tên dự án** | SpaceBook |
| **Mã học phần / dự án** | `CK_WEB_NANGCAO` |
| **Hướng công nghệ** | ASP.NET Core MVC, RESTful API và mô hình học máy |
| **Giảng viên** | TS. Nguyễn Tấn Thuận |
| **Sinh viên thực hiện** | Trần Đức Tài — MSSV: 2241<br>Phạm Nhật Khoa — Lớp: 126CNX02 |
| **Địa điểm, thời gian** | Đà Nẵng, ngày 4 tháng 9 năm 2026 *(thời điểm theo bản mẫu; cập nhật theo đợt nộp thực tế nếu cần)* |

---

# TIÊU CHÍ ĐÁNH GIÁ

1. Dự án bảo đảm các chức năng được trình bày trong biểu đồ Use Case tổng quát và biểu đồ phân cấp chức năng — **6 điểm**.
2. Dự án cài đặt và sử dụng các kỹ thuật:
   - Web form / biểu mẫu web — **1,5 điểm**.
   - MVC — **2,5 điểm**.
   - RESTful API — **3 điểm**.
3. Dự án sử dụng Machine Learning cho chức năng dự đoán mức độ kín phòng — **1 điểm**.
4. Các ví dụ tính điểm theo bản mẫu:
   - **4.a:** 6 + 1,5 + 1 = **8,5 điểm**.
   - **4.b:** 6 + 2,5 + 1 = **9,5 điểm**.
   - **4.c:** 6 + 3 + 1 = **10 điểm**.

SpaceBook triển khai đồng thời giao diện MVC, Web API RESTful và mô hình ML.NET FastTree. Các tiêu chí được ánh xạ chi tiết ở bảng tự đánh giá cuối báo cáo.

---

# THÔNG TIN VỀ DỰ ÁN

## Tên đề tài

**SpaceBook — Hệ thống quản lý và đặt lịch phòng học, phòng họp tích hợp AI dự báo mức độ kín phòng.**

## Mục tiêu

SpaceBook hỗ trợ cơ sở giáo dục quản lý tập trung tòa nhà, phòng học, loại phòng, thiết bị, tài khoản và lịch sử dụng phòng. Người dùng có thể tìm phòng phù hợp, kiểm tra lịch trống, gửi yêu cầu đặt phòng và theo dõi trạng thái. Nhân viên quản lý xét duyệt yêu cầu; hệ thống tạo lịch sử xét duyệt và thông báo. Admin có thêm dashboard, cấu hình hệ thống và chức năng dự báo mức độ kín phòng bằng ML.NET.

## Phạm vi hiện thực

- Backend `SpaceBook.API`: ASP.NET Core 6 Web API, EF Core 6, LINQ, SQL Server, JWT Bearer, BCrypt và Swagger.
- Frontend `SpaceBook.Web`: ASP.NET Core MVC 6, Razor Views, Bootstrap, FullCalendar, Chart.js, JavaScript và `IHttpClientFactory`.
- Cơ sở dữ liệu: SQL Server `dbQUANLYPHONG`.
- Mô hình dữ liệu: Database First, scaffold thành `AppDbContext` và các entity trong `SpaceBook.API/Models`.
- Dữ liệu mẫu: script `Docs/TASK-01-schema.sql`, `Docs/TASK-01-seed.sql`; tài khoản demo có mật khẩu dùng chung trong môi trường phát triển.

---

# 1. GIỚI THIỆU BÀI TOÁN

## 1.1. Bối cảnh

Trong trường học, phòng học và phòng họp được sử dụng bởi nhiều nhóm người dùng. Nếu việc đăng ký thực hiện thủ công, thông tin về phòng, sức chứa, thiết bị, lịch trống và trạng thái xét duyệt dễ bị phân tán. Người đặt khó biết phòng nào phù hợp; người quản lý khó kiểm soát trùng lịch, phòng bảo trì và lịch sử xử lý.

SpaceBook giải quyết bài toán bằng một hệ thống web tập trung. Dữ liệu phòng và lịch được lưu trong SQL Server; các nghiệp vụ được cung cấp qua RESTful API; giao diện MVC gọi API thông qua server-side `HttpClient`. Cách tổ chức này tách biệt giao diện với nghiệp vụ và dữ liệu.

## 1.2. Mục tiêu nghiệp vụ

- Quản lý người dùng và vai trò `Admin`, `Manager`, `GV`, `SV`.
- Quản lý tòa nhà, loại phòng, phòng, thiết bị và thiết bị được gán cho phòng.
- Tìm phòng theo từ khóa, tòa nhà, loại phòng, sức chứa và thiết bị.
- Đặt phòng theo ngày, thời gian, số người và mục đích sử dụng.
- Phát hiện trùng lịch theo công thức giao khoảng thời gian.
- Xét duyệt, từ chối và ghi nhận lịch sử xử lý.
- Theo dõi lịch cá nhân, hủy lịch theo `SoGioHuyTruoc` và nhận thông báo.
- Thống kê số lượt đặt, tỷ lệ sử dụng, phân bố theo tòa nhà và phòng sử dụng nhiều.
- Dự báo mức độ kín phòng cho Admin bằng ML.NET FastTree.

## 1.3. Yêu cầu chức năng

### 1.3.1. Người dùng và xác thực

- Đăng ký tài khoản qua `POST /api/auth/register`; vai trò đăng ký mặc định là `SV`.
- Đăng nhập qua `POST /api/auth/login`.
- Mật khẩu được băm bằng BCrypt, không lưu mật khẩu thô.
- JWT chứa mã người dùng, email, tên và vai trò.
- Đổi mật khẩu, xem và cập nhật hồ sơ qua các endpoint trong `AuthController`.
- MVC lưu JWT trong Session server-side và tự gắn Bearer token khi gọi API.

### 1.3.2. Quản lý danh mục và phòng

- Admin/Manager quản lý phòng: thêm, sửa, xóa, cập nhật trạng thái và gán thiết bị.
- Admin/Manager quản lý tòa nhà, loại phòng và thiết bị qua `CatalogController`.
- API phòng cung cấp danh sách, tùy chọn bộ lọc, tìm phòng trống và chi tiết phòng.
- Phòng có trạng thái `HoatDong` hoặc `BaoTri`; phòng bảo trì không được đặt.

### 1.3.3. Đặt phòng và lịch cá nhân

- Người dùng đã xác thực gửi `POST /api/lichdat`.
- Backend lấy `MaND` từ claim JWT, không tin mã người dùng do client gửi.
- Kiểm tra thời gian bắt đầu nhỏ hơn thời gian kết thúc và không ở quá khứ.
- Kiểm tra giờ hoạt động, số ngày được phép đặt trước, sức chứa và trạng thái phòng.
- Lịch `ChoDuyet` và `DaDuyet` chiếm phòng.
- Lịch cá nhân gồm `GET /api/lichdat/mine`, `GET /api/lichdat/mine/{id}` và lịch FullCalendar `GET /api/lichdat/calendar`.
- Chủ lịch có thể hủy lịch `ChoDuyet` hoặc `DaDuyet` khi thỏa điều kiện chưa bắt đầu và đủ số giờ hủy trước.

### 1.3.4. Xét duyệt và thông báo

- Admin/Manager xem yêu cầu đặt phòng.
- Admin/Manager duyệt hoặc từ chối yêu cầu.
- Khi xử lý, hệ thống ghi `tbLICHSUDUYET` và tạo `tbTHONGBAO` cho người đặt.
- Người dùng xem danh sách thông báo, số chưa đọc và đánh dấu đã đọc; API kiểm tra quyền sở hữu thông báo.

### 1.3.5. Thống kê và học máy

- Dashboard cung cấp KPI, lịch gần đây, phân bố tòa nhà và sử dụng theo tuần.
- Admin/Manager xem overview theo ngày, tòa nhà và nhóm tuần/tháng.
- Admin được huấn luyện mô hình qua `POST /api/ai/train` và xem dự báo qua `GET /api/ai/forecast`.
- ML.NET dùng `FastTreeBinaryTrainer`, dữ liệu mô phỏng có `Seed = 42`, chia tập theo thời gian và trả các chỉ số Accuracy, Precision, Recall, F1, AUC.

## 1.4. Yêu cầu phi chức năng

- Kiến trúc tách hai project API và MVC.
- Sử dụng .NET 6 và các gói NuGet tương thích .NET 6.
- Dữ liệu truy cập qua EF Core 6 và LINQ.
- API dùng mã HTTP chuẩn: `200`, `201`, `400`, `401`, `403`, `404`, `409`.
- JWT bảo vệ API; Session server-side bảo vệ token ở MVC.
- DTO được dùng để kiểm soát dữ liệu vào/ra.
- Toàn bộ thao tác dữ liệu dùng bất đồng bộ với EF Core.
- Giao diện hỗ trợ tiếng Việt và có meta charset UTF-8.

---

# 2. PHÂN TÍCH VÀ THIẾT KẾ BÀI TOÁN

## 2.1. Các tác nhân

- **Admin:** quản trị tài khoản, danh mục, phòng, xét duyệt, cài đặt, báo cáo và AI.
- **Manager:** quản lý danh mục/phòng, xét duyệt và báo cáo; không quản lý tài khoản, cài đặt hoặc AI.
- **GV:** tìm phòng, đặt phòng và theo dõi lịch cá nhân.
- **SV:** tìm phòng, đặt phòng và theo dõi lịch cá nhân.
- **SQL Server:** lưu dữ liệu nghiệp vụ thông qua EF Core.
- **ML.NET FastTree:** huấn luyện và cung cấp dự báo mức độ kín phòng.

## 2.2. Use Case tổng quát

```mermaid
flowchart LR
    Admin((Admin))
    Manager((Manager))
    GV((GV))
    SV((SV))
    DB[(SQL Server)]
    ML[[ML.NET FastTree]]

    subgraph SpaceBook[Hệ thống SpaceBook]
        Auth[Đăng ký / Đăng nhập / Hồ sơ]
        Catalog[Quản lý tòa nhà, loại phòng, phòng, thiết bị]
        Booking[Tìm phòng và đặt phòng]
        Personal[Lịch cá nhân / Hủy lịch / Lịch sử]
        Approval[Xét duyệt / Từ chối yêu cầu]
        Notice[Thông báo]
        Report[Dashboard và báo cáo]
        Forecast[Dự báo kín phòng]
        Settings[Cài đặt hệ thống]
    end

    Admin --> Auth
    Admin --> Catalog
    Admin --> Approval
    Admin --> Notice
    Admin --> Report
    Admin --> Forecast
    Admin --> Settings
    Manager --> Auth
    Manager --> Catalog
    Manager --> Approval
    Manager --> Report
    Manager --> Notice
    GV --> Auth
    GV --> Booking
    GV --> Personal
    GV --> Notice
    SV --> Auth
    SV --> Booking
    SV --> Personal
    SV --> Notice
    Auth --> DB
    Catalog --> DB
    Booking --> DB
    Personal --> DB
    Approval --> DB
    Notice --> DB
    Report --> DB
    Forecast --> DB
    Forecast --> ML
    Settings --> DB
```

## 2.3. Biểu đồ phân cấp chức năng

```mermaid
mindmap
  root((SpaceBook))
    Xác thực và tài khoản
      Đăng ký
      Đăng nhập JWT
      Đổi mật khẩu
      Hồ sơ cá nhân
      Quản lý tài khoản Admin
    Quản lý cơ sở vật chất
      Tòa nhà
      Loại phòng
      Phòng học
      Thiết bị
      Gán thiết bị
    Đặt phòng
      Tìm phòng
      Xem lịch trống
      Tạo yêu cầu
      Kiểm tra trùng lịch
      Lịch cá nhân
      Hủy lịch
    Xét duyệt và thông báo
      Danh sách yêu cầu
      Duyệt
      Từ chối
      Lịch sử xét duyệt
      Thông báo
    Báo cáo
      Dashboard
      Thống kê tuần/tháng
      Tỷ lệ sử dụng
      Xuất CSV
    Học máy
      Sinh dữ liệu mô phỏng
      Huấn luyện FastTree
      Đánh giá mô hình
      Dự báo tuần tới
```

## 2.4. Phân quyền

### 2.4.1. API

- `[Authorize(Roles = "Admin")]`: `UsersController`, `SettingsController`, `AiController`.
- `[Authorize(Roles = "Admin,Manager")]`: overview Analytics, Requests và các thao tác quản lý phòng.
- `[Authorize]`: xác thực người dùng ở các controller nghiệp vụ như phòng, đặt lịch, thông báo và dashboard.
- Quyền sở hữu lịch được kiểm tra bằng `MaND` lấy từ `ClaimTypes.NameIdentifier`.

### 2.4.2. MVC

`AuthMiddleware` yêu cầu JWT trong Session cho các trang bảo vệ. GV/SV bị chuyển hướng khỏi `/Entities`, `/Settings`, `/Analytics`, `/Requests`; quản lý tài khoản và cài đặt chỉ dành cho Admin. `_Layout.cshtml` chỉ hiển thị menu phù hợp vai trò.

## 2.5. Thiết kế luồng đặt phòng

```mermaid
sequenceDiagram
    actor U as GV/SV
    participant MVC as SpaceBook.Web MVC
    participant API as SpaceBook.API
    participant DB as SQL Server

    U->>MVC: Nhập phòng, thời gian, số người, mục đích
    MVC->>API: POST /api/lichdat + Bearer JWT
    API->>API: Lấy MaND từ JWT
    API->>DB: Đọc phòng và cấu hình
    API->>API: Kiểm tra quá khứ, giờ hoạt động, sức chứa
    API->>DB: Kiểm tra giao lịch ChoDuyet/DaDuyet
    alt Có trùng lịch
        API-->>MVC: 409 Conflict
    else Hợp lệ
        API->>DB: Ghi lịch ChoDuyet trong Serializable transaction
        API-->>MVC: 201 Created
    end
    MVC-->>U: Thông báo kết quả
```

Công thức kiểm tra giao lịch:

```text
batDauMoi < ketThucCu && ketThucMoi > batDauCu
```

Khi hai request đồng thời cạnh tranh cùng phòng, `LichDatController` dùng transaction `Serializable` và retry deadlock để bảo vệ việc kiểm tra–ghi.

## 2.6. Thiết kế MVC và RESTful API

### 2.6.1. MVC

```mermaid
flowchart LR
    Browser[Trình duyệt]
    Controller[MVC Controller]
    View[Razor View]
    Client[IHttpClientFactory]
    API[ASP.NET Core Web API]
    Session[Server Session JWT]
    Browser --> Controller
    Controller --> View
    Controller --> Client
    Client --> API
    Controller <--> Session
    View --> Browser
```

MVC không truy cập SQL Server trực tiếp. Các controller tiêu biểu gồm `AuthController`, `RoomsController`, `BookingController`, `SearchController`, `MyBookingsController`, `CalendarController`, `RequestsController`, `AnalyticsController`, `EntitiesController`, `SettingsController` và `NotificationsController`.

### 2.6.2. RESTful API chính

| Nhóm | Endpoint tiêu biểu | Quyền |
|---|---|---|
| Auth | `POST /api/auth/login`, `POST /api/auth/register` | Công khai |
| Auth | `POST /api/auth/change-password`, `GET/PUT /api/auth/profile` | JWT |
| Phòng | `GET /api/rooms`, `/options`, `/search`, `/{id}` | JWT |
| Phòng | `POST/PUT/DELETE /api/rooms`, `POST /api/rooms/{id}/thietbi` | Admin, Manager |
| Đặt lịch | `POST /api/lichdat` | JWT |
| Đặt lịch cá nhân | `GET /api/lichdat/mine`, `/mine/{id}`, `/calendar` | JWT, giới hạn chủ lịch |
| Hủy lịch | `PUT /api/lichdat/{id}/cancel` | JWT, chủ lịch |
| Xét duyệt | `GET /api/requests`, `/history`, `POST /{id}/approve`, `/reject` | Admin, Manager |
| Thông báo | `GET /api/notifications`, `/unread-count`, `POST /{id}/read` | JWT, chủ thông báo |
| Báo cáo | `GET /api/analytics/dashboard` | JWT |
| Overview | `GET /api/analytics/overview` | Admin, Manager |
| AI | `POST /api/ai/train`, `GET /api/ai/forecast` | Admin |
| Cài đặt | `GET/PUT /api/settings` | Admin |
| Danh mục | `/api/catalog/toanha`, `/loaiphong`, `/thietbi` | Đọc: JWT; ghi: Admin, Manager |
| Người dùng | `GET/POST/PUT/lock/unlock /api/users` | Admin |

## 2.7. Thiết kế cơ sở dữ liệu

### 2.7.1. Các bảng

| Bảng | Vai trò |
|---|---|
| `tbNGUOIDUNG` | Tài khoản, email, hash mật khẩu, vai trò, trạng thái |
| `tbTOANHA` | Tòa nhà, ký hiệu, địa chỉ, số tầng |
| `tbLOAIPHONG` | Loại phòng và mô tả |
| `tbPHONG` | Phòng, sức chứa, trạng thái, tòa và loại phòng |
| `tbTHIETBI` | Danh mục thiết bị |
| `tbPHONG_THIETBI` | Quan hệ nhiều-nhiều giữa phòng và thiết bị |
| `tbLICHDAT` | Yêu cầu/lịch đặt, thời gian, người đặt và trạng thái |
| `tbLICHSUDUYET` | Lịch sử Admin/Manager duyệt hoặc từ chối |
| `tbTHONGBAO` | Thông báo theo người dùng và lịch liên quan |
| `tbCAIDAT` | Cấu hình singleton: số ngày đặt trước, số giờ hủy và giờ hoạt động |

Các cột nội dung tiếng Việt dùng `nvarchar`; mật khẩu dùng `varchar` chứa BCrypt hash; trạng thái/nghiệp vụ dùng các giá trị kiểm soát bằng CHECK constraint.

### 2.7.2. ERD

```mermaid
erDiagram
    tbTOANHA ||--o{ tbPHONG : contains
    tbLOAIPHONG ||--o{ tbPHONG : classifies
    tbPHONG ||--o{ tbPHONG_THIETBI : has
    tbTHIETBI ||--o{ tbPHONG_THIETBI : assigned
    tbPHONG ||--o{ tbLICHDAT : booked
    tbNGUOIDUNG ||--o{ tbLICHDAT : creates
    tbLICHDAT ||--o{ tbLICHSUDUYET : reviewed
    tbNGUOIDUNG ||--o{ tbLICHSUDUYET : reviewer
    tbNGUOIDUNG ||--o{ tbTHONGBAO : receives
    tbLICHDAT o|--o{ tbTHONGBAO : relates

    tbNGUOIDUNG {
        int MaND PK
        nvarchar TenND
        nvarchar Email UK
        varchar MatKhauHash
        varchar VaiTro
        varchar TrangThai
        nvarchar MaDinhDanh UK
    }
    tbTOANHA {
        int MaToa PK
        nvarchar KyHieu UK
        nvarchar TenToa
        nvarchar DiaChi
    }
    tbLOAIPHONG {
        int MaLoai PK
        nvarchar KyHieu UK
        nvarchar TenLoai
        nvarchar MoTa
    }
    tbPHONG {
        int MaPhong PK
        nvarchar KyHieu UK
        nvarchar TenPhong
        int MaToa FK
        int MaLoai FK
        int SucChua
        varchar TrangThai
    }
    tbTHIETBI {
        int MaTB PK
        nvarchar KyHieu UK
        nvarchar TenTB
        nvarchar MoTa
    }
    tbPHONG_THIETBI {
        int MaPhong PK,FK
        int MaTB PK,FK
        int SoLuong
    }
    tbLICHDAT {
        int MaLich PK
        int MaPhong FK
        int MaND FK
        datetime2 ThoiGianBatDau
        datetime2 ThoiGianKetThuc
        nvarchar MucDich
        varchar TrangThai
    }
    tbLICHSUDUYET {
        int MaLog PK
        int MaLich FK
        int MaAdmin FK
        varchar HanhDong
    }
    tbTHONGBAO {
        int MaTB PK
        int MaND FK
        int MaLich FK
        nvarchar NoiDung
        bit DaDoc
    }
    tbCAIDAT {
        tinyint MaCaiDat PK
        int SoNgayDatTruocToiDa
        int SoGioHuyTruoc
    }
```

---

# 3. THIẾT KẾ BÀI TOÁN

## 3.1. Thiết kế View

Giao diện dùng Razor View và Bootstrap 5, tổ chức theo các luồng:

- `Views/Auth`: đăng nhập, đăng ký.
- `Views/Dashboard`: tổng quan cá nhân hoặc tổng quan hệ thống.
- `Views/Search`, `Views/Rooms`, `Views/Booking`: tìm phòng, xem chi tiết, gửi yêu cầu.
- `Views/MyBookings`: lịch cá nhân, lịch sử và chi tiết/hủy lịch.
- `Views/Calendar`: lịch sử dụng phòng bằng FullCalendar.
- `Views/Requests`: danh sách yêu cầu, chi tiết, lịch sử xét duyệt và CSV.
- `Views/Entities`: tài khoản, tòa nhà, loại phòng và thiết bị.
- `Views/Analytics`: KPI, biểu đồ Chart.js, thống kê và khu vực dự báo AI cho Admin.
- `Views/Settings`, `Views/Profile`, `Views/Shared/_Layout.cshtml`: cài đặt, hồ sơ và layout phân quyền.

Các view dùng dữ liệu model/DTO do MVC controller chuẩn bị; không truy cập DbContext hoặc SQL Server trực tiếp.

## 3.2. Thiết kế Model và DTO

Các nhóm DTO chính trong API:

- Auth: `LoginDto`, `RegisterDto`, `ChangePasswordDto`, `UpdateProfileDto`, `AuthResponseDto`.
- Phòng: `PhongDto`, `PhongCreateUpdateDto`, `RoomSearchResultDto`, `RoomDetailResponseDto`, `RoomSearchOptionsDto`.
- Đặt lịch: `LichDatCreateDto`, `LichDatResponseDto`, `MyBookingDto`, `MyBookingsPageDto`, `CalendarEventDto`.
- Duyệt: các DTO yêu cầu, chi tiết yêu cầu và lịch sử duyệt trong `RequestDTOs.cs`.
- Thống kê: `DashboardStatsDto`, `AnalyticsOverviewDto`, `TimelinePointDto`, `TopRoomUsageDto`.
- AI: `AiTrainResponseDto`, `AiForecastResponseDto`, `AiForecastItemDto`.

Data Annotations ở DTO đặt lịch giới hạn phòng, số người, mục đích và ghi chú. `[ApiController]` tự xử lý lỗi binding/validation cơ bản.

## 3.3. Thiết kế Controller API

Các controller API sử dụng `[ApiController]`, `[Route("api/[controller]")]`, async/await và EF Core LINQ. `Program.cs` đăng ký `AppDbContext`, repository generic, JWT Bearer, Swagger và middleware xử lý ngoại lệ.

`ExceptionHandlingMiddleware` trả JSON lỗi gọn với thông điệp và trace ID, không trả stack trace nội bộ. Cấu hình JWT yêu cầu `Jwt:Key` có tối thiểu 32 ký tự và được đặt bằng User Secrets hoặc biến môi trường.

## 3.4. Thiết kế MVC Controller

MVC đăng ký `IHttpClientFactory` với client `SpaceBookAPI`, Session server-side và `AuthMiddleware`. Controller gọi API, đọc DTO, chuẩn bị ViewModel và xử lý lỗi HTTP để hiển thị thông báo tiếng Việt. Token JWT không được đưa trực tiếp vào mã JavaScript giao diện.

## 3.5. Thiết kế học máy

Mô hình tại `SpaceBook.API/Services/RoomForecastService.cs` sử dụng ML.NET `FastTreeBinaryTrainer`.

- Dữ liệu mô phỏng tạo bởi `SimulatedBookingDataGenerator`.
- Seed ngẫu nhiên cố định `42` để tái lập.
- Dữ liệu được chia theo thời gian nhằm hạn chế rò rỉ dữ liệu.
- Nhãn dự báo: `Cao` hoặc `Thấp`.
- Model và metrics được lưu trong thư mục `MLModels` khi chạy; thư mục này được loại khỏi Git vì là artefact sinh ra.
- API Admin có thể huấn luyện lại và xem dự báo cho tuần tới.

---

# 4. TRIỂN KHAI VÀ KẾT QUẢ

## 4.1. Môi trường triển khai

- Hệ điều hành phát triển: Windows.
- .NET SDK/Runtime: .NET 6.
- IDE theo định hướng của mẫu: Visual Studio 2022 hoặc công cụ tương thích.
- Database: Microsoft SQL Server, CSDL `dbQUANLYPHONG`.
- Backend: `SpaceBook.API`, mặc định chạy theo launch profile API.
- Frontend: `SpaceBook.Web`, gọi API qua `ApiBaseUrl`.
- Kiểm thử API: Swagger và Postman collection trong `Docs/SpaceBook-Khoa-API.postman_collection.json`.

## 4.2. Cách chạy dự án

1. Tạo CSDL bằng `Docs/TASK-01-schema.sql` trên CSDL mới.
2. Chạy `Docs/TASK-01-seed.sql` bằng UTF-8, ví dụ:

```bash
sqlcmd -S localhost -E -C -f 65001 -i Docs/TASK-01-schema.sql
sqlcmd -S localhost -E -C -f 65001 -i Docs/TASK-01-seed.sql
```

3. Cấu hình `Jwt:Key` bằng User Secrets cho project API.
4. Chạy API trước, sau đó chạy MVC.
5. Mở Swagger để kiểm tra API hoặc mở trang đăng nhập MVC.

## 4.3. Các màn hình giao diện

Các placeholder dưới đây dành cho việc ghép ảnh chụp vào bản Word/PDF:

| Hình | Màn hình | Placeholder |
|---|---|---|
| Hình 4.1 | Đăng nhập | `[ẢNH: Docs/images/01-login.png]` |
| Hình 4.2 | Đăng ký | `[ẢNH: Docs/images/02-register.png]` |
| Hình 4.3 | Dashboard Admin | `[ẢNH: Docs/images/03-dashboard-admin.png]` |
| Hình 4.4 | Dashboard người dùng | `[ẢNH: Docs/images/04-dashboard-user.png]` |
| Hình 4.5 | Tìm kiếm phòng | `[ẢNH: Docs/images/05-search-rooms.png]` |
| Hình 4.6 | Chi tiết phòng và lịch trong ngày | `[ẢNH: Docs/images/06-room-detail.png]` |
| Hình 4.7 | Form đặt phòng | `[ẢNH: Docs/images/07-booking.png]` |
| Hình 4.8 | Lịch cá nhân | `[ẢNH: Docs/images/08-my-bookings.png]` |
| Hình 4.9 | FullCalendar | `[ẢNH: Docs/images/09-calendar.png]` |
| Hình 4.10 | Danh sách yêu cầu xét duyệt | `[ẢNH: Docs/images/10-requests.png]` |
| Hình 4.11 | Báo cáo thống kê | `[ẢNH: Docs/images/11-analytics.png]` |
| Hình 4.12 | Dự báo mức độ kín phòng | `[ẢNH: Docs/images/12-ai-forecast.png]` |
| Hình 4.13 | Quản lý danh mục | `[ẢNH: Docs/images/13-entities.png]` |
| Hình 4.14 | Cài đặt hệ thống | `[ẢNH: Docs/images/14-settings.png]` |

## 4.4. Kết quả kiểm thử

Theo `Docs/TEST-REPORT.md`, các nhóm kiểm thử chính đạt kết quả thực tế:

- Không có JWT trả `401`; kiểm tra vai trò trả `403` đúng nhóm quyền.
- Đặt trùng lịch trả `409 Conflict`, bao gồm trường hợp hai request đồng thời.
- Duyệt/từ chối, lịch sử duyệt và thông báo được ghi nhận trong SQL Server.
- Chỉ người sở hữu mới xem/hủy lịch cá nhân; hủy lịch kiểm tra trạng thái, thời điểm bắt đầu và `SoGioHuyTruoc`.
- Dashboard và overview đối chiếu được với dữ liệu phòng/lịch.
- Mô hình ML.NET FastTree được kiểm thử với dữ liệu mô phỏng `Seed = 42`; báo cáo kiểm thử ghi nhận Accuracy `0.8714`, Precision `0.8987`, Recall `0.8943`, F1 `0.8965`, AUC `0.9621`.
- Kiểm thử build Release sau các thay đổi gần nhất đạt `0 Warning, 0 Error`.

## 4.5. Kết quả chạy mẫu

Tài khoản seed phát triển:

| Vai trò | Email | Mật khẩu |
|---|---|---|
| Admin | `admin@demo.local` | `SpaceBookDemo123!` |
| Admin bổ sung | `admin2@spacebook.local` | `Admin@12345` |
| Manager | `manager@demo.local` | `SpaceBookDemo123!` |
| GV | `gv@demo.local` | `SpaceBookDemo123!` |
| SV | `sv@demo.local` | `SpaceBookDemo123!` |

Các mật khẩu trên chỉ dùng cho môi trường demo/phát triển.

---

# KẾT LUẬN VÀ HƯỚNG PHÁT TRIỂN

## Kết luận

SpaceBook đã xây dựng được hệ thống quản lý và đặt lịch phòng theo mô hình tách Web API và MVC. Hệ thống kết nối SQL Server bằng EF Core 6/LINQ, cung cấp xác thực JWT, phân quyền theo vai trò, tìm kiếm phòng, đặt lịch, kiểm tra trùng lịch, xét duyệt, thông báo, lịch cá nhân và thống kê. Giao diện Razor/Bootstrap kết hợp FullCalendar và Chart.js hỗ trợ các luồng thao tác chính. Phần mở rộng ML.NET FastTree cung cấp chức năng huấn luyện và dự báo mức độ kín phòng cho Admin.

Việc sử dụng DTO, Data Annotations, transaction `Serializable`, kiểm tra quyền sở hữu theo JWT claim và middleware lỗi giúp các luồng API có cấu trúc rõ ràng, phù hợp định hướng RESTful API của môn học.

## Hướng phát triển

- Bổ sung bộ ảnh chụp giao diện thực tế vào các placeholder của mục 4.3 khi hoàn thiện bản Word.
- Mở rộng phân tích dữ liệu lịch sử thực tế khi số lượng lịch đủ lớn.
- Bổ sung lịch nhắc và thông báo theo thời gian sử dụng phòng.
- Hoàn thiện triển khai production với cấu hình secret, logging, backup và giám sát riêng.
- Mở rộng bộ lọc báo cáo, xuất dữ liệu và các chỉ số vận hành.
- Tích hợp thêm các kênh thông báo phù hợp với môi trường trường học.

---

# TÀI LIỆU THAM KHẢO

1. `Docs/Function_Tech_LTW.txt` — Đặc tả kỹ thuật và kiến trúc SpaceBook.
2. `Docs/TASK-01-schema.sql` — Script tạo cơ sở dữ liệu `dbQUANLYPHONG`.
3. `Docs/TASK-01-seed.sql` — Dữ liệu mẫu và tài khoản demo.
4. `Docs/TASK-01-schema.md` — Mô tả schema, giả định và cách chạy.
5. `Docs/TASK-01-ERD.mmd` — Sơ đồ ERD Mermaid.
6. `Docs/PHAN-QUYEN.md` — Tổng hợp phân quyền theo vai trò.
7. `Docs/TEST-REPORT.md` — Báo cáo kiểm thử tích hợp và E2E.
8. `Docs/SpaceBook-Khoa-API.postman_collection.json` — Bộ sưu tập kiểm thử API.
9. Microsoft, **ASP.NET Core documentation** — MVC, Web API, middleware và authentication.
10. Microsoft, **Entity Framework Core documentation** — EF Core SQL Server, LINQ và async query.
11. Microsoft, **ML.NET documentation** — FastTree trainer và đánh giá mô hình.
12. BCrypt.Net-Next documentation — Băm và xác minh mật khẩu BCrypt.

---

# BẢNG ÁNH XẠ TIÊU CHÍ VÀ TỰ ĐÁNH GIÁ

| Tiêu chí | Bằng chứng trong repo | Hiện trạng tự đánh giá |
|---|---|---|
| 1. Chức năng theo Use Case — 6 điểm | Controllers API, MVC controllers/views, schema, test report, các sơ đồ mục 2 | **Đã triển khai các luồng chính**: xác thực, danh mục, phòng, đặt lịch, xét duyệt, thông báo, báo cáo và AI |
| 2.a. Web form — 1,5 điểm | Razor form tại Auth, Booking, Requests, Settings, Profile; ValidateAntiForgeryToken ở các POST MVC | **Đã triển khai** biểu mẫu đăng nhập, đăng ký, đặt phòng, xét duyệt, cài đặt và hủy lịch |
| 2.b. MVC — 2,5 điểm | `SpaceBook.Web`, Razor Views, ViewModel, `IHttpClientFactory`, Session, AuthMiddleware, `_Layout.cshtml` | **Đã triển khai kiến trúc MVC tách biệt**, MVC không truy cập CSDL trực tiếp |
| 2.c. RESTful API — 3 điểm | `SpaceBook.API`, route `api/*`, DTO, mã HTTP, JWT, Swagger, EF Core/LINQ | **Đã triển khai** API nghiệp vụ với `GET/POST/PUT/DELETE`, authorization và validation |
| 3. Machine Learning — 1 điểm | `RoomForecastService`, `AiController`, `AiDTOs`, `SimulatedBookingDataGenerator`, giao diện Analytics | **Đã triển khai** FastTree, train/forecast, metrics và dự báo tuần tới |
| ERD và cơ sở dữ liệu | `TASK-01-schema.sql`, `TASK-01-ERD.mmd`, `AppDbContext`, 10 bảng | **Đã triển khai** Database First với SQL Server và EF Core 6 |
| Kiểm thử | `Docs/TEST-REPORT.md`, Postman collection, build Release | **Đã có kiểm thử tích hợp/E2E và kiểm tra build** |
| Ảnh chụp giao diện trong báo cáo | Mục 4.3 có placeholder đường dẫn ảnh | **[Chưa bổ sung ảnh chụp vào file Markdown; cần ghép ảnh vào bản Word/PDF nộp cuối]** |
| Chatbot AI | Không có controller/service chatbot trong repo; AI hiện tại là dự báo kín phòng | **[Chưa triển khai chatbot; chức năng AI hiện có là ML.NET dự báo]** |

**Tổng hợp theo khung điểm mẫu:** SpaceBook có cơ sở để trình bày nhóm chức năng Use Case, Web form, MVC, RESTful API và Machine Learning; các ảnh minh họa cuối cùng cần được chèn theo placeholder khi hoàn thiện bản báo cáo định dạng Word/PDF.
