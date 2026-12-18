using System.Net;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using SpaceBook.Web.Helpers;
using SpaceBook.Web.Models;

namespace SpaceBook.Web.Controllers;

public class AnalyticsController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public AnalyticsController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    private static async Task<string> ReadApiMessageAsync(HttpResponseMessage response, string fallback)
    {
        try
        {
            var body = await response.Content.ReadAsStringAsync();
            if (string.IsNullOrWhiteSpace(body)) return fallback;
            using var doc = JsonDocument.Parse(body);
            if (doc.RootElement.TryGetProperty("message", out var msg) && !string.IsNullOrWhiteSpace(msg.GetString()))
                return msg.GetString()!;
        }
        catch { }
        return fallback;
    }

    public async Task<IActionResult> Index(
        DateTime? fromDate,
        DateTime? toDate,
        int? maToa,
        string groupBy = "month",
        string? aiToa = null,
        string? aiNgay = null,
        string? aiMucDo = null,
        int aiPage = 1)
    {
        var role = HttpContext.Session.GetString("Role");
        if (role != "Admin" && role != "Manager")
            return RedirectToAction("Index", "Dashboard");

        ViewData["Title"] = "Báo cáo thống kê";
        ViewBag.FromDate = fromDate?.ToString("yyyy-MM-dd") ?? "";
        ViewBag.ToDate = toDate?.ToString("yyyy-MM-dd") ?? "";
        ViewBag.MaToa = maToa;
        ViewBag.GroupBy = groupBy;
        ViewBag.IsAdmin = role == "Admin";
        ViewBag.AiToa = aiToa ?? "";
        ViewBag.AiNgay = aiNgay ?? "";
        ViewBag.AiMucDo = aiMucDo ?? "";
        ViewBag.AiPage = aiPage < 1 ? 1 : aiPage;

        var client = _httpClientFactory.CreateClient("SpaceBookAPI");
        client.AddJwtToken(HttpContext.Session);

        try
        {
            var buildingsTask = client.GetFromJsonAsync<List<ToaNhaDto>>("api/catalog/toanha");

            var queryParts = new List<string> { $"groupBy={Uri.EscapeDataString(groupBy)}" };
            if (fromDate.HasValue) queryParts.Add($"fromDate={fromDate.Value:yyyy-MM-dd}");
            if (toDate.HasValue) queryParts.Add($"toDate={toDate.Value:yyyy-MM-dd}");
            if (maToa.HasValue && maToa.Value > 0) queryParts.Add($"maToa={maToa.Value}");

            var res = await client.GetAsync($"api/analytics/overview?{string.Join("&", queryParts)}");
            ViewBag.Buildings = await buildingsTask ?? new List<ToaNhaDto>();

            if (res.StatusCode == HttpStatusCode.Unauthorized)
            {
                HttpContext.Session.Clear();
                return RedirectToAction("Login", "Auth");
            }

            AnalyticsOverviewDto model;
            if (!res.IsSuccessStatusCode)
            {
                TempData["Error"] = await ReadApiMessageAsync(res, "Không thể tải dữ liệu báo cáo thống kê.");
                model = new AnalyticsOverviewDto();
            }
            else
            {
                model = await res.Content.ReadFromJsonAsync<AnalyticsOverviewDto>() ?? new AnalyticsOverviewDto();
            }

            // Chỉ Admin mới được gọi API dự báo AI
            if (role == "Admin")
            {
                try
                {
                    var aiRes = await client.GetAsync("api/ai/forecast");
                    if (aiRes.StatusCode == HttpStatusCode.Unauthorized)
                    {
                        HttpContext.Session.Clear();
                        return RedirectToAction("Login", "Auth");
                    }

                    if (aiRes.IsSuccessStatusCode)
                    {
                        model.AiForecast = await aiRes.Content.ReadFromJsonAsync<AiForecastResponseDto>();
                    }
                    else
                    {
                        model.AiError = await ReadApiMessageAsync(aiRes, "Không thể tải kết quả dự báo AI.");
                    }
                }
                catch
                {
                    model.AiError = "Không thể kết nối tới dịch vụ AI dự báo.";
                }
            }

            return View(model);
        }
        catch
        {
            ViewBag.Buildings = new List<ToaNhaDto>();
            TempData["Error"] = "Không thể kết nối tới máy chủ API.";
            return View(new AnalyticsOverviewDto());
        }
    }

    [HttpGet]
    public async Task<IActionResult> Export(DateTime? fromDate, DateTime? toDate, int? maToa, string groupBy = "month")
    {
        var role = HttpContext.Session.GetString("Role");
        if (role != "Admin" && role != "Manager") return RedirectToAction("Index", "Dashboard");

        var client = _httpClientFactory.CreateClient("SpaceBookAPI");
        client.AddJwtToken(HttpContext.Session);
        var query = new List<string> { $"groupBy={Uri.EscapeDataString(groupBy)}" };
        if (fromDate.HasValue) query.Add($"fromDate={fromDate.Value:yyyy-MM-dd}");
        if (toDate.HasValue) query.Add($"toDate={toDate.Value:yyyy-MM-dd}");
        if (maToa.HasValue && maToa.Value > 0) query.Add($"maToa={maToa.Value}");

        var response = await client.GetAsync($"api/analytics/overview?{string.Join("&", query)}");
        if (!response.IsSuccessStatusCode)
        {
            TempData["Error"] = await ReadApiMessageAsync(response, "Không thể xuất dữ liệu thống kê.");
            return RedirectToAction(nameof(Index), new { fromDate, toDate, maToa, groupBy });
        }

        var data = await response.Content.ReadFromJsonAsync<AnalyticsOverviewDto>() ?? new();
        var csv = new StringBuilder("Loại dữ liệu,Nhãn,Số lượt,Giờ đã duyệt\r\n");
        foreach (var item in data.Timeline)
            csv.AppendLine(string.Join(",", Csv("Timeline"), Csv(item.Label), item.Count, ""));
        foreach (var item in data.TopRooms)
            csv.AppendLine(string.Join(",", Csv("Phòng"), Csv($"{item.KyHieu} - {item.TenPhong}"), item.BookingCount, item.ApprovedHours.ToString("0.##")));
        csv.AppendLine();
        csv.AppendLine($"Tỷ lệ sử dụng,,,{data.UtilizationRatePercent:0.##}%");
        return File(Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(csv.ToString())).ToArray(), "text/csv", "analytics.csv");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> TrainAi(DateTime? fromDate, DateTime? toDate, int? maToa, string groupBy = "month")
    {
        var role = HttpContext.Session.GetString("Role");
        if (role != "Admin")
        {
            TempData["Error"] = "Chỉ Quản trị viên (Admin) mới có quyền huấn luyện mô hình AI.";
            return RedirectToAction("Index", "Dashboard");
        }

        var client = _httpClientFactory.CreateClient("SpaceBookAPI");
        client.AddJwtToken(HttpContext.Session);

        try
        {
            var res = await client.PostAsync("api/ai/train", null);
            if (res.StatusCode == HttpStatusCode.Unauthorized)
            {
                HttpContext.Session.Clear();
                return RedirectToAction("Login", "Auth");
            }

            if (!res.IsSuccessStatusCode)
            {
                TempData["Error"] = await ReadApiMessageAsync(res, "Huấn luyện mô hình AI thất bại.");
            }
            else
            {
                var trainResult = await res.Content.ReadFromJsonAsync<AiTrainResponseDto>();
                if (trainResult != null)
                {
                    TempData["Success"] = $"Huấn luyện mô hình ML.NET FastTree thành công! Accuracy: {(trainResult.Accuracy * 100):0.##}% (Train: {trainResult.TrainCount}, Test: {trainResult.TestCount}).";
                }
                else
                {
                    TempData["Success"] = "Huấn luyện mô hình AI thành công!";
                }
            }
        }
        catch
        {
            TempData["Error"] = "Lỗi kết nối khi gọi API huấn luyện mô hình AI.";
        }

        return RedirectToAction("Index", new
        {
            fromDate = fromDate?.ToString("yyyy-MM-dd"),
            toDate = toDate?.ToString("yyyy-MM-dd"),
            maToa,
            groupBy
        });
    }

    private static string Csv(string? value) => $"\"{(value ?? string.Empty).Replace("\"", "\"\"")}\"";
}
