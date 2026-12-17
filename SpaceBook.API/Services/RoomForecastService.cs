using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.ML;
using SpaceBook.API.ML;
using SpaceBook.API.Models;

namespace SpaceBook.API.Services;

public class RoomForecastService : IRoomForecastService
{
    private static readonly SemaphoreSlim ModelLock = new(1, 1);

    private readonly AppDbContext _context;
    private readonly string _modelsDir;
    private readonly string _modelPath;
    private readonly string _metricsPath;

    public RoomForecastService(AppDbContext context, IWebHostEnvironment env)
    {
        _context = context;
        _modelsDir = Path.Combine(env.ContentRootPath, "MLModels");
        _modelPath = Path.Combine(_modelsDir, "room-occupancy-model.zip");
        _metricsPath = Path.Combine(_modelsDir, "model-metrics.json");
    }

    private async Task<List<RoomFeatureMetadata>> LoadActiveRoomsAsync(CancellationToken cancellationToken)
    {
        return await _context.TbPhongs
            .AsNoTracking()
            .Where(p => p.TrangThai == "HoatDong")
            .OrderBy(p => p.KyHieu)
            .Select(p => new RoomFeatureMetadata
            {
                MaPhong = p.MaPhong,
                KyHieu = p.KyHieu,
                TenPhong = p.TenPhong,
                TenToa = p.MaToaNavigation.TenToa,
                LoaiPhong = p.MaLoaiNavigation.KyHieu,
                TenLoaiPhong = p.MaLoaiNavigation.TenLoai,
                SucChua = p.SucChua,
                CoMayChieu = p.TbPhongThietbis.Any(pt =>
                    pt.SoLuong > 0 &&
                    (pt.MaTbNavigation.KyHieu == "TB01" || pt.MaTbNavigation.TenTb.Contains("Máy chiếu")))
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<ModelMetricsInfo> TrainAsync(CancellationToken cancellationToken = default)
    {
        var activeRooms = await LoadActiveRoomsAsync(cancellationToken);
        if (activeRooms.Count == 0)
            throw new InvalidOperationException("Không có phòng đang hoạt động trong CSDL để huấn luyện mô hình.");

        var dataset = SimulatedBookingDataGenerator.Generate(activeRooms, SimulatedBookingDataGenerator.DefaultSeed);

        if (dataset.TrainData.Count == 0 || dataset.TestData.Count == 0)
            throw new InvalidOperationException("Không đủ dữ liệu Train/Test để huấn luyện mô hình.");

        if (dataset.TestHighCount == 0 || dataset.TestLowCount == 0)
            throw new InvalidOperationException("Tập kiểm tra (Testing) không có đủ cả hai nhãn Cao và Thấp.");

        var mlContext = new MLContext(seed: SimulatedBookingDataGenerator.DefaultSeed);

        var trainView = mlContext.Data.LoadFromEnumerable(dataset.TrainData);
        var testView = mlContext.Data.LoadFromEnumerable(dataset.TestData);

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

        var model = pipeline.Fit(trainView);
        var predictions = model.Transform(testView);
        var eval = mlContext.BinaryClassification.Evaluate(predictions, labelColumnName: nameof(RoomOccupancyInput.Label));

        var metrics = new ModelMetricsInfo
        {
            Algorithm = "ML.NET FastTreeBinaryTrainer (Gradient Boosted Decision Trees)",
            DataSource = dataset.DataSourceNote,
            RandomSeed = dataset.Seed,
            TrainedAt = DateTime.Now,
            Accuracy = Math.Round(eval.Accuracy, 4),
            PositivePrecision = Math.Round(double.IsNaN(eval.PositivePrecision) ? 0 : eval.PositivePrecision, 4),
            PositiveRecall = Math.Round(double.IsNaN(eval.PositiveRecall) ? 0 : eval.PositiveRecall, 4),
            F1Score = Math.Round(double.IsNaN(eval.F1Score) ? 0 : eval.F1Score, 4),
            AreaUnderRocCurve = Math.Round(double.IsNaN(eval.AreaUnderRocCurve) ? 0 : eval.AreaUnderRocCurve, 4),
            TrainCount = dataset.TrainData.Count,
            TestCount = dataset.TestData.Count,
            TrainHighRatio = Math.Round(dataset.TrainHighCount * 100.0 / dataset.TrainData.Count, 2),
            TrainLowRatio = Math.Round(dataset.TrainLowCount * 100.0 / dataset.TrainData.Count, 2),
            TestHighRatio = Math.Round(dataset.TestHighCount * 100.0 / dataset.TestData.Count, 2),
            TestLowRatio = Math.Round(dataset.TestLowCount * 100.0 / dataset.TestData.Count, 2)
        };

        await ModelLock.WaitAsync(cancellationToken);
        try
        {
            Directory.CreateDirectory(_modelsDir);
            mlContext.Model.Save(model, trainView.Schema, _modelPath);

            var json = JsonSerializer.Serialize(metrics, new JsonSerializerOptions { WriteIndented = true });
            await File.WriteAllTextAsync(_metricsPath, json, cancellationToken);
        }
        finally
        {
            ModelLock.Release();
        }

        return metrics;
    }

    public async Task<ForecastResult> GetForecastAsync(CancellationToken cancellationToken = default)
    {
        if (!File.Exists(_modelPath))
        {
            return new ForecastResult
            {
                HasModel = false,
                Message = "Chưa có mô hình dự báo được huấn luyện. Vui lòng huấn luyện mô hình trước."
            };
        }

        var activeRooms = await LoadActiveRoomsAsync(cancellationToken);
        if (activeRooms.Count == 0)
        {
            return new ForecastResult
            {
                HasModel = false,
                Message = "Không có phòng đang hoạt động để dự báo."
            };
        }

        // Lấy lịch sử gần nhất (dữ liệu mô phỏng tái lập hoặc lịch đã duyệt thật nếu có)
        var dataset = SimulatedBookingDataGenerator.Generate(activeRooms, SimulatedBookingDataGenerator.DefaultSeed);

        ITransformer model;
        ModelMetricsInfo? metrics = null;

        await ModelLock.WaitAsync(cancellationToken);
        try
        {
            if (!File.Exists(_modelPath))
            {
                return new ForecastResult
                {
                    HasModel = false,
                    Message = "Chưa có mô hình dự báo được huấn luyện. Vui lòng huấn luyện mô hình trước."
                };
            }

            var mlContext = new MLContext(seed: SimulatedBookingDataGenerator.DefaultSeed);
            try
            {
                model = mlContext.Model.Load(_modelPath, out _);
            }
            catch
            {
                return new ForecastResult
                {
                    HasModel = false,
                    Message = "Tệp mô hình dự báo bị hỏng hoặc không tương thích. Vui lòng huấn luyện lại mô hình."
                };
            }

            if (File.Exists(_metricsPath))
            {
                try
                {
                    var metricsJson = await File.ReadAllTextAsync(_metricsPath, cancellationToken);
                    metrics = JsonSerializer.Deserialize<ModelMetricsInfo>(metricsJson);
                }
                catch
                {
                    metrics = null;
                }
            }

            using var predEngine = mlContext.Model.CreatePredictionEngine<RoomOccupancyInput, RoomOccupancyPrediction>(model);

            var items = new List<ForecastSlotResult>();
            foreach (var room in activeRooms)
            {
                for (int day = 1; day <= 7; day++)
                {
                    foreach (var slot in SimulatedBookingDataGenerator.Slots)
                    {
                        var histRate = dataset.LatestHistoricalRates.GetValueOrDefault((room.MaPhong, day, slot), 0f);
                        var input = new RoomOccupancyInput
                        {
                            ThuTrongTuan = day,
                            KhungGio = slot,
                            LoaiPhong = room.LoaiPhong,
                            SucChua = room.SucChua,
                            CoMayChieu = room.CoMayChieu ? 1f : 0f,
                            TyLeSuDungLichSu = histRate
                        };

                        var prediction = predEngine.Predict(input);
                        double confidence = prediction.PredictedLabel
                            ? Math.Round(prediction.Probability * 100.0, 1)
                            : Math.Round((1.0 - prediction.Probability) * 100.0, 1);

                        items.Add(new ForecastSlotResult
                        {
                            MaPhong = room.MaPhong,
                            KyHieuPhong = room.KyHieu,
                            TenPhong = room.TenPhong,
                            TenToa = room.TenToa,
                            TenLoaiPhong = room.TenLoaiPhong,
                            ThuTrongTuan = day,
                            KhungGio = slot,
                            KhungGioLabel = $"{slot:00}:00 - {slot + 2:00}:00",
                            DuDoanMucDo = prediction.PredictedLabel ? "Cao" : "Thấp",
                            DoTinCayPercent = confidence,
                            TyLeLichSuPercent = histRate,
                            GoiY = prediction.PredictedLabel
                                ? (room.CoMayChieu ? "Nhu cầu cao · Kiểm tra sẵn sàng máy chiếu" : "Nhu cầu cao · Cân nhắc điều phối phòng dự phòng")
                                : "Nhu cầu thấp · Có thể xếp lịch bổ sung"
                        });
                    }
                }
            }

            return new ForecastResult
            {
                HasModel = true,
                Message = "Dự báo mức độ kín phòng tuần tới thành công.",
                Metrics = metrics,
                Items = items
            };
        }
        finally
        {
            ModelLock.Release();
        }
    }
}
