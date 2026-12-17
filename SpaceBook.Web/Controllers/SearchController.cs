using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using SpaceBook.Web.Helpers;
using SpaceBook.Web.Models;

namespace SpaceBook.Web.Controllers;

public class SearchController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public SearchController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public static string Query(RoomSearchCriteria c)
    {
        var parts = new List<string>();
        if (!string.IsNullOrWhiteSpace(c.Ngay)) parts.Add($"Ngay={Uri.EscapeDataString(c.Ngay)}");
        if (!string.IsNullOrWhiteSpace(c.GioBatDau)) parts.Add($"GioBatDau={Uri.EscapeDataString(c.GioBatDau)}");
        if (!string.IsNullOrWhiteSpace(c.GioKetThuc)) parts.Add($"GioKetThuc={Uri.EscapeDataString(c.GioKetThuc)}");
        if (c.SoNguoi.HasValue && c.SoNguoi.Value > 0) parts.Add($"SoNguoi={c.SoNguoi.Value}");
        if (c.MaToa.HasValue && c.MaToa.Value > 0) parts.Add($"MaToa={c.MaToa.Value}");
        if (c.MaLoai.HasValue && c.MaLoai.Value > 0) parts.Add($"MaLoai={c.MaLoai.Value}");
        if (!string.IsNullOrWhiteSpace(c.SapXep)) parts.Add($"SapXep={Uri.EscapeDataString(c.SapXep)}");
        if (c.MaTB != null)
        {
            foreach (var id in c.MaTB.Distinct())
                parts.Add($"MaTB={id}");
        }
        return parts.Count > 0 ? "?" + string.Join("&", parts) : "";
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

    public async Task<IActionResult> Index([FromQuery] RoomSearchCriteria criteria)
    {
        ViewData["Title"] = "Tìm kiếm phòng";
        criteria ??= new RoomSearchCriteria();

        var vm = new RoomSearchViewModel { Criteria = criteria };
        var client = _httpClientFactory.CreateClient("SpaceBookAPI");
        client.AddJwtToken(HttpContext.Session);

        try
        {
            var optRes = await client.GetAsync("api/rooms/options");
            if (optRes.StatusCode == HttpStatusCode.Unauthorized)
            {
                HttpContext.Session.Clear();
                return RedirectToAction("Login", "Auth");
            }
            if (optRes.IsSuccessStatusCode)
                vm.Options = await optRes.Content.ReadFromJsonAsync<RoomSearchOptions>() ?? new RoomSearchOptions();

            var queryParts = new List<string>();
            if (!string.IsNullOrWhiteSpace(criteria.Ngay)) queryParts.Add($"ngay={Uri.EscapeDataString(criteria.Ngay)}");
            if (!string.IsNullOrWhiteSpace(criteria.GioBatDau)) queryParts.Add($"gioBatDau={Uri.EscapeDataString(criteria.GioBatDau)}");
            if (!string.IsNullOrWhiteSpace(criteria.GioKetThuc)) queryParts.Add($"gioKetThuc={Uri.EscapeDataString(criteria.GioKetThuc)}");
            if (criteria.SoNguoi.HasValue && criteria.SoNguoi.Value > 0) queryParts.Add($"soNguoi={criteria.SoNguoi.Value}");
            if (criteria.MaToa.HasValue && criteria.MaToa.Value > 0) queryParts.Add($"maToa={criteria.MaToa.Value}");
            if (criteria.MaLoai.HasValue && criteria.MaLoai.Value > 0) queryParts.Add($"maLoai={criteria.MaLoai.Value}");
            if (!string.IsNullOrWhiteSpace(criteria.SapXep)) queryParts.Add($"sapXep={Uri.EscapeDataString(criteria.SapXep)}");
            if (criteria.MaTB != null)
            {
                foreach (var id in criteria.MaTB.Distinct())
                    queryParts.Add($"maTB={id}");
            }

            var url = queryParts.Count > 0 ? $"api/rooms/search?{string.Join("&", queryParts)}" : "api/rooms/search";
            var searchRes = await client.GetAsync(url);

            if (searchRes.StatusCode == HttpStatusCode.Unauthorized)
            {
                HttpContext.Session.Clear();
                return RedirectToAction("Login", "Auth");
            }

            if (!searchRes.IsSuccessStatusCode)
            {
                vm.Error = await ReadApiMessageAsync(searchRes, "Không thể tìm kiếm phòng.");
                return View(vm);
            }

            var rooms = await searchRes.Content.ReadFromJsonAsync<List<RoomSearchItem>>() ?? new List<RoomSearchItem>();
            vm.Rooms = rooms;
            vm.Total = rooms.Count;
            return View(vm);
        }
        catch
        {
            vm.Error = "Không thể kết nối tới máy chủ API.";
            return View(vm);
        }
    }
}
