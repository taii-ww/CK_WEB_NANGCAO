namespace SpaceBook.API.DTOs;

public class AiTrainResponseDto
{
    public string Message { get; set; } = string.Empty;
    public string Algorithm { get; set; } = string.Empty;
    public string DataSource { get; set; } = string.Empty;
    public int RandomSeed { get; set; }
    public DateTime TrainedAt { get; set; }
    public double Accuracy { get; set; }
    public double PositivePrecision { get; set; }
    public double PositiveRecall { get; set; }
    public double F1Score { get; set; }
    public double AreaUnderRocCurve { get; set; }
    public int TrainCount { get; set; }
    public int TestCount { get; set; }
    public double TrainHighRatio { get; set; }
    public double TrainLowRatio { get; set; }
    public double TestHighRatio { get; set; }
    public double TestLowRatio { get; set; }
}

public class AiForecastItemDto
{
    public string NgayDuBao { get; set; } = string.Empty;
    public int ThuTrongTuan { get; set; }
    public string TenThu { get; set; } = string.Empty;
    public int MaPhong { get; set; }
    public string KyHieuPhong { get; set; } = string.Empty;
    public string TenPhong { get; set; } = string.Empty;
    public string TenToa { get; set; } = string.Empty;
    public string TenLoaiPhong { get; set; } = string.Empty;
    public int KhungGio { get; set; }
    public string KhungGioLabel { get; set; } = string.Empty;
    public string DuDoanMucDo { get; set; } = string.Empty;
    public double DoTinCayPercent { get; set; }
    public double TyLeLichSuPercent { get; set; }
    public string GoiY { get; set; } = string.Empty;
}

public class AiForecastResponseDto
{
    public bool HasModel { get; set; }
    public string Message { get; set; } = string.Empty;
    public string Algorithm { get; set; } = string.Empty;
    public string DataSource { get; set; } = string.Empty;
    public DateTime? TrainedAt { get; set; }
    public double? Accuracy { get; set; }
    public double? PositivePrecision { get; set; }
    public double? PositiveRecall { get; set; }
    public double? F1Score { get; set; }
    public double? AreaUnderRocCurve { get; set; }
    public int? TrainCount { get; set; }
    public int? TestCount { get; set; }
    public int TotalSlots { get; set; }
    public int HighCount { get; set; }
    public int LowCount { get; set; }
    public List<AiForecastItemDto> Items { get; set; } = new();
}
