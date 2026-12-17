using Microsoft.ML.Data;

namespace SpaceBook.API.ML;

public class RoomOccupancyInput
{
    public float ThuTrongTuan { get; set; }
    public float KhungGio { get; set; }
    public string LoaiPhong { get; set; } = string.Empty;
    public float SucChua { get; set; }
    public float CoMayChieu { get; set; }
    public float TyLeSuDungLichSu { get; set; }

    [ColumnName("Label")]
    public bool Label { get; set; }
}

public class RoomOccupancyPrediction
{
    [ColumnName("PredictedLabel")]
    public bool PredictedLabel { get; set; }

    public float Probability { get; set; }
    public float Score { get; set; }
}

public class RoomFeatureMetadata
{
    public int MaPhong { get; set; }
    public string KyHieu { get; set; } = string.Empty;
    public string TenPhong { get; set; } = string.Empty;
    public string TenToa { get; set; } = string.Empty;
    public string LoaiPhong { get; set; } = string.Empty;
    public string TenLoaiPhong { get; set; } = string.Empty;
    public int SucChua { get; set; }
    public bool CoMayChieu { get; set; }
}

public class SimulatedDatasetResult
{
    public List<RoomOccupancyInput> TrainData { get; set; } = new();
    public List<RoomOccupancyInput> TestData { get; set; } = new();
    public Dictionary<(int MaPhong, int Thu, int KhungGio), float> LatestHistoricalRates { get; set; } = new();
    public int TrainHighCount { get; set; }
    public int TrainLowCount { get; set; }
    public int TestHighCount { get; set; }
    public int TestLowCount { get; set; }
    public int Seed { get; set; }
    public string DataSourceNote { get; set; } = string.Empty;
}

public class ModelMetricsInfo
{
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

public class ForecastSlotResult
{
    public int MaPhong { get; set; }
    public string KyHieuPhong { get; set; } = string.Empty;
    public string TenPhong { get; set; } = string.Empty;
    public string TenToa { get; set; } = string.Empty;
    public string TenLoaiPhong { get; set; } = string.Empty;
    public int ThuTrongTuan { get; set; }
    public int KhungGio { get; set; }
    public string KhungGioLabel { get; set; } = string.Empty;
    public string DuDoanMucDo { get; set; } = string.Empty;
    public double DoTinCayPercent { get; set; }
    public double TyLeLichSuPercent { get; set; }
    public string GoiY { get; set; } = string.Empty;
}

public class ForecastResult
{
    public bool HasModel { get; set; }
    public string Message { get; set; } = string.Empty;
    public ModelMetricsInfo? Metrics { get; set; }
    public List<ForecastSlotResult> Items { get; set; } = new();
}
