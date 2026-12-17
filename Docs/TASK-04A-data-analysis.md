# TASK-04A — PHÂN TÍCH CSDL & CHUẨN BỊ DỮ LIỆU CHO AI DỰ ĐOÁN MỨC ĐỘ KÍN PHÒNG

- **Người thực hiện:** Khoa (cụm AI / ML.NET)
- **Thuật toán đã chốt:** `ML.NET FastTreeBinaryTrainer` (Gradient Boosted Decision Trees — **không phải** C4.5 cổ điển).
- **Trạng thái bước này:** Chỉ phân tích dữ liệu và lập tài liệu kỹ thuật, chưa viết code mô hình ML.NET.

---

## 1. Sơ đồ Dữ liệu Đầu vào & Tên cột Thực tế

Kiểm tra trực tiếp từ `Docs/TASK-01-schema.sql`, `SpaceBook.API/Models/*.cs` và SQL Server `dbQUANLYPHONG`:

```mermaid
erDiagram
    tbLOAIPHONG ||--o{ tbPHONG : "MaLoai"
    tbPHONG ||--o{ tbPHONG_THIETBI : "MaPhong"
    tbTHIETBI ||--o{ tbPHONG_THIETBI : "MaTB"
    tbPHONG ||--o{ tbLICHDAT : "MaPhong"
    tbCAIDAT {
        tinyint MaCaiDat PK
        time GioMoCua
        time GioDongCua
    }
    tbPHONG {
        int MaPhong PK
        int MaLoai FK
        int SucChua
        varchar TrangThai
    }
    tbLOAIPHONG {
        int MaLoai PK
        nvarchar KyHieu
        nvarchar TenLoai
    }
    tbTHIETBI {
        int MaTB PK
        nvarchar KyHieu
        nvarchar TenTB
    }
    tbPHONG_THIETBI {
        int MaPhong PK,FK
        int MaTB PK,FK
        int SoLuong
    }
    tbLICHDAT {
        int MaLich PK
        int MaPhong FK
        datetime2 ThoiGianBatDau
        datetime2 ThoiGianKetThuc
        varchar TrangThai
    }
```

### Hiện trạng dữ liệu thực tế kiểm tra trên SQL Server (`dbQUANLYPHONG`)
- `tbCAIDAT`: `GioMoCua = 07:00:00`, `GioDongCua = 21:00:00` (kiểu `TimeSpan` trong EF Core).
- `tbPHONG`: `10` phòng `TrangThai = 'HoatDong'`, `0` phòng `TrangThai = 'BaoTri'` hiện tại (theo `TASK-01-seed.sql`, `C201` mặc định là `'BaoTri'`).
- `tbPHONG_THIETBI` & `tbTHIETBI`: `2` phòng có máy chiếu (`KyHieu = 'TB01'`, `SoLuong > 0`), `8` phòng không có máy chiếu.
- `tbLICHDAT`: `2` bản ghi `TrangThai = 'DaDuyet'` -> chưa đủ dữ liệu lịch sử để huấn luyện mô hình ML.NET.

---

## 2. Bảng Ánh xạ 6 Đặc trưng Đầu vào & Nhãn Dự đoán

| STT | Tên đặc trưng (ML.NET) | Nguồn bảng & cột SQL (EF Core property) | Kiểu C# / ML.NET | Xử lý trong Pipeline |
|---|---|---|---|---|
| 1 | `ThuTrongTuan` | `tbLICHDAT.ThoiGianBatDau.DayOfWeek` (`1` = Thứ 2 … `7` = CN) | `float` | Đặc trưng số trực tiếp |
| 2 | `KhungGio` | Giờ bắt đầu của 7 slot (`7, 9, 11, 13, 15, 17, 19`) theo `tbCAIDAT` | `float` | Đặc trưng số trực tiếp |
| 3 | `LoaiPhong` | `tbLOAIPHONG.KyHieu` (`LP01`, `LP02`, `LP03`) qua `tbPHONG.MaLoai` | `string` | **`OneHotEncoding`** (dữ liệu phân loại, không coi là số liên tục) |
| 4 | `SucChua` | `tbPHONG.SucChua` (`int`) | `float` | Đặc trưng số trực tiếp |
| 5 | `CoMayChieu` | `tbPHONG_THIETBI` JOIN `tbTHIETBI` (`KyHieu == "TB01"` hoặc `TenTb` chứa `"Máy chiếu"`, `SoLuong > 0`) | `float` (`1` / `0`) | Đặc trưng nhị phân `0`/`1` |
| 6 | `TyLeSuDungLichSu` | Tính từ lịch `DaDuyet` của chính `(MaPhong, ThuTrongTuan, KhungGio)` trong các tuần **trước** tuần đang xét | `float` (`0`..`100`) | Đặc trưng số trực tiếp (chống Data Leakage) |
| **Nhãn** | `Label` | Tính từ `TyLeSuDung` của slot trong tuần đang xét | `bool` | `true` (`Cao` >= 50%), `false` (`Thấp` < 50%) |

---

## 3. Cách Truy vấn & Tính Tỷ lệ Sử dụng

### 3.1. Truy vấn metadata phòng từ EF Core
- Chỉ lấy phòng có `TrangThai == "HoatDong"` (loại bỏ `BaoTri`):
  ```csharp
  _context.TbPhongs.AsNoTracking()
      .Where(p => p.TrangThai == "HoatDong")
      .Select(p => new {
          p.MaPhong,
          p.SucChua,
          LoaiPhong = p.MaLoaiNavigation.KyHieu,
          CoMayChieu = p.TbPhongThietbis.Any(pt => pt.SoLuong > 0 &&
              (pt.MaTbNavigation.KyHieu == "TB01" || pt.MaTbNavigation.TenTb.Contains("Máy chiếu")))
      })
  ```
- Đọc giờ hoạt động từ `tbCAIDAT` (`GioMoCua = 07:00`, `GioDongCua = 21:00`), chia thành **7 slot × 2 giờ**: `[7–9, 9–11, 11–13, 13–15, 15–17, 17–19, 19–21]`.

### 3.2. Tính thời lượng giao nhau giữa lịch `DaDuyet` và từng slot
Chỉ lấy `tbLICHDAT` có `TrangThai == "DaDuyet"` (loại bỏ `ChoDuyet`, `TuChoi`, `Huy`).
Với một ngày `D`, một slot `[slotStart, slotEnd)` dài `2.0` giờ và tập lịch `DaDuyet` của phòng đó trong ngày `D`:
```csharp
var overlapStart = lich.ThoiGianBatDau > slotStart ? lich.ThoiGianBatDau : slotStart;
var overlapEnd = lich.ThoiGianKetThuc < slotEnd ? lich.ThoiGianKetThuc : slotEnd;
var hours = overlapEnd > overlapStart ? (overlapEnd - overlapStart).TotalHours : 0.0;
```
- **Thời gian đã đặt (`ThoiGianDaDat`):** Tổng `hours` của các lịch `DaDuyet` giao với slot (giới hạn tối đa bằng `ThoiGianCoTheDat = 2.0` giờ nếu có bất thường dữ liệu).
- **Thời gian khả dụng (`ThoiGianCoTheDat`):** `2.0` giờ cho 1 slot trong 1 tuần (hoặc `W * 2.0` giờ nếu tổng hợp qua `W` tuần).
- **Công thức tỷ lệ sử dụng:**
  $$\text{TyLeSuDung (\%)} = \frac{\text{ThoiGianDaDat}}{\text{ThoiGianCoTheDat}} \times 100$$

---

## 4. Cách Tạo Nhãn (`Cao` / `Thấp`)
- Nếu `TyLeSuDung >= 50.0` (tức đặt từ 1 giờ trở lên trong slot 2 giờ) → `Label = true` (**Cao**).
- Nếu `TyLeSuDung < 50.0` (bao gồm các slot trống 0 giờ) → `Label = false` (**Thấp**).

---

## 5. Cách Sinh Dữ liệu Mô phỏng Có kiểm soát

- **Lưu trữ:** Sinh hoàn toàn trong bộ nhớ khi huấn luyện (`SimulatedBookingDataGenerator`), **tuyệt đối không `INSERT` vào SQL Server**, không sửa dữ liệu `tbLICHDAT` thật.
- **Tính tái lập:** Dùng `new Random(42)` cố định.
- **Quy mô:** Mô phỏng **20 tuần** liên tiếp cho các phòng `HoatDong` đọc từ DB thật × `7` ngày × `7` slot/ngày:
  - **Tuần 1 – 4:** Chỉ dùng để khởi tạo lịch sử ban đầu cho đặc trưng `TyLeSuDungLichSu`.
  - **Tuần 5 – 16 (12 tuần):** Tập **Training** (`12 × 10 × 7 × 7 = 5.880` mẫu nếu 10 phòng hoạt động).
  - **Tuần 17 – 20 (4 tuần):** Tập **Testing** (`4 × 10 × 7 × 7 = 1.960` mẫu).
- **Quy luật phân hóa hợp lý (tránh ngẫu nhiên thuần túy):**
  - Thứ 2–Thứ 6 nhu cầu cao hơn Thứ 7; Chủ nhật rất thấp (tạo nhiều mẫu `Thấp` tự nhiên).
  - Giờ cao điểm (`07–11h`, `13–17h`) xác suất đặt cao hơn giờ trưa (`11–13h`) và tối (`17–21h`).
  - Phòng có `CoMayChieu = 1` và `LP01`/`LP02` (sức chứa 30–60) có tỷ lệ lấp đầy cao hơn vào giờ hành chính; `LP03` (hội thảo 80 chỗ) tập trung vào một số buổi chiều.
  - Có các slot hoàn toàn trống (`0%`) và phòng không có máy chiếu (`CoMayChieu = 0`, chiếm 8/10 phòng hiện tại).

---

## 6. Cách Chia Train / Test
- Chia theo **mốc thời gian (Time-based Split)**:
  - **Train:** Tuần 5 → Tuần 16 (~75% mẫu huấn luyện).
  - **Test:** Tuần 17 → Tuần 20 (~25% mẫu kiểm tra).
- Kiểm tra tự động sau khi chia: tập Test bắt buộc phải có cả hai nhãn `true` (`Cao`) và `false` (`Thấp`).

---

## 7. Rủi ro Data Leakage & Biện pháp Ngăn chặn

| Nguy cơ Data Leakage | Biện pháp xử lý |
|---|---|
| Dùng `TyLeSuDung` của chính tuần $t$ làm đặc trưng `TyLeSuDungLichSu` cho tuần $t$ | `TyLeSuDungLichSu` của tuần $t$ **chỉ tính từ tuần $1 \dots t-1$** (không nhìn thấy tuần $t$ hay tuần $> t$). |
| Chia Train/Test ngẫu nhiên làm dữ liệu tuần tương lai (tuần 20) lọt vào Train dự đoán tuần quá khứ (tuần 6) | Chia chặt theo **mốc thời gian**: Train = tuần 5–16, Test = tuần 17–20. |
| Dùng `MaLoai` dạng số nguyên (`1, 2, 3`) khiến cây quyết định hiểu nhầm thứ tự | Dùng `LoaiPhong` chuỗi (`LP01`, `LP02`, `LP03`) + `OneHotEncoding` trong ML.NET. |

---

## 8. Các Vấn đề Cần xử lý Trước khi Lập trình
1. **Khớp schema thực tế:** Schema 10 bảng hiện tại đã đáp ứng đủ 6 đặc trưng mà **không cần sửa bảng SQL**.
2. **Phòng bảo trì trong dữ liệu test:** Trên DB local hiện cả 10 phòng đều `HoatDong` (khác với seed gốc `C201` là `BaoTri`). Bộ truy vấn lọc `Where(p => p.TrangThai == "HoatDong")` sẽ tự động loại bỏ phòng bảo trì khi có phòng chuyển sang `BaoTri`.
3. **Cài gói NuGet ML.NET cho `SpaceBook.API` (.NET 6):** Chưa cài `Microsoft.ML` và `Microsoft.ML.FastTree`; cần chọn phiên bản tương thích `net6.0` (ví dụ `2.0.1` hoặc `3.0.1`) ở bước lập trình tiếp theo.
