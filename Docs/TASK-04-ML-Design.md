# THIẾT KẾ KỸ THUẬT: DỰ ĐOÁN MỨC ĐỘ KÍN PHÒNG (ML.NET `FastTreeBinaryTrainer`)

- **Phạm vi:** Bước 2 – Bước 5 cho chức năng AI của hệ thống SpaceBook (`TASK-04` trong `Docs/Task/Khoa.md`).
- **Thuật toán đã chốt:** ML.NET `FastTreeBinaryTrainer` (Gradient Boosted Decision Trees), thuộc hệ sinh thái `Microsoft.ML` / `Microsoft.ML.FastTree`.
  > **Lưu ý minh bạch:** `FastTree` là thuật toán tăng cường cây quyết định (ensemble nhiều cây), **không phải** cây quyết định đơn lẻ `C4.5`. Báo cáo và giao diện cần ghi rõ thông tin này.

---

## 1. Định nghĩa Nghiệp vụ

- **Đơn vị dự đoán:** Một phòng đang hoạt động (`tbPHONG.TrangThai = 'HoatDong'`) trong một khung giờ cụ thể của một thứ trong tuần: `(MaPhong, ThuTrongTuan, KhungGio)`.
- **Khung giờ hoạt động hợp lệ:** Lấy theo `tbCAIDAT` (`GioMoCua = 07:00`, `GioDongCua = 21:00`), chia thành **7 khung giờ (slot) cố định mỗi ngày** (mỗi slot 2 giờ), không tính thời gian ngoài giờ mở cửa:
  - Ca 1: `07:00 – 09:00` (`KhungGio = 7`)
  - Ca 2: `09:00 – 11:00` (`KhungGio = 9`)
  - Ca 3: `11:00 – 13:00` (`KhungGio = 11`)
  - Ca 4: `13:00 – 15:00` (`KhungGio = 13`)
  - Ca 5: `15:00 – 17:00` (`KhungGio = 15`)
  - Ca 6: `17:00 – 19:00` (`KhungGio = 17`)
  - Ca 7: `19:00 – 21:00` (`KhungGio = 19`)
- **Phạm vi lịch được tính:** Chỉ tính các lịch có `TrangThai = 'DaDuyet'`. Không tính `ChoDuyet`, `TuChoi`, `Huy`.
- **Công thức tỷ lệ sử dụng:**
  $$\text{TyLeSuDung} = \frac{\text{ThoiGianDaDat}}{\text{ThoiGianCoTheDat}} \times 100\%$$
  Trong đó:
  - $\text{ThoiGianCoTheDat}$: Tổng thời lượng của slot trong kỳ quan sát (ví dụ: 1 slot = 2 giờ/tuần; qua $W$ tuần thì $\text{ThoiGianCoTheDat} = W \times 2$ giờ; hoặc trên 1 tuần đơn lẻ = 2 giờ nếu phòng hoạt động).
  - $\text{ThoiGianDaDat}$: Tổng số giờ giao nhau giữa các lịch `DaDuyet` của phòng đó với khung giờ đang xét.
- **Quy ước nhãn phân loại nhị phân (`Label`):**
  - `Cao` (`true`): `TyLeSuDung >= 50%`
  - `Thấp` (`false`): `TyLeSuDung < 50%`

---

## 2. Cấu trúc Dữ liệu & Đặc trưng Đầu vào

### 2.1. Sáu đặc trưng đầu vào (`RoomOccupancyInput`)
1. `ThuTrongTuan` (`float`): Giá trị `1` (Thứ 2) đến `7` (Chủ nhật).
2. `KhungGio` (`float`): Giờ bắt đầu của slot (`7, 9, 11, 13, 15, 17, 19`).
3. `LoaiPhong` (`string`): Ký hiệu/tên loại phòng từ `tbLOAIPHONG` (ví dụ `"LP01"`, `"LP02"`, `"LP03"`). **Xử lý bằng `OneHotEncoding`** để không biến loại phòng thành đại lượng số liên tục.
4. `SucChua` (`float`): Sức chứa của phòng (`tbPHONG.SucChua`).
5. `CoMayChieu` (`float`): `1` nếu phòng có gán thiết bị máy chiếu (`TB01` trong `tbPHONG_THIETBI`), ngược lại `0`.
6. `TyLeSuDungLichSu` (`float`): Tỷ lệ sử dụng (%) trong quá khứ của chính phòng/khung giờ/thứ đó **trước thời điểm dự đoán**.

### 2.2. Chống rò rỉ dữ liệu (Data Leakage)
- Khi tạo mẫu cho **tuần thứ $t$**:
  - `TyLeSuDungLichSu` chỉ được tính từ các tuần **$1 \dots t-1$** (hoặc cửa sổ trượt 4 tuần trước $t$).
  - Tuyệt đối **không** dùng dữ liệu của chính tuần $t$ hoặc các tuần $> t$ để tính `TyLeSuDungLichSu`.
  - Nhãn `Label` của tuần $t$ được xác định độc lập từ trạng thái lấp đầy của tuần $t$.
- Khi dự báo cho **tuần tới** (`GET /api/ai/forecast`):
  - `TyLeSuDungLichSu` lấy từ dữ liệu lịch sử đã có trước tuần tới (từ `tbLICHDAT` thật nếu đủ, hoặc kết hợp profile lịch sử mô phỏng đã ghi nhận).

---

## 3. Thiết kế Bộ Dữ liệu Mô phỏng Có kiểm soát

- **Nguyên tắc:**
  - Giữ nguyên hoàn toàn dữ liệu thật trong SQL Server `dbQUANLYPHONG`.
  - **Không chèn** dữ liệu mô phỏng vào `tbLICHDAT` hay bất kỳ bảng nghiệp vụ nào.
  - Dữ liệu mô phỏng được sinh trong bộ nhớ bởi `SimulatedBookingDataGenerator` (đọc danh sách phòng + loại phòng + máy chiếu thật từ `AppDbContext`) với **`Random(Seed = 42)` cố định** để tái tạo cùng một bộ dữ liệu ở mọi lần chạy.
  - Nguồn dữ liệu mô phỏng được ghi rõ trong metadata huấn luyện và hiển thị trên UI/báo cáo.
- **Quy mô dự kiến:**
  - Mô phỏng **20 tuần** liên tiếp (tuần 1–4 dùng làm lịch sử khởi tạo cho `TyLeSuDungLichSu`, tuần 5–20 dùng làm mẫu huấn luyện & kiểm thử: $16 \times 9 \text{ phòng hoạt động} \times 7 \text{ ngày} \times 7 \text{ ca} \approx 7.056$ mẫu).
- **Quy luật sinh có kiểm soát (tạo sự phân hóa rõ rệt giữa `Cao` và `Thấp`):**
  - **Thứ trong tuần:** Thứ 2–Thứ 6 có hệ số nhu cầu cao (`0.65–0.85`), Thứ 7 trung bình (`0.35`), Chủ nhật thấp (`0.10`).
  - **Khung giờ:** Ca sáng (`7, 9`) và ca chiều (`13, 15`) là giờ cao điểm (`+0.20`); ca trưa (`11`) và tối (`17, 19`) thấp điểm (`-0.25`).
  - **Loại phòng & Máy chiếu:** Phòng học (`LP01`) và Phòng máy (`LP02`) có máy chiếu (`CoMayChieu = 1`) được đặt thường xuyên hơn vào giờ hành chính; Phòng hội thảo lớn (`LP03`, `SucChua >= 80`) ít lấp đầy hơn vào buổi sáng thường nhưng cao hơn ở một số khung giờ chiều.
  - Kết hợp nhiễu có kiểm soát ($\pm 0.12$) để đảm bảo hai lớp `Cao` và `Thấp` phân bố thực tế, không bị tách cứng 100% phi thực tế.

---

## 4. Pipeline ML.NET, Chia Train/Test và Đánh giá

### 4.1. Chia tập Train / Test
- Chia theo **mốc thời gian (Time-based Split)**:
  - **Training set (~80%):** Tuần 5 đến Tuần 16.
  - **Testing set (~20%):** Tuần 17 đến Tuần 20.
- Kiểm tra ràng buộc: đảm bảo cả 2 lớp `Cao` (`true`) và `Thấp` (`false`) đều tồn tại trong tập Test trước khi đánh giá.

### 4.2. Pipeline ML.NET
```csharp
var pipeline = mlContext.Transforms.Categorical.OneHotEncoding(
        outputColumnName: "LoaiPhongEncoded",
        inputColumnName: nameof(RoomOccupancyInput.LoaiPhong))
    .Append(mlContext.Transforms.Concatenate(
        "Features",
        nameof(RoomOccupancyInput.ThuTrongTuan),
        nameof(RoomOccupancyInput.KhungGio),
        "LoaiPhongEncoded",
        nameof(RoomOccupancyInput.SucChua),
        nameof(RoomOccupancyInput.CoMayChieu),
        nameof(RoomOccupancyInput.TyLeSuDungLichSu)))
    .Append(mlContext.BinaryClassification.Trainers.FastTree(
        labelColumnName: nameof(RoomOccupancyInput.Label),
        featureColumnName: "Features",
        numberOfLeaves: 20,
        numberOfTrees: 100,
        minimumExampleCountPerLeaf: 10,
        learningRate: 0.2));
```

### 4.3. Chỉ số Đánh giá & Ý nghĩa
Đánh giá trên tập Test bằng `mlContext.BinaryClassification.Evaluate(predictions)`:
- **Accuracy:** Tỷ lệ dự đoán đúng trên toàn bộ tập Test.
- **Precision (`PositivePrecision`):** Trong các khung giờ được dự đoán là `Cao`, bao nhiêu % thực sự `Cao` (giảm báo động giả).
- **Recall (`PositiveRecall`):** Trong các khung giờ thực sự `Cao`, mô hình phát hiện đúng được bao nhiêu % (tránh bỏ sót giờ cao điểm cần chuẩn bị phòng/thiết bị).
- **F1-Score:** Trung bình điều hòa giữa Precision và Recall.
- **AUC (`AreaUnderRocCurve`):** Khả năng phân tách giữa 2 lớp `Cao` và `Thấp` trên các ngưỡng xác suất.
> **Lưu ý:** Các chỉ số này phản ánh hiệu năng trên **dữ liệu mô phỏng có kiểm soát**, chưa đại diện cho độ chính xác trên dữ liệu vận hành thực tế nhiều năm của nhà trường.

---

## 5. Thiết kế Kiến trúc & Cấu trúc File Dự kiến

Không đặt logic ML.NET trong Controller; tách thành các lớp riêng biệt:

- **Gói NuGet bổ sung cho `SpaceBook.API` (tương thích `.NET 6`):**
  - `Microsoft.ML` (bản `2.0.1` hoặc `3.0.1` tương thích `net6.0`)
  - `Microsoft.ML.FastTree` (cùng phiên bản với `Microsoft.ML`)
- **Cấu trúc file:**
  1. `SpaceBook.API/ML/RoomOccupancyModels.cs`: `RoomOccupancyInput`, `RoomOccupancyPrediction`, `ModelMetricsInfo`.
  2. `SpaceBook.API/ML/SimulatedBookingDataGenerator.cs`: Sinh dữ liệu mô phỏng có kiểm soát với seed cố định, không ghi vào DB thật.
  3. `SpaceBook.API/Services/IRoomForecastService.cs` & `SpaceBook.API/Services/RoomForecastService.cs`:
     - `TrainAsync()`: sinh/nạp dữ liệu, chia Train/Test, train `FastTree`, đánh giá metrics, lưu `MLModels/room-occupancy-model.zip` + `MLModels/model-metrics.json`.
     - `GetForecastAsync()`: nạp mô hình `.zip` (nếu chưa có -> trả trạng thái `HasModel = false`), dự đoán các khung giờ của **tuần tới** cho các phòng hoạt động.
  4. `SpaceBook.API/MLModels/`: lưu `room-occupancy-model.zip` và `model-metrics.json`.
  5. `SpaceBook.API/DTOs/AiDTOs.cs`: `AiTrainResponseDto`, `AiForecastItemDto`, `AiForecastResponseDto`.
  6. `SpaceBook.API/Controllers/AiController.cs`:
     - `[Authorize(Roles = "Admin")]`
     - `POST /api/ai/train`
     - `GET /api/ai/forecast`

---

## 6. Rủi ro & Phương án Xử lý

| Rủi ro | Phương án xử lý |
|---|---|
| Gọi `GET /api/ai/forecast` khi chưa từng huấn luyện (chưa có `.zip`) | Trả `HasModel = false` kèm thông báo rõ ràng; UI hiển thị trạng thái chưa có mô hình và hướng dẫn Admin bấm "Huấn luyện lại". |
| `PredictionEngine` không thread-safe khi có nhiều request đồng thời | Dùng `SemaphoreSlim` bảo vệ quá trình train/ghi file `.zip` và tạo `PredictionEngine` cục bộ theo scope dự đoán (hoặc đồng bộ hóa). |
| Rò rỉ dữ liệu (Data Leakage) | Tính `TyLeSuDungLichSu` chỉ từ các tuần trước tuần $t$ và chia Train/Test theo thời gian. |
| Nhầm lẫn `FastTree` là `C4.5` | Ghi rõ trong tài liệu thiết kế, API response (`Algorithm = "ML.NET FastTreeBinaryTrainer (Gradient Boosted Decision Trees)"`) và UI. |
