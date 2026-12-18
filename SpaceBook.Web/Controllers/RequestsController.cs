using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using SpaceBook.Web.Helpers;
using SpaceBook.Web.Models;

namespace SpaceBook.Web.Controllers;

public class RequestsController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public RequestsController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    private bool HasReviewPermission()
    {
        var role = HttpContext.Session.GetString("Role");
        return role == "Admin" || role == "Manager";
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
        catch
        {
            // Fallback khi response không phải JSON chuẩn
        }

        return fallback;
    }

    public async Task<IActionResult> Index(string? trangThai, string? search, int? maToa, int page = 1, int pageSize = 10)
    {
        if (!HasReviewPermission())
            return RedirectToAction("Index", "Dashboard");

        ViewData["Title"] = "Yêu cầu đặt phòng";
        ViewBag.TrangThai = trangThai ?? "";
        ViewBag.Search = search ?? "";
        ViewBag.MaToa = maToa;

        var client = _httpClientFactory.CreateClient("SpaceBookAPI");
        client.AddJwtToken(HttpContext.Session);

        try
        {
            var buildingsTask = client.GetFromJsonAsync<List<ToaNhaDto>>("api/catalog/toanha");

            var queryParts = new List<string>
            {
                $"page={page}",
                $"pageSize={pageSize}"
            };

            if (!string.IsNullOrWhiteSpace(trangThai))
                queryParts.Add($"trangThai={Uri.EscapeDataString(trangThai)}");
            if (!string.IsNullOrWhiteSpace(search))
                queryParts.Add($"search={Uri.EscapeDataString(search)}");
            if (maToa.HasValue && maToa.Value > 0)
                queryParts.Add($"maToa={maToa.Value}");

            var apiUrl = $"api/requests?{string.Join("&", queryParts)}";
            var response = await client.GetAsync(apiUrl);

            ViewBag.Buildings = await buildingsTask ?? new List<ToaNhaDto>();

            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = await ReadApiMessageAsync(response, "Không thể tải danh sách yêu cầu đặt phòng.");
                return View(new PagedRequestsResponseDto { Page = 1, PageSize = pageSize, TotalPages = 1 });
            }

            var data = await response.Content.ReadFromJsonAsync<PagedRequestsResponseDto>();
            return View(data ?? new PagedRequestsResponseDto { Page = 1, PageSize = pageSize, TotalPages = 1 });
        }
        catch
        {
            ViewBag.Buildings = new List<ToaNhaDto>();
            TempData["Error"] = "Không thể kết nối tới máy chủ API.";
            return View(new PagedRequestsResponseDto { Page = 1, PageSize = pageSize, TotalPages = 1 });
        }
    }

    public async Task<IActionResult> History(string? search, string? hanhDong, DateTime? ngay, int page = 1, int pageSize = 10)
    {
        if (!HasReviewPermission())
            return RedirectToAction("Index", "Dashboard");

        ViewData["Title"] = "Lịch sử xét duyệt";
        ViewBag.Search = search ?? "";
        ViewBag.HanhDong = hanhDong ?? "";
        ViewBag.Ngay = ngay?.ToString("yyyy-MM-dd") ?? "";

        var client = _httpClientFactory.CreateClient("SpaceBookAPI");
        client.AddJwtToken(HttpContext.Session);

        try
        {
            var queryParts = new List<string>
            {
                $"page={page}",
                $"pageSize={pageSize}"
            };

            if (!string.IsNullOrWhiteSpace(search))
                queryParts.Add($"search={Uri.EscapeDataString(search)}");
            if (!string.IsNullOrWhiteSpace(hanhDong))
                queryParts.Add($"hanhDong={Uri.EscapeDataString(hanhDong)}");
            if (ngay.HasValue)
                queryParts.Add($"ngay={ngay.Value:yyyy-MM-dd}");

            var response = await client.GetAsync($"api/requests/history?{string.Join("&", queryParts)}");
            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = await ReadApiMessageAsync(response, "Không thể tải lịch sử xét duyệt.");
                return View(new PagedApprovalHistoryResponseDto { Page = 1, PageSize = pageSize, TotalPages = 1 });
            }

            var data = await response.Content.ReadFromJsonAsync<PagedApprovalHistoryResponseDto>();
            return View(data ?? new PagedApprovalHistoryResponseDto { Page = 1, PageSize = pageSize, TotalPages = 1 });
        }
        catch
        {
            TempData["Error"] = "Không thể kết nối tới máy chủ API.";
            return View(new PagedApprovalHistoryResponseDto { Page = 1, PageSize = pageSize, TotalPages = 1 });
        }
    }

    public async Task<IActionResult> Detail(int id)
    {
        if (!HasReviewPermission())
            return RedirectToAction("Index", "Dashboard");

        ViewData["Title"] = "Chi tiết yêu cầu";

        if (id <= 0)
        {
            TempData["Error"] = "Mã yêu cầu không hợp lệ.";
            return RedirectToAction("Index");
        }

        var client = _httpClientFactory.CreateClient("SpaceBookAPI");
        client.AddJwtToken(HttpContext.Session);

        try
        {
            var response = await client.GetAsync($"api/requests/{id}");
            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = await ReadApiMessageAsync(response, "Không tìm thấy yêu cầu đặt phòng.");
                return RedirectToAction("Index");
            }

            var detail = await response.Content.ReadFromJsonAsync<RequestDetailDto>();
            if (detail == null)
            {
                TempData["Error"] = "Không đọc được dữ liệu chi tiết yêu cầu.";
                return RedirectToAction("Index");
            }

            return View(detail);
        }
        catch
        {
            TempData["Error"] = "Không thể kết nối tới máy chủ API.";
            return RedirectToAction("Index");
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id, string? ghiChu)
    {
        if (!HasReviewPermission())
            return RedirectToAction("Index", "Dashboard");

        var client = _httpClientFactory.CreateClient("SpaceBookAPI");
        client.AddJwtToken(HttpContext.Session);

        try
        {
            var response = await client.PostAsJsonAsync($"api/requests/{id}/approve", new { GhiChu = ghiChu });
            if (response.IsSuccessStatusCode)
                TempData["Success"] = await ReadApiMessageAsync(response, "Phê duyệt yêu cầu thành công.");
            else
                TempData["Error"] = await ReadApiMessageAsync(response, "Phê duyệt yêu cầu thất bại.");
        }
        catch
        {
            TempData["Error"] = "Lỗi kết nối khi phê duyệt yêu cầu.";
        }

        return RedirectToAction("Detail", new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int id, string? lyDoTuChoi)
    {
        if (!HasReviewPermission())
            return RedirectToAction("Index", "Dashboard");

        if (string.IsNullOrWhiteSpace(lyDoTuChoi))
        {
            TempData["Error"] = "Vui lòng nhập lý do từ chối.";
            return RedirectToAction("Detail", new { id });
        }

        var client = _httpClientFactory.CreateClient("SpaceBookAPI");
        client.AddJwtToken(HttpContext.Session);

        try
        {
            var response = await client.PostAsJsonAsync($"api/requests/{id}/reject", new { LyDoTuChoi = lyDoTuChoi.Trim() });
            if (response.IsSuccessStatusCode)
                TempData["Success"] = await ReadApiMessageAsync(response, "Từ chối yêu cầu thành công.");
            else
                TempData["Error"] = await ReadApiMessageAsync(response, "Từ chối yêu cầu thất bại.");
        }
        catch
        {
            TempData["Error"] = "Lỗi kết nối khi từ chối yêu cầu.";
        }

        return RedirectToAction("Detail", new { id });
    }

    [HttpGet]
    public async Task<IActionResult> Export(string? trangThai, string? search, int? maToa)
    {
        if (!HasReviewPermission()) return RedirectToAction("Index", "Dashboard");

        var client = _httpClientFactory.CreateClient("SpaceBookAPI");
        client.AddJwtToken(HttpContext.Session);
        var query = new List<string> { "page=1", "pageSize=100" };
        if (!string.IsNullOrWhiteSpace(trangThai)) query.Add($"trangThai={Uri.EscapeDataString(trangThai)}");
        if (!string.IsNullOrWhiteSpace(search)) query.Add($"search={Uri.EscapeDataString(search)}");
        if (maToa.HasValue && maToa.Value > 0) query.Add($"maToa={maToa.Value}");

        var response = await client.GetAsync($"api/requests?{string.Join("&", query)}");
        if (!response.IsSuccessStatusCode)
        {
            TempData["Error"] = await ReadApiMessageAsync(response, "Không thể xuất dữ liệu yêu cầu.");
            return RedirectToAction(nameof(Index), new { trangThai, search, maToa });
        }

        var data = await response.Content.ReadFromJsonAsync<PagedRequestsResponseDto>() ?? new();
        var csv = new StringBuilder("Mã lịch,Tòa nhà,Phòng,Người đặt,Thời gian bắt đầu,Thời gian kết thúc,Số người,Trạng thái,Mục đích\r\n");
        foreach (var item in data.Items)
            csv.AppendLine(string.Join(",", Csv(item.MaLich.ToString()), Csv(item.TenToa), Csv($"{item.KyHieuPhong} - {item.TenPhong}"), Csv(item.TenND), Csv(item.ThoiGianBatDau.ToString("dd/MM/yyyy HH:mm")), Csv(item.ThoiGianKetThuc.ToString("dd/MM/yyyy HH:mm")), item.SoNguoi, Csv(item.TrangThai), Csv(item.MucDich)));
        return File(Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(csv.ToString())).ToArray(), "text/csv", "requests.csv");
    }

    [HttpGet]
    public async Task<IActionResult> ExportHistory(string? search, string? hanhDong, DateTime? ngay)
    {
        if (!HasReviewPermission()) return RedirectToAction("Index", "Dashboard");

        var client = _httpClientFactory.CreateClient("SpaceBookAPI");
        client.AddJwtToken(HttpContext.Session);
        var query = new List<string> { "page=1", "pageSize=100" };
        if (!string.IsNullOrWhiteSpace(search)) query.Add($"search={Uri.EscapeDataString(search)}");
        if (!string.IsNullOrWhiteSpace(hanhDong)) query.Add($"hanhDong={Uri.EscapeDataString(hanhDong)}");
        if (ngay.HasValue) query.Add($"ngay={ngay.Value:yyyy-MM-dd}");

        var response = await client.GetAsync($"api/requests/history?{string.Join("&", query)}");
        if (!response.IsSuccessStatusCode)
        {
            TempData["Error"] = await ReadApiMessageAsync(response, "Không thể xuất lịch sử xét duyệt.");
            return RedirectToAction(nameof(History), new { search, hanhDong, ngay });
        }

        var data = await response.Content.ReadFromJsonAsync<PagedApprovalHistoryResponseDto>() ?? new();
        var csv = new StringBuilder("Mã log,Mã lịch,Người xử lý,Hành động,Thời gian,Ghi chú,Phòng,Người đặt\r\n");
        foreach (var item in data.Items)
            csv.AppendLine(string.Join(",", item.MaLog, item.MaLich, Csv(item.TenAdmin), Csv(item.HanhDong), Csv(item.ThoiGianDuyet.ToString("dd/MM/yyyy HH:mm")), Csv(item.GhiChu), Csv(item.KyHieuPhong), Csv(item.TenNguoiDat)));
        return File(Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(csv.ToString())).ToArray(), "text/csv", "approval-history.csv");
    }

    private static string Csv(string? value) => $"\"{(value ?? string.Empty).Replace("\"", "\"\"")}\"";
}
