using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using SpaceBook.Web.Helpers;
using SpaceBook.Web.Models;

namespace SpaceBook.Web.Controllers;

public class MyBookingsController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;
    public MyBookingsController(IHttpClientFactory httpClientFactory) => _httpClientFactory = httpClientFactory;

    [HttpGet]
    public Task<IActionResult> Index(string? search, string? building, string? status, int page = 1)
        => List(false, search, building, status, page);

    [HttpGet]
    public Task<IActionResult> History(string? search, string? building, string? status, int page = 1)
        => List(true, search, building, status, page);

    private async Task<IActionResult> List(bool history, string? search, string? building, string? status, int page)
    {
        var model = new MyBookingsViewModel { IsHistory = history, Search = search, Building = building, Status = status };
        try
        {
            var client = Client();
            var response = await client.GetAsync("api/lichdat/mine?page=1&pageSize=100");
            if (!response.IsSuccessStatusCode) model.Error = await ErrorMessage(response);
            else
            {
                var result = await response.Content.ReadFromJsonAsync<MyBookingsApiPage>() ?? throw new JsonException();
                var bookings = result.Items;
                for (var apiPage = 2; bookings.Count < result.TotalCount; apiPage++)
                {
                    response = await client.GetAsync($"api/lichdat/mine?page={apiPage}&pageSize=100");
                    if (!response.IsSuccessStatusCode) { model.Error = await ErrorMessage(response); return View("Index", model); }
                    var next = await response.Content.ReadFromJsonAsync<MyBookingsApiPage>() ?? throw new JsonException();
                    if (next.Items.Count == 0) break;
                    bookings.AddRange(next.Items);
                }
                var now = DateTime.Now;
                var scoped = bookings.Where(x => history
                    ? x.ThoiGianKetThuc <= now || x.TrangThai == "TuChoi" || x.TrangThai == "Huy"
                    : x.ThoiGianKetThuc > now && x.TrangThai != "TuChoi" && x.TrangThai != "Huy").ToList();
                model.Buildings = scoped.Select(x => x.TenToa).Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().OrderBy(x => x).ToList();
                var filtered = scoped.Where(x => (string.IsNullOrWhiteSpace(search) || x.MaLich.ToString().Contains(search.Trim(), StringComparison.OrdinalIgnoreCase) || x.TenPhong.Contains(search.Trim(), StringComparison.OrdinalIgnoreCase) || x.KyHieu.Contains(search.Trim(), StringComparison.OrdinalIgnoreCase))
                    && (string.IsNullOrWhiteSpace(building) || x.TenToa == building)
                    && (string.IsNullOrWhiteSpace(status) || x.TrangThaiHienThi == status))
                    .OrderByDescending(x => x.ThoiGianBatDau).ToList();
                model.Total = filtered.Count;
                model.TotalPages = Math.Max(1, (model.Total + 9) / 10);
                model.Page = Math.Clamp(page, 1, model.TotalPages);
                model.Bookings = filtered.Skip((model.Page - 1) * 10).Take(10).ToList();
            }
        }
        catch (HttpRequestException) { model.Error = "Không thể kết nối đến dịch vụ lịch đặt."; }
        catch (TaskCanceledException) { model.Error = "Dịch vụ lịch đặt không phản hồi."; }
        catch (JsonException) { model.Error = "Dữ liệu lịch đặt không hợp lệ."; }
        return View("Index", model);
    }

    [HttpGet]
    public async Task<IActionResult> Detail(int id)
    {
        try
        {
            var response = await Client().GetAsync($"api/lichdat/mine/{id}");
            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = await ErrorMessage(response);
                return RedirectToAction(nameof(Index));
            }
            var booking = await response.Content.ReadFromJsonAsync<MyBookingDto>();
            if (booking != null) return View(booking);
        }
        catch (HttpRequestException) { TempData["Error"] = "Không thể kết nối đến dịch vụ lịch đặt."; return RedirectToAction(nameof(Index)); }
        catch (TaskCanceledException) { TempData["Error"] = "Dịch vụ lịch đặt không phản hồi."; return RedirectToAction(nameof(Index)); }
        catch (JsonException) { }
        TempData["Error"] = "Dữ liệu lịch đặt không hợp lệ.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        try
        {
            var response = await Client().PutAsync($"api/lichdat/{id}/cancel", null);
            TempData[response.IsSuccessStatusCode ? "Success" : "Error"] = response.IsSuccessStatusCode
                ? "Đã hủy lịch đặt." : await ErrorMessage(response);
        }
        catch (HttpRequestException) { TempData["Error"] = "Không thể kết nối đến dịch vụ lịch đặt."; }
        catch (TaskCanceledException) { TempData["Error"] = "Dịch vụ không phản hồi; hãy kiểm tra trạng thái trước khi thử lại."; }
        return RedirectToAction(nameof(Detail), new { id });
    }

    private HttpClient Client()
    {
        var client = _httpClientFactory.CreateClient("SpaceBookAPI");
        client.AddJwtToken(HttpContext.Session);
        return client;
    }

    private static async Task<string> ErrorMessage(HttpResponseMessage response)
    {
        try
        {
            var json = await response.Content.ReadFromJsonAsync<JsonElement>();
            if (json.ValueKind == JsonValueKind.Object && json.TryGetProperty("message", out var message) && message.ValueKind == JsonValueKind.String)
                return message.GetString() ?? "Không thể xử lý yêu cầu.";
        }
        catch (JsonException) { }
        catch (NotSupportedException) { }
        return response.StatusCode switch
        {
            HttpStatusCode.Unauthorized => "Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại.",
            HttpStatusCode.Forbidden => "Bạn không có quyền thực hiện thao tác này.",
            HttpStatusCode.NotFound => "Không tìm thấy lịch đặt hoặc dịch vụ chưa sẵn sàng.",
            HttpStatusCode.Conflict => "Không thể hủy lịch ở trạng thái hiện tại.",
            _ => "Không thể xử lý yêu cầu. Vui lòng thử lại sau."
        };
    }
}
