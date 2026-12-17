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

    public async Task<IActionResult> Index(DateTime? fromDate, DateTime? toDate, int? maToa, string groupBy = "month")
    {
        var role = HttpContext.Session.GetString("Role");
        if (role != "Admin" && role != "Manager")
            return RedirectToAction("Index", "Dashboard");

        ViewData["Title"] = "Báo cáo thống kê";
        ViewBag.FromDate = fromDate?.ToString("yyyy-MM-dd") ?? "";
        ViewBag.ToDate = toDate?.ToString("yyyy-MM-dd") ?? "";
        ViewBag.MaToa = maToa;
        ViewBag.GroupBy = groupBy;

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

            if (!res.IsSuccessStatusCode)
            {
                TempData["Error"] = "Không thể tải dữ liệu báo cáo thống kê.";
                return View(new AnalyticsOverviewDto());
            }

            var data = await res.Content.ReadFromJsonAsync<AnalyticsOverviewDto>();
            return View(data ?? new AnalyticsOverviewDto());
        }
        catch
        {
            ViewBag.Buildings = new List<ToaNhaDto>();
            TempData["Error"] = "Không thể kết nối tới máy chủ API.";
            return View(new AnalyticsOverviewDto());
        }
    }
}
