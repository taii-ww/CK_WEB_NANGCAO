using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using SpaceBook.Web.Helpers;
using SpaceBook.Web.Models;

namespace SpaceBook.Web.Controllers;

public class RoomsController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public RoomsController(IHttpClientFactory httpClientFactory) => _httpClientFactory = httpClientFactory;

    private bool CanManageRooms()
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

            if (doc.RootElement.TryGetProperty("errors", out var errors) && errors.ValueKind == JsonValueKind.Object)
            {
                foreach (var prop in errors.EnumerateObject())
                {
                    if (prop.Value.ValueKind == JsonValueKind.Array && prop.Value.GetArrayLength() > 0)
                        return prop.Value[0].GetString() ?? fallback;
                }
            }
        }
        catch
        {
            // Fallback khi response không phải JSON chuẩn
        }

        return fallback;
    }

    public async Task<IActionResult> Index(string? search, int? maToa, string? trangThai, string? sortBy = "kyHieu")
    {
        ViewData["Title"] = "Quản lý phòng học";
        ViewBag.Search = search ?? "";
        ViewBag.MaToa = maToa;
        ViewBag.TrangThai = trangThai ?? "";
        ViewBag.SortBy = sortBy ?? "kyHieu";

        var client = _httpClientFactory.CreateClient("SpaceBookAPI");
        client.AddJwtToken(HttpContext.Session);

        try
        {
            var queryParts = new List<string>();
            if (!string.IsNullOrWhiteSpace(search)) queryParts.Add($"search={Uri.EscapeDataString(search.Trim())}");
            if (maToa.HasValue && maToa.Value > 0) queryParts.Add($"maToa={maToa.Value}");
            if (!string.IsNullOrWhiteSpace(trangThai)) queryParts.Add($"trangThai={Uri.EscapeDataString(trangThai.Trim())}");
            if (!string.IsNullOrWhiteSpace(sortBy)) queryParts.Add($"sortBy={Uri.EscapeDataString(sortBy.Trim())}");

            var url = queryParts.Count > 0 ? $"api/rooms?{string.Join("&", queryParts)}" : "api/rooms";
            var res = await client.GetAsync(url);

            if (!res.IsSuccessStatusCode)
            {
                TempData["Error"] = await ReadApiMessageAsync(res, "Không thể tải danh sách phòng.");
                return View(new List<PhongDto>());
            }

            var rooms = await res.Content.ReadFromJsonAsync<List<PhongDto>>();
            return View(rooms ?? new List<PhongDto>());
        }
        catch
        {
            TempData["Error"] = "Không thể kết nối tới máy chủ API.";
            return View(new List<PhongDto>());
        }
    }

    public async Task<IActionResult> Detail(int id, [FromQuery] RoomSearchCriteria criteria)
    {
        ViewData["Title"] = "Chi tiết phòng";
        criteria ??= new RoomSearchCriteria();
        if (string.IsNullOrWhiteSpace(criteria.Ngay))
            criteria.Ngay = DateTime.Today.ToString("yyyy-MM-dd");

        var vm = new RoomDetailViewModel { Criteria = criteria };
        var client = _httpClientFactory.CreateClient("SpaceBookAPI");
        client.AddJwtToken(HttpContext.Session);

        try
        {
            var url = $"api/rooms/{id}?ngay={Uri.EscapeDataString(criteria.Ngay)}";
            var res = await client.GetAsync(url);

            if (res.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                HttpContext.Session.Clear();
                return RedirectToAction("Login", "Auth");
            }

            if (!res.IsSuccessStatusCode)
            {
                vm.Error = await ReadApiMessageAsync(res, "Không tìm thấy thông tin phòng.");
                return View(vm);
            }

            var detail = await res.Content.ReadFromJsonAsync<RoomDetailApiDto>();
            if (detail != null)
            {
                vm.Room = detail;
                vm.Equipment = detail.ThietBi;
                vm.Schedule = detail.LichTrongNgay;
            }
            return View(vm);
        }
        catch
        {
            vm.Error = "Không thể kết nối tới máy chủ API.";
            return View(vm);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(IFormCollection form)
    {
        if (!CanManageRooms())
        {
            TempData["Error"] = "Bạn không có quyền thêm phòng.";
            return RedirectToAction("Index");
        }

        if (!int.TryParse(form["MaToa"].ToString(), out var maToa) ||
            !int.TryParse(form["MaLoai"].ToString(), out var maLoai) ||
            !int.TryParse(form["SucChua"].ToString(), out var sucChua))
        {
            TempData["Error"] = "Mã tòa nhà, mã loại phòng và sức chứa phải là số hợp lệ.";
            return RedirectToAction("Index");
        }

        int? tang = int.TryParse(form["Tang"].ToString(), out var parsedTang) ? parsedTang : null;

        var client = _httpClientFactory.CreateClient("SpaceBookAPI");
        client.AddJwtToken(HttpContext.Session);

        try
        {
            var payload = new
            {
                KyHieu = form["KyHieu"].ToString(),
                TenPhong = form["TenPhong"].ToString(),
                MaToa = maToa,
                MaLoai = maLoai,
                Tang = tang,
                SucChua = sucChua,
                TrangThai = form["TrangThai"].ToString(),
                MoTa = form["MoTa"].ToString()
            };

            var res = await client.PostAsJsonAsync("api/rooms", payload);
            if (!res.IsSuccessStatusCode)
                TempData["Error"] = await ReadApiMessageAsync(res, "Thêm phòng thất bại.");
            else
                TempData["Success"] = "Thêm phòng thành công!";
        }
        catch
        {
            TempData["Error"] = "Lỗi kết nối khi thêm phòng.";
        }

        return RedirectToAction("Index");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, IFormCollection form)
    {
        if (!CanManageRooms())
        {
            TempData["Error"] = "Bạn không có quyền cập nhật phòng.";
            return RedirectToAction("Index");
        }

        if (!int.TryParse(form["MaToa"].ToString(), out var maToa) ||
            !int.TryParse(form["MaLoai"].ToString(), out var maLoai) ||
            !int.TryParse(form["SucChua"].ToString(), out var sucChua))
        {
            TempData["Error"] = "Mã tòa nhà, mã loại phòng và sức chứa phải là số hợp lệ.";
            return RedirectToAction("Index");
        }

        int? tang = int.TryParse(form["Tang"].ToString(), out var parsedTang) ? parsedTang : null;

        var client = _httpClientFactory.CreateClient("SpaceBookAPI");
        client.AddJwtToken(HttpContext.Session);

        try
        {
            var payload = new
            {
                KyHieu = form["KyHieu"].ToString(),
                TenPhong = form["TenPhong"].ToString(),
                MaToa = maToa,
                MaLoai = maLoai,
                Tang = tang,
                SucChua = sucChua,
                TrangThai = form["TrangThai"].ToString(),
                MoTa = form["MoTa"].ToString()
            };

            var res = await client.PutAsJsonAsync($"api/rooms/{id}", payload);
            if (!res.IsSuccessStatusCode)
                TempData["Error"] = await ReadApiMessageAsync(res, "Cập nhật phòng thất bại.");
            else
                TempData["Success"] = "Cập nhật phòng thành công!";
        }
        catch
        {
            TempData["Error"] = "Lỗi kết nối khi cập nhật phòng.";
        }

        return RedirectToAction("Index");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        if (!CanManageRooms())
        {
            TempData["Error"] = "Bạn không có quyền xóa phòng.";
            return RedirectToAction("Index");
        }

        var client = _httpClientFactory.CreateClient("SpaceBookAPI");
        client.AddJwtToken(HttpContext.Session);

        try
        {
            var res = await client.DeleteAsync($"api/rooms/{id}");
            if (!res.IsSuccessStatusCode)
                TempData["Error"] = await ReadApiMessageAsync(res, "Xóa phòng thất bại.");
            else
                TempData["Success"] = "Xóa phòng thành công!";
        }
        catch
        {
            TempData["Error"] = "Lỗi kết nối khi xóa phòng.";
        }

        return RedirectToAction("Index");
    }
}
