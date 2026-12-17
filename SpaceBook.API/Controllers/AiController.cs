using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SpaceBook.API.DTOs;
using SpaceBook.API.Services;

namespace SpaceBook.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class AiController : ControllerBase
{
    private readonly IRoomForecastService _forecastService;

    public AiController(IRoomForecastService forecastService)
    {
        _forecastService = forecastService;
    }

    private static DateTime GetNextMonday(DateTime date)
    {
        int diff = (7 + (date.DayOfWeek - DayOfWeek.Monday)) % 7;
        var thisMonday = date.Date.AddDays(-diff);
        return thisMonday.AddDays(7);
    }

    private static string GetDayName(int thuTrongTuan) => thuTrongTuan switch
    {
        1 => "Thứ 2",
        2 => "Thứ 3",
        3 => "Thứ 4",
        4 => "Thứ 5",
        5 => "Thứ 6",
        6 => "Thứ 7",
        7 => "Chủ nhật",
        _ => $"Thứ {thuTrongTuan}"
    };

    [HttpPost("train")]
    public async Task<IActionResult> Train(CancellationToken cancellationToken)
    {
        try
        {
            var metrics = await _forecastService.TrainAsync(cancellationToken);

            return Ok(new AiTrainResponseDto
            {
                Message = "Huấn luyện mô hình ML.NET FastTree thành công.",
                Algorithm = metrics.Algorithm,
                DataSource = metrics.DataSource,
                RandomSeed = metrics.RandomSeed,
                TrainedAt = metrics.TrainedAt,
                Accuracy = metrics.Accuracy,
                PositivePrecision = metrics.PositivePrecision,
                PositiveRecall = metrics.PositiveRecall,
                F1Score = metrics.F1Score,
                AreaUnderRocCurve = metrics.AreaUnderRocCurve,
                TrainCount = metrics.TrainCount,
                TestCount = metrics.TestCount,
                TrainHighRatio = metrics.TrainHighRatio,
                TrainLowRatio = metrics.TrainLowRatio,
                TestHighRatio = metrics.TestHighRatio,
                TestLowRatio = metrics.TestLowRatio
            });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("forecast")]
    public async Task<IActionResult> Forecast(CancellationToken cancellationToken)
    {
        var result = await _forecastService.GetForecastAsync(cancellationToken);

        if (!result.HasModel)
        {
            return Ok(new AiForecastResponseDto
            {
                HasModel = false,
                Message = result.Message,
                Algorithm = "ML.NET FastTreeBinaryTrainer (Gradient Boosted Decision Trees)"
            });
        }

        var nextMonday = GetNextMonday(DateTime.Now);
        var items = result.Items.Select(x => new AiForecastItemDto
        {
            NgayDuBao = nextMonday.AddDays(x.ThuTrongTuan - 1).ToString("yyyy-MM-dd"),
            ThuTrongTuan = x.ThuTrongTuan,
            TenThu = GetDayName(x.ThuTrongTuan),
            MaPhong = x.MaPhong,
            KyHieuPhong = x.KyHieuPhong,
            TenPhong = x.TenPhong,
            TenToa = x.TenToa,
            TenLoaiPhong = x.TenLoaiPhong,
            KhungGio = x.KhungGio,
            KhungGioLabel = x.KhungGioLabel,
            DuDoanMucDo = x.DuDoanMucDo,
            DoTinCayPercent = x.DoTinCayPercent,
            TyLeLichSuPercent = x.TyLeLichSuPercent,
            GoiY = x.GoiY
        }).ToList();

        return Ok(new AiForecastResponseDto
        {
            HasModel = true,
            Message = result.Message,
            Algorithm = result.Metrics?.Algorithm ?? "ML.NET FastTreeBinaryTrainer (Gradient Boosted Decision Trees)",
            DataSource = result.Metrics?.DataSource ?? "Dữ liệu mô phỏng có kiểm soát (Seed=42).",
            TrainedAt = result.Metrics?.TrainedAt,
            Accuracy = result.Metrics?.Accuracy,
            PositivePrecision = result.Metrics?.PositivePrecision,
            PositiveRecall = result.Metrics?.PositiveRecall,
            F1Score = result.Metrics?.F1Score,
            AreaUnderRocCurve = result.Metrics?.AreaUnderRocCurve,
            TrainCount = result.Metrics?.TrainCount,
            TestCount = result.Metrics?.TestCount,
            TotalSlots = items.Count,
            HighCount = items.Count(x => x.DuDoanMucDo == "Cao"),
            LowCount = items.Count(x => x.DuDoanMucDo == "Thấp"),
            Items = items
        });
    }
}
