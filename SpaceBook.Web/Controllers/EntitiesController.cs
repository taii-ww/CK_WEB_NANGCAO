using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using SpaceBook.Web.Helpers;
using SpaceBook.Web.Models;

namespace SpaceBook.Web.Controllers;

public class EntitiesController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public EntitiesController(IHttpClientFactory httpClientFactory) => _httpClientFactory = httpClientFactory;

    private bool IsAllowed(string type)
    {
        var role = HttpContext.Session.GetString("Role") ?? "";
        if (type == "accounts")
            return role == "Admin";

        return role == "Admin" || role == "Manager";
    }

    private static string NormalizeType(string? type) => type switch
    {
        "buildings" => "buildings",
        "types" => "types",
        "equipment" => "equipment",
        _ => "accounts"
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
        catch
        {
            // Fallback khi response không phải JSON chuẩn
        }

        return fallback;
    }

    public async Task<IActionResult> Index(string type = "accounts", string? search = null)
    {
        type = NormalizeType(type);
        var role = HttpContext.Session.GetString("Role") ?? "";

        if (!IsAllowed(type))
        {
            if (role == "Manager" && type == "accounts")
                return RedirectToAction("Index", new { type = "buildings" });

            TempData["Error"] = "Bạn không có quyền truy cập khu vực này.";
            return RedirectToAction("Index", "Dashboard");
        }

        ViewBag.Type = type;
        ViewBag.Search = search;
        ViewData["Title"] = type switch
        {
            "accounts" => "Quản lý tài khoản",
            "buildings" => "Quản lý tòa nhà",
            "types" => "Quản lý loại phòng",
            "equipment" => "Quản lý thiết bị",
            _ => "Quản lý danh mục"
        };

        var client = _httpClientFactory.CreateClient("SpaceBookAPI");
        client.AddJwtToken(HttpContext.Session);

        try
        {
            var url = type switch
            {
                "buildings" => "api/catalog/toanha",
                "types" => "api/catalog/loaiphong",
                "equipment" => "api/catalog/thietbi",
                _ => "api/users"
            };

            var res = await client.GetAsync(url);
            if (!res.IsSuccessStatusCode)
            {
                ViewBag.Data = null;
                TempData["Error"] = await ReadApiMessageAsync(res, "Không thể tải dữ liệu từ máy chủ API.");
                return View();
            }

            var jsonString = await res.Content.ReadAsStringAsync();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var lowerSearch = search.Trim().ToLowerInvariant();
                if (type == "buildings")
                    ViewBag.Data = JsonSerializer.Deserialize<List<ToaNhaDto>>(jsonString, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })?.Where(x => x.TenToa.ToLowerInvariant().Contains(lowerSearch) || x.KyHieu.ToLowerInvariant().Contains(lowerSearch)).ToList();
                else if (type == "types")
                    ViewBag.Data = JsonSerializer.Deserialize<List<LoaiPhongDto>>(jsonString, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })?.Where(x => x.TenLoai.ToLowerInvariant().Contains(lowerSearch) || x.KyHieu.ToLowerInvariant().Contains(lowerSearch)).ToList();
                else if (type == "equipment")
                    ViewBag.Data = JsonSerializer.Deserialize<List<ThietBiDto>>(jsonString, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })?.Where(x => x.TenTB.ToLowerInvariant().Contains(lowerSearch) || x.KyHieu.ToLowerInvariant().Contains(lowerSearch)).ToList();
                else
                    ViewBag.Data = JsonSerializer.Deserialize<List<NguoiDungDto>>(jsonString, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })?.Where(x => x.TenND.ToLowerInvariant().Contains(lowerSearch) || x.Email.ToLowerInvariant().Contains(lowerSearch) || (!string.IsNullOrEmpty(x.MaDinhDanh) && x.MaDinhDanh.ToLowerInvariant().Contains(lowerSearch))).ToList();
            }
            else
            {
                if (type == "buildings")
                    ViewBag.Data = JsonSerializer.Deserialize<List<ToaNhaDto>>(jsonString, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                else if (type == "types")
                    ViewBag.Data = JsonSerializer.Deserialize<List<LoaiPhongDto>>(jsonString, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                else if (type == "equipment")
                    ViewBag.Data = JsonSerializer.Deserialize<List<ThietBiDto>>(jsonString, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                else
                    ViewBag.Data = JsonSerializer.Deserialize<List<NguoiDungDto>>(jsonString, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
        }
        catch
        {
            ViewBag.Data = null;
            TempData["Error"] = "Không thể tải dữ liệu từ máy chủ API.";
        }

        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string type, IFormCollection form)
    {
        type = NormalizeType(type);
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
                    return RedirectToAction("Index", new { type });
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

        return RedirectToAction("Index", new { type });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string type, int id, IFormCollection form)
    {
        type = NormalizeType(type);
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

        return RedirectToAction("Index", new { type });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string type, int id)
    {
        type = NormalizeType(type);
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

        return RedirectToAction("Index", new { type });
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

        return RedirectToAction("Index", new { type = "accounts" });
    }
}
