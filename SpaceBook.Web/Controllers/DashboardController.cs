using Microsoft.AspNetCore.Mvc;
using SpaceBook.Web.Helpers;
using SpaceBook.Web.Models;

namespace SpaceBook.Web.Controllers;

public class DashboardController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public DashboardController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<IActionResult> Index(int weekOffset = 0)
    {
        ViewData["Title"] = "Tổng quan";
        ViewBag.WeekOffset = weekOffset;

        var client = _httpClientFactory.CreateClient("SpaceBookAPI");
        client.AddJwtToken(HttpContext.Session);

        try
        {
            var data = await client.GetFromJsonAsync<DashboardStatsDto>($"api/analytics/dashboard?weekOffset={weekOffset}");
            return View(data ?? new DashboardStatsDto());
        }
        catch
        {
            TempData["Error"] = "Không thể tải dữ liệu thống kê tổng quan từ API.";
            return View(new DashboardStatsDto());
        }
    }
}
