using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using SpaceBook.Web.Helpers;
using SpaceBook.Web.Models;

namespace SpaceBook.Web.Controllers;

public class CalendarController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;
    public CalendarController(IHttpClientFactory httpClientFactory) => _httpClientFactory = httpClientFactory;

    public async Task<IActionResult> Index()
    {
        var model = new CalendarViewModel();
        var client = _httpClientFactory.CreateClient("SpaceBookAPI");
        client.AddJwtToken(HttpContext.Session);
        try
        {
            using var response = await client.GetAsync("api/rooms/options");
            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                model.Error = "Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại.";
                return View(model);
            }
            if (!response.IsSuccessStatusCode)
            {
                model.Error = "Không thể tải danh sách tòa nhà.";
                return View(model);
            }
            var options = await response.Content.ReadFromJsonAsync<RoomSearchOptions>();
            model.ToaNha = options?.ToaNha ?? new();
        }
        catch (HttpRequestException) { model.Error = "Không thể tải danh sách tòa nhà."; }
        catch (System.Text.Json.JsonException) { model.Error = "Dữ liệu tòa nhà không hợp lệ."; }
        catch (TaskCanceledException) { model.Error = "Yêu cầu tải danh sách tòa nhà đã hết thời gian."; }
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Events(DateTimeOffset start, DateTimeOffset end, int? maToa)
    {
        if (start == default || end <= start || (maToa.HasValue && maToa <= 0)) return BadRequest();
        var client = _httpClientFactory.CreateClient("SpaceBookAPI");
        client.AddJwtToken(HttpContext.Session);
        var query = new List<KeyValuePair<string, string?>>
        {
            new("start", start.ToString("yyyy-MM-dd'T'HH:mm:ss")), new("end", end.ToString("yyyy-MM-dd'T'HH:mm:ss"))
        };
        if (maToa.HasValue) query.Add(new("maToa", maToa.Value.ToString()));
        try
        {
            using var response = await client.GetAsync(QueryHelpers.AddQueryString("api/lichdat/calendar", query));
            if (!response.IsSuccessStatusCode) return StatusCode((int)response.StatusCode);
            var events = await response.Content.ReadFromJsonAsync<List<CalendarEventDto>>();
            if (events == null) return StatusCode(502);
            return Json(events.Select(e => new
            {
                id = e.MaLich,
                title = e.KyHieu + " - " + e.TenPhong,
                start = e.ThoiGianBatDau,
                end = e.ThoiGianKetThuc,
                className = e.TrangThai == "DaDuyet" ? "ev-approved" : "ev-pending",
                url = Url.Action("Detail", "MyBookings", new { id = e.MaLich })
            }));
        }
        catch (HttpRequestException) { return StatusCode(502); }
        catch (System.Text.Json.JsonException) { return StatusCode(502); }
        catch (TaskCanceledException) { return StatusCode(504); }
    }
}
