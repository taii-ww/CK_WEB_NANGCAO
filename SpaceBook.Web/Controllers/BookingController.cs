using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using SpaceBook.Web.Helpers;
using SpaceBook.Web.Models;

namespace SpaceBook.Web.Controllers;

public class BookingController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public BookingController(IHttpClientFactory httpClientFactory) => _httpClientFactory = httpClientFactory;

    [HttpGet]
    public async Task<IActionResult> Index(int maPhong, DateTime? ngaySuDung, TimeSpan? gioBatDau, TimeSpan? gioKetThuc, int? soNguoi)
    {
        var model = new BookingViewModel
        {
            MaPhong = maPhong, NgaySuDung = ngaySuDung, GioBatDau = gioBatDau,
            GioKetThuc = gioKetThuc, SoNguoi = soNguoi ?? 1
        };
        await LoadRoom(model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(BookingViewModel model)
    {
        await LoadRoom(model);
        if (model.Phong != null && model.SoNguoi > model.Phong.SucChua)
            ModelState.AddModelError(nameof(model.SoNguoi), "Số người vượt quá sức chứa của phòng.");
        if (!ModelState.IsValid || model.Phong == null)
            return View(model);

        var client = _httpClientFactory.CreateClient("SpaceBookAPI");
        client.AddJwtToken(HttpContext.Session);
        try
        {
            var response = await client.PostAsJsonAsync("api/lichdat", new
            {
                model.MaPhong,
                ThoiGianBatDau = model.NgaySuDung!.Value.Date + model.GioBatDau!.Value,
                ThoiGianKetThuc = model.NgaySuDung.Value.Date + model.GioKetThuc!.Value,
                model.SoNguoi, model.MucDich, model.GhiChu
            });
            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = "Đã gửi yêu cầu đặt phòng thành công.";
                return RedirectToAction("Index", "MyBookings");
            }

            string? apiMessage = null;
            if (response.StatusCode is HttpStatusCode.BadRequest or HttpStatusCode.NotFound or HttpStatusCode.Conflict)
            {
                try
                {
                    var error = await response.Content.ReadFromJsonAsync<JsonElement>();
                    if (error.ValueKind == JsonValueKind.Object && error.TryGetProperty("message", out var message) && message.ValueKind == JsonValueKind.String)
                        apiMessage = message.GetString();
                }
                catch (JsonException) { }
                catch (NotSupportedException) { }
            }
            ModelState.AddModelError(string.Empty, !string.IsNullOrWhiteSpace(apiMessage) ? apiMessage : response.StatusCode switch
            {
                HttpStatusCode.Conflict => "Phòng đã có lịch trùng với thời gian này.",
                HttpStatusCode.BadRequest => "Yêu cầu không hợp lệ hoặc phòng không thể đặt. Vui lòng kiểm tra lại thông tin.",
                HttpStatusCode.Unauthorized => "Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại.",
                HttpStatusCode.Forbidden => "Bạn không có quyền đặt phòng.",
                HttpStatusCode.NotFound => "Không tìm thấy phòng hoặc dịch vụ đặt phòng chưa sẵn sàng.",
                _ => "Không thể gửi yêu cầu đặt phòng. Vui lòng thử lại sau."
            });
        }
        catch (HttpRequestException)
        {
            ModelState.AddModelError(string.Empty, "Không thể kết nối đến dịch vụ đặt phòng.");
        }
        catch (TaskCanceledException)
        {
            ModelState.AddModelError(string.Empty, "Dịch vụ không phản hồi; hãy kiểm tra lịch của bạn trước khi gửi lại.");
        }
        return View(model);
    }

    private async Task LoadRoom(BookingViewModel model)
    {
        if (model.MaPhong <= 0)
        {
            ModelState.AddModelError(string.Empty, "Vui lòng chọn phòng trước khi đặt.");
            return;
        }
        var client = _httpClientFactory.CreateClient("SpaceBookAPI");
        client.AddJwtToken(HttpContext.Session);
        try
        {
            var response = await client.GetAsync($"api/rooms/{model.MaPhong}");
            if (response.IsSuccessStatusCode)
                model.Phong = await response.Content.ReadFromJsonAsync<PhongDto>();
            if (model.Phong == null)
                ModelState.AddModelError(string.Empty, response.StatusCode == HttpStatusCode.Unauthorized
                    ? "Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại."
                    : "Không thể tải thông tin phòng. Vui lòng chọn lại phòng hoặc thử lại sau.");
        }
        catch (HttpRequestException)
        {
            ModelState.AddModelError(string.Empty, "Không thể kết nối để tải thông tin phòng.");
        }
        catch (TaskCanceledException)
        {
            ModelState.AddModelError(string.Empty, "Dịch vụ tải phòng không phản hồi.");
        }
    }
}
