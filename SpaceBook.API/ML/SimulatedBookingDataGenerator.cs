namespace SpaceBook.API.ML;

public static class SimulatedBookingDataGenerator
{
    public static readonly int[] Slots = { 7, 9, 11, 13, 15, 17, 19 };
    public const int DefaultSeed = 42;
    private const int TotalWeeks = 20;
    private const int HistoryInitWeeks = 4;
    private const int TrainEndWeek = 16;

    public static SimulatedDatasetResult Generate(IReadOnlyList<RoomFeatureMetadata> activeRooms, int seed = DefaultSeed)
    {
        if (activeRooms == null || activeRooms.Count == 0)
            throw new InvalidOperationException("Không có phòng đang hoạt động để sinh dữ liệu huấn luyện.");

        var rng = new Random(seed);
        var result = new SimulatedDatasetResult
        {
            Seed = seed,
            DataSourceNote = $"Dữ liệu mô phỏng có kiểm soát 20 tuần (Seed={seed}) dựa trên danh mục {activeRooms.Count} phòng hoạt động thực tế trong SQL Server; không ghi vào bảng nghiệp vụ."
        };

        // Lưu lịch sử tỷ lệ sử dụng qua từng tuần cho mỗi (MaPhong, Thu, KhungGio)
        var historyMap = new Dictionary<(int MaPhong, int Thu, int KhungGio), List<float>>();

        foreach (var room in activeRooms)
        {
            for (int day = 1; day <= 7; day++)
            {
                foreach (var slot in Slots)
                    historyMap[(room.MaPhong, day, slot)] = new List<float>();
            }
        }

        for (int week = 1; week <= TotalWeeks; week++)
        {
            foreach (var room in activeRooms)
            {
                for (int day = 1; day <= 7; day++)
                {
                    foreach (var slot in Slots)
                    {
                        var key = (room.MaPhong, day, slot);
                        var pastRates = historyMap[key];

                        // Chỉ tính lịch sử từ các tuần trước tuần hiện tại (chống Data Leakage)
                        float historicalRate = pastRates.Count > 0 ? pastRates.Average() : 0f;

                        // Tính xác suất/tỷ lệ sử dụng có kiểm soát theo quy luật nghiệp vụ
                        double baseDemand = ComputeDemandScore(room, day, slot);
                        double noise = (rng.NextDouble() * 0.28) - 0.14; // nhiễu [-0.14, +0.14]
                        double effectiveScore = Math.Clamp(baseDemand + noise, 0.0, 1.0);

                        // Quy đổi thành tỷ lệ sử dụng slot 2 giờ (0%, 25%, 50%, 75%, 100%)
                        float weekUsageRate = effectiveScore switch
                        {
                            >= 0.72 => 100f,
                            >= 0.52 => 75f,
                            >= 0.42 => 50f,
                            >= 0.25 => 25f,
                            _ => 0f
                        };

                        bool isHigh = weekUsageRate >= 50f;

                        if (week > HistoryInitWeeks)
                        {
                            var sample = new RoomOccupancyInput
                            {
                                ThuTrongTuan = day,
                                KhungGio = slot,
                                LoaiPhong = room.LoaiPhong,
                                SucChua = room.SucChua,
                                CoMayChieu = room.CoMayChieu ? 1f : 0f,
                                TyLeSuDungLichSu = (float)Math.Round(historicalRate, 2),
                                Label = isHigh
                            };

                            if (week <= TrainEndWeek)
                            {
                                result.TrainData.Add(sample);
                                if (isHigh) result.TrainHighCount++;
                                else result.TrainLowCount++;
                            }
                            else
                            {
                                result.TestData.Add(sample);
                                if (isHigh) result.TestHighCount++;
                                else result.TestLowCount++;
                            }
                        }

                        // Chỉ cập nhật lịch sử SAU khi đã tạo xong mẫu của tuần hiện tại
                        pastRates.Add(weekUsageRate);
                    }
                }
            }
        }

        foreach (var kvp in historyMap)
        {
            // Lấy trung bình 4 tuần cuối (17..20) làm tỷ lệ lịch sử gần nhất phục vụ dự báo tuần tới
            result.LatestHistoricalRates[kvp.Key] = (float)Math.Round(kvp.Value.TakeLast(4).Average(), 2);
        }

        return result;
    }

    private static double ComputeDemandScore(RoomFeatureMetadata room, int day, int slot)
    {
        // 1. Theo thứ trong tuần (1..5 cao, 6 trung bình, 7 rất thấp)
        double dayFactor = day switch
        {
            1 or 2 or 3 or 4 => 0.46,
            5 => 0.40,
            6 => 0.22,
            _ => 0.05
        };

        // 2. Theo khung giờ (07, 09, 13, 15 cao điểm; 11 trưa, 17, 19 thấp điểm)
        double slotFactor = slot switch
        {
            7 or 9 or 13 or 15 => 0.28,
            11 or 17 => -0.10,
            _ => -0.22
        };

        // 3. Theo loại phòng, máy chiếu và sức chứa
        double roomFactor = room.LoaiPhong switch
        {
            "LP01" => 0.08, // Phòng học tiêu chuẩn
            "LP02" => 0.12, // Phòng máy tính
            "LP03" => -0.12, // Phòng hội thảo (chủ yếu buổi chiều)
            _ => 0.0
        };

        if (room.LoaiPhong == "LP03" && (slot == 13 || slot == 15) && day <= 5)
            roomFactor += 0.22;

        if (room.CoMayChieu && day <= 6 && (slot == 7 || slot == 9 || slot == 13 || slot == 15))
            roomFactor += 0.14;

        if (room.SucChua > 65)
            roomFactor -= 0.06;

        return dayFactor + slotFactor + roomFactor;
    }
}
