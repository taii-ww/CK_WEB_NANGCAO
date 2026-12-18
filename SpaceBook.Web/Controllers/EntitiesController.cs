using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using SpaceBook.Web.Helpers;
using SpaceBook.Web.Models;

namespace SpaceBook.Web.Controllers;

public class EntitiesController : Controller
{
    private static readonly JsonSerializerOptions JsonOpts = new() { PropertyNameCaseInsensitive = true };
    private readonly IHttpClientFactory _httpClientFactory;

    public EntitiesController(IHttpClientFactory httpClientFactory) => _httpClientFactory = httpClientFactory;

    private bool IsAllowed(string type)
    {
        var role = HttpContext.Session.GetString("Role") ?? "";
        if (type == "accounts")
            return role == "Admin";

        return role == "Admin" || role == "Manager";
    }

    private static string NormalizeType(string? type) => (type ?? "").ToLowerInvariant() switch
    {
        "buildings" => "buildings",
        "types" or "roomtypes" => "types",
        "equipment" => "equipment",
        _ => "accounts"
    };

    private static string ActionNameForType(string type) => type switch
    {
        "buildings" => nameof(Buildings),
        "types" => nameof(RoomTypes),
        "equipment" => nameof(Equipment),
        _ => nameof(Accounts)
    };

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

    private async Task<(List<T> Items, IActionResult? RedirectResult)> LoadEntitiesAsync<T>(
        string type,
        string apiUrl,
        string? search,
        Func<T, string, bool> filterPredicate)
    {
        var role = HttpContext.Session.GetString("Role") ?? "";
        if (!IsAllowed(type))
        {
            if (role == "Manager" && type == "accounts")
                return (new List<T>(), RedirectToAction(nameof(Buildings)));

            TempData["Error"] = "Bạn không có quyền truy cập khu vực này.";
            return (new List<T>(), RedirectToAction("Index", "Dashboard"));
        }

        ViewBag.Search = search;
        var client = _httpClientFactory.CreateClient("SpaceBookAPI");
        client.AddJwtToken(HttpContext.Session);

        try
        {
            var res = await client.GetAsync(apiUrl);
            if (res.StatusCode == HttpStatusCode.Unauthorized)
            {
                HttpContext.Session.Clear();
                return (new List<T>(), RedirectToAction("Login", "Auth"));
            }

            if (!res.IsSuccessStatusCode)
            {
                TempData["Error"] = await ReadApiMessageAsync(res, "Không thể tải dữ liệu từ máy chủ API.");
                return (new List<T>(), null);
            }

            var json = await res.Content.ReadAsStringAsync();
            var list = JsonSerializer.Deserialize<List<T>>(json, JsonOpts) ?? new List<T>();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var keyword = search.Trim().ToLowerInvariant();
                list = list.Where(item => filterPredicate(item, keyword)).ToList();
            }

            return (list, null);
        }
        catch
        {
            TempData["Error"] = "Không thể kết nối tới máy chủ API.";
            return (new List<T>(), null);
        }
    }

    // Chuyển hướng URL cũ /Entities/Index?type=... sang 4 trang độc lập mới
    public IActionResult Index(string type = "accounts", string? search = null)
    {
        var normalized = NormalizeType(type);
        return RedirectToAction(ActionNameForType(normalized), new { search });
    }

    public async Task<IActionResult> Accounts(string? search = null)
    {
        ViewData["Title"] = "Quản lý tài khoản";
        var (items, redirect) = await LoadEntitiesAsync<NguoiDungDto>(
            "accounts",
            "api/users",
            search,
            (x, kw) => x.TenND.ToLowerInvariant().Contains(kw)
                       || x.Email.ToLowerInvariant().Contains(kw)
                       || (!string.IsNullOrEmpty(x.MaDinhDanh) && x.MaDinhDanh.ToLowerInvariant().Contains(kw)));

        if (redirect != null) return redirect;
        return View(items);
    }

    public async Task<IActionResult> Buildings(string? search = null)
    {
        ViewData["Title"] = "Quản lý tòa nhà";
        var (items, redirect) = await LoadEntitiesAsync<ToaNhaDto>(
            "buildings",
            "api/catalog/toanha",
            search,
            (x, kw) => x.TenToa.ToLowerInvariant().Contains(kw) || x.KyHieu.ToLowerInvariant().Contains(kw));

        if (redirect != null) return redirect;
        return View(items);
    }

    public async Task<IActionResult> RoomTypes(string? search = null)
    {
        ViewData["Title"] = "Quản lý loại phòng";
        var (items, redirect) = await LoadEntitiesAsync<LoaiPhongDto>(
            "types",
            "api/catalog/loaiphong",
            search,
            (x, kw) => x.TenLoai.ToLowerInvariant().Contains(kw) || x.KyHieu.ToLowerInvariant().Contains(kw));

        if (redirect != null) return redirect;
        return View(items);
    }

    public async Task<IActionResult> Equipment(string? search = null)
    {
        ViewData["Title"] = "Quản lý thiết bị";
        var (items, redirect) = await LoadEntitiesAsync<ThietBiDto>(
            "equipment",
            "api/catalog/thietbi",
            search,
            (x, kw) => x.TenTB.ToLowerInvariant().Contains(kw) || x.KyHieu.ToLowerInvariant().Contains(kw));

        if (redirect != null) return redirect;
        return View(items);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string type, IFormCollection form)
    {
        type = NormalizeType(type);
        var returnAction = ActionNameForType(type);

        if (!IsAllowed(type))
        {
            TempData["Error"] = "Bạn không có quyền thực hiện thao tác này.";
            return RedirectToAction("Index", "Dashboard");
        }

        var client = _httpClientFactory.CreateClient("SpaceBookAPI");
        client.AddJwtToken(HttpContext.Session);

        try
        {
            object payload;
            if (type == "buildings")
            {
                int? soTang = int.TryParse(form["SoTang"].ToString(), out var parsedFloors) ? parsedFloors : null;
                payload = new
                {
                    KyHieu = form["KyHieu"].ToString(),
                    TenToa = form["TenToa"].ToString(),
                    DiaChi = form["DiaChi"].ToString(),
                    SoTang = soTang,
                    TrangThai = "HoatDong"
                };
            }
            else if (type == "types")
            {
                payload = new
                {
                    KyHieu = form["KyHieu"].ToString(),
                    TenLoai = form["TenLoai"].ToString(),
                    MoTa = form["MoTa"].ToString(),
                    TrangThai = "HoatDong"
                };
            }
            else if (type == "equipment")
            {
                payload = new
                {
                    KyHieu = form["KyHieu"].ToString(),
                    TenTB = form["TenTB"].ToString(),
                    MoTa = form["MoTa"].ToString(),
                    TrangThai = "HoatDong"
                };
            }
            else
            {
                var matKhau = form["MatKhau"].ToString();
                if (string.IsNullOrWhiteSpace(matKhau) || matKhau.Length < 6)
                {
                    TempData["Error"] = "Mật khẩu ban đầu là bắt buộc và phải có ít nhất 6 ký tự.";
                    return RedirectToAction(returnAction);
                }

                payload = new
                {
                    TenND = form["TenND"].ToString(),
                    Email = form["Email"].ToString(),
                    MatKhau = matKhau,
                    MaDinhDanh = form["MaDinhDanh"].ToString(),
                    DienThoai = form["DienThoai"].ToString(),
                    VaiTro = string.IsNullOrWhiteSpace(form["VaiTro"].ToString()) ? "SV" : form["VaiTro"].ToString()
                };
            }

            var url = type switch
            {
                "buildings" => "api/catalog/toanha",
                "types" => "api/catalog/loaiphong",
                "equipment" => "api/catalog/thietbi",
                _ => "api/users"
            };

            var res = await client.PostAsJsonAsync(url, payload);
            if (!res.IsSuccessStatusCode)
                TempData["Error"] = await ReadApiMessageAsync(res, "Thêm mới thất bại.");
            else
                TempData["Success"] = "Thêm mới thành công!";
        }
        catch
        {
            TempData["Error"] = "Đã xảy ra lỗi khi thêm mới dữ liệu.";
        }

        return RedirectToAction(returnAction);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string type, int id, IFormCollection form)
    {
        type = NormalizeType(type);
        var returnAction = ActionNameForType(type);

        if (!IsAllowed(type))
        {
            TempData["Error"] = "Bạn không có quyền thực hiện thao tác này.";
            return RedirectToAction("Index", "Dashboard");
        }

        var client = _httpClientFactory.CreateClient("SpaceBookAPI");
        client.AddJwtToken(HttpContext.Session);

        try
        {
            object payload;
            if (type == "buildings")
            {
                int? soTang = int.TryParse(form["SoTang"].ToString(), out var parsedFloors) ? parsedFloors : null;
                payload = new
                {
                    MaToa = id,
                    KyHieu = form["KyHieu"].ToString(),
                    TenToa = form["TenToa"].ToString(),
                    DiaChi = form["DiaChi"].ToString(),
                    SoTang = soTang,
                    TrangThai = string.IsNullOrWhiteSpace(form["TrangThai"].ToString()) ? "HoatDong" : form["TrangThai"].ToString()
                };
            }
            else if (type == "types")
            {
                payload = new
                {
                    MaLoai = id,
                    KyHieu = form["KyHieu"].ToString(),
                    TenLoai = form["TenLoai"].ToString(),
                    MoTa = form["MoTa"].ToString(),
                    TrangThai = string.IsNullOrWhiteSpace(form["TrangThai"].ToString()) ? "HoatDong" : form["TrangThai"].ToString()
                };
            }
            else if (type == "equipment")
            {
                payload = new
                {
                    MaTB = id,
                    KyHieu = form["KyHieu"].ToString(),
                    TenTB = form["TenTB"].ToString(),
                    MoTa = form["MoTa"].ToString(),
                    TrangThai = string.IsNullOrWhiteSpace(form["TrangThai"].ToString()) ? "HoatDong" : form["TrangThai"].ToString()
                };
            }
            else
            {
                payload = new
                {
                    TenND = form["TenND"].ToString(),
                    DienThoai = form["DienThoai"].ToString(),
                    VaiTro = form["VaiTro"].ToString(),
                    TrangThai = form["TrangThai"].ToString()
                };
            }

            var url = type switch
            {
                "buildings" => $"api/catalog/toanha/{id}",
                "types" => $"api/catalog/loaiphong/{id}",
                "equipment" => $"api/catalog/thietbi/{id}",
                _ => $"api/users/{id}"
            };

            var res = await client.PutAsJsonAsync(url, payload);
            if (!res.IsSuccessStatusCode)
                TempData["Error"] = await ReadApiMessageAsync(res, "Cập nhật thất bại.");
            else
                TempData["Success"] = "Cập nhật thành công!";
        }
        catch
        {
            TempData["Error"] = "Đã xảy ra lỗi khi cập nhật dữ liệu.";
        }

        return RedirectToAction(returnAction);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string type, int id)
    {
        type = NormalizeType(type);
        var returnAction = ActionNameForType(type);

        if (!IsAllowed(type))
        {
            TempData["Error"] = "Bạn không có quyền thực hiện thao tác này.";
            return RedirectToAction("Index", "Dashboard");
        }

        var client = _httpClientFactory.CreateClient("SpaceBookAPI");
        client.AddJwtToken(HttpContext.Session);

        try
        {
            var url = type switch
            {
                "buildings" => $"api/catalog/toanha/{id}",
                "types" => $"api/catalog/loaiphong/{id}",
                "equipment" => $"api/catalog/thietbi/{id}",
                _ => $"api/users/{id}/lock"
            };

            var res = type == "accounts"
                ? await client.PostAsync(url, null)
                : await client.DeleteAsync(url);

            if (!res.IsSuccessStatusCode)
                TempData["Error"] = await ReadApiMessageAsync(res, "Thao tác thất bại.");
            else
                TempData["Success"] = await ReadApiMessageAsync(res, type == "accounts" ? "Đã khóa tài khoản thành công!" : "Xóa thành công!");
        }
        catch
        {
            TempData["Error"] = "Lỗi kết nối khi thực hiện thao tác.";
        }

        return RedirectToAction(returnAction);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Unlock(int id)
    {
        if (!IsAllowed("accounts"))
        {
            TempData["Error"] = "Bạn không có quyền mở khóa tài khoản.";
            return RedirectToAction("Index", "Dashboard");
        }

        var client = _httpClientFactory.CreateClient("SpaceBookAPI");
        client.AddJwtToken(HttpContext.Session);

        try
        {
            var res = await client.PostAsync($"api/users/{id}/unlock", null);
            if (!res.IsSuccessStatusCode)
                TempData["Error"] = await ReadApiMessageAsync(res, "Mở khóa tài khoản thất bại.");
            else
                TempData["Success"] = await ReadApiMessageAsync(res, "Đã mở khóa tài khoản thành công!");
        }
        catch
        {
            TempData["Error"] = "Lỗi kết nối khi mở khóa tài khoản.";
        }

        return RedirectToAction(nameof(Accounts));
    }
}
