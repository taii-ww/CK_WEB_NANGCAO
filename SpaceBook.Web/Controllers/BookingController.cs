using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using SpaceBook.Web.Helpers;
using SpaceBook.Web.Models;

namespace SpaceBook.Web.Controllers;

public class BookingController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public BookingController(IHttpClientFactory httpClientFactory)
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

            if (doc.RootElement.TryGetProperty("errors", out var errors) && errors.ValueKind == JsonValueKind.Object)
            {
                foreach (var prop in errors.EnumerateObject())
                {
                    if (prop.Value.ValueKind == JsonValueKind.Array && prop.Value.GetArrayLength() > 0)
                        return prop.Value[0].GetString() ?? fallback;
                }
            }
        }
        catch { }
        return fallback;
    }

    private async Task<PhongDto?> LoadRoomAsync(int maPhong)
    {
        if (maPhong <= 0) return null;
        var client = _httpClientFactory.CreateClient("SpaceBookAPI");
        client.AddJwtToken(HttpContext.Session);
        var res = await client.GetAsync($"api/rooms/{maPhong}");
        if (!res.IsSuccessStatusCode) return null;
        return await res.Content.ReadFromJsonAsync<PhongDto>();
    }

    [HttpGet]
    public async Task<IActionResult> Index(int maPhong, string? ngaySuDung, string? gioBatDau, string? gioKetThuc, int? soNguoi)
    {
        ViewData["Title"] = "Đặt phòng";
        if (string.IsNullOrEmpty(HttpContext.Session.GetString("JwtToken")))
            return RedirectToAction("Login", "Auth");

        var parsedDate = DateTime.TryParse(ngaySuDung, out var d) ? d.Date : DateTime.Today.AddDays(1);
        var parsedStart = TimeSpan.TryParse(gioBatDau, out var st) ? st : new TimeSpan(8, 0, 0);
        var parsedEnd = TimeSpan.TryParse(gioKetThuc, out var et) ? et : new TimeSpan(10, 0, 0);

        var model = new BookingViewModel
        {
            MaPhong = maPhong,
            NgaySuDung = parsedDate,
            GioBatDau = parsedStart,
            GioKetThuc = parsedEnd,
            SoNguoi = soNguoi.HasValue && soNguoi.Value > 0 ? soNguoi.Value : 1
        };

        try
        {
            model.Phong = await LoadRoomAsync(maPhong);
            if (model.Phong == null)
                TempData["Error"] = "Không tìm thấy thông tin phòng để đặt.";
        }
        catch
        {
            TempData["Error"] = "Không thể kết nối tới máy chủ API.";
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(BookingViewModel model)
    {
        ViewData["Title"] = "Đặt phòng";
        if (string.IsNullOrEmpty(HttpContext.Session.GetString("JwtToken")))
            return RedirectToAction("Login", "Auth");

        model.Phong = await LoadRoomAsync(model.MaPhong);

        if (!ModelState.IsValid)
            return View(model);

        if (!model.NgaySuDung.HasValue || !model.GioBatDau.HasValue || !model.GioKetThuc.HasValue)
        {
            ModelState.AddModelError(string.Empty, "Ngày hoặc giờ sử dụng không hợp lệ.");
            return View(model);
        }

        var batDau = model.NgaySuDung.Value.Date + model.GioBatDau.Value;
        var ketThuc = model.NgaySuDung.Value.Date + model.GioKetThuc.Value;

        var client = _httpClientFactory.CreateClient("SpaceBookAPI");
        client.AddJwtToken(HttpContext.Session);

        try
        {
            var payload = new
            {
                MaPhong = model.MaPhong,
                ThoiGianBatDau = batDau,
                ThoiGianKetThuc = ketThuc,
                SoNguoi = model.SoNguoi,
                MucDich = model.MucDich,
                GhiChu = model.GhiChu
            };

            var res = await client.PostAsJsonAsync("api/lichdat", payload);

            if (res.StatusCode == HttpStatusCode.Unauthorized)
            {
                HttpContext.Session.Clear();
                return RedirectToAction("Login", "Auth");
            }

            if (res.IsSuccessStatusCode)
            {
                TempData["Success"] = "Đặt phòng thành công! Yêu cầu của bạn đang ở trạng thái Chờ duyệt.";
                var role = HttpContext.Session.GetString("Role");
                if (role == "Admin" || role == "Manager")
                    return RedirectToAction("Index", "Requests");
                return RedirectToAction("Index", "MyBookings");
            }

            var errMsg = res.StatusCode switch
            {
                HttpStatusCode.Forbidden => "Bạn không có quyền thực hiện thao tác đặt phòng này.",
                HttpStatusCode.NotFound => await ReadApiMessageAsync(res, "Phòng không tồn tại."),
                HttpStatusCode.Conflict => await ReadApiMessageAsync(res, "Khung giờ này đã bị trùng lịch."),
                _ => await ReadApiMessageAsync(res, "Đặt phòng thất bại.")
            };

            ModelState.AddModelError(string.Empty, errMsg);
            return View(model);
        }
        catch
        {
            ModelState.AddModelError(string.Empty, "Không thể kết nối tới máy chủ API.");
            return View(model);
        }
    }
}
