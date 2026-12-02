using Microsoft.AspNetCore.Mvc;
using SpaceBook.Web.Helpers;
using SpaceBook.Web.Models;

namespace SpaceBook.Web.Controllers;

public class EntitiesController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;
    public EntitiesController(IHttpClientFactory httpClientFactory) => _httpClientFactory = httpClientFactory;

    public async Task<IActionResult> Index(string type = "accounts", string? search = null)
    {
        ViewBag.Type = type;
        ViewBag.Search = search;
        ViewData["Title"] = type switch { "accounts" => "Quản lý tài khoản", "buildings" => "Quản lý tòa nhà", "types" => "Quản lý loại phòng", "equipment" => "Quản lý thiết bị", _ => "Quản lý danh mục" };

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

            // Nếu có tìm kiếm, bạn có thể thêm tham số ?search= vào đây nếu API hỗ trợ (API hiện tại chưa hỗ trợ search cho Catalog, chỉ lọc ở client)
            var rawData = await client.GetFromJsonAsync<System.Text.Json.JsonElement>(url);
            var jsonString = rawData.GetRawText();

            // Lọc cục bộ (Client-side) nếu có từ khóa tìm kiếm
            if (!string.IsNullOrEmpty(search))
            {
                var lowerSearch = search.ToLower();
                // Tùy vào kiểu dữ liệu trả về, ta lọc đơn giản
                if (type == "buildings") ViewBag.Data = System.Text.Json.JsonSerializer.Deserialize<List<ToaNhaDto>>(jsonString)?.Where(x => x.TenToa.ToLower().Contains(lowerSearch) || x.KyHieu.ToLower().Contains(lowerSearch)).ToList();
                else if (type == "types") ViewBag.Data = System.Text.Json.JsonSerializer.Deserialize<List<LoaiPhongDto>>(jsonString)?.Where(x => x.TenLoai.ToLower().Contains(lowerSearch) || x.KyHieu.ToLower().Contains(lowerSearch)).ToList();
                else if (type == "equipment") ViewBag.Data = System.Text.Json.JsonSerializer.Deserialize<List<ThietBiDto>>(jsonString)?.Where(x => x.TenTB.ToLower().Contains(lowerSearch) || x.KyHieu.ToLower().Contains(lowerSearch)).ToList();
                else ViewBag.Data = System.Text.Json.JsonSerializer.Deserialize<List<NguoiDungDto>>(jsonString)?.Where(x => x.TenND.ToLower().Contains(lowerSearch) || x.Email.ToLower().Contains(lowerSearch)).ToList();
            }
            else
            {
                if (type == "buildings") ViewBag.Data = System.Text.Json.JsonSerializer.Deserialize<List<ToaNhaDto>>(jsonString);
                else if (type == "types") ViewBag.Data = System.Text.Json.JsonSerializer.Deserialize<List<LoaiPhongDto>>(jsonString);
                else if (type == "equipment") ViewBag.Data = System.Text.Json.JsonSerializer.Deserialize<List<ThietBiDto>>(jsonString);
                else ViewBag.Data = System.Text.Json.JsonSerializer.Deserialize<List<NguoiDungDto>>(jsonString);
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
    public async Task<IActionResult> Create(string type, IFormCollection form)
    {
        var client = _httpClientFactory.CreateClient("SpaceBookAPI");
        client.AddJwtToken(HttpContext.Session);

        object payload = type switch
        {
            "buildings" => new { KyHieu = form["KyHieu"].ToString(), TenToa = form["TenToa"].ToString(), DiaChi = form["DiaChi"].ToString(), SoTang = int.Parse(form["SoTang"].ToString()), TrangThai = "HoatDong" },
            "types" => new { KyHieu = form["KyHieu"].ToString(), TenLoai = form["TenLoai"].ToString(), MoTa = form["MoTa"].ToString(), TrangThai = "HoatDong" },
            "equipment" => new { KyHieu = form["KyHieu"].ToString(), TenTB = form["TenTB"].ToString(), MoTa = form["MoTa"].ToString(), TrangThai = "HoatDong" },
            _ => new { TenND = form["TenND"].ToString(), Email = form["Email"].ToString(), MatKhau = "123456", MaDinhDanh = form["MaDinhDanh"].ToString(), DienThoai = form["DienThoai"].ToString() }
        };

        var url = type switch { "buildings" => "api/catalog/toanha", "types" => "api/catalog/loaiphong", "equipment" => "api/catalog/thietbi", _ => "api/users" };
        var res = await client.PostAsJsonAsync(url, payload);

        if (!res.IsSuccessStatusCode)
        {
            var errorBody = await res.Content.ReadAsStringAsync();
            TempData["Error"] = $"Thêm thất bại: {errorBody}";
        }
        else TempData["Success"] = "Thêm mới thành công!";

        return RedirectToAction("Index", new { type });
    }

    [HttpPost]
    public async Task<IActionResult> Edit(string type, int id, IFormCollection form)
    {
        var client = _httpClientFactory.CreateClient("SpaceBookAPI");
        client.AddJwtToken(HttpContext.Session);

        object payload = type switch
        {
            "buildings" => new { MaToa = id, KyHieu = form["KyHieu"].ToString(), TenToa = form["TenToa"].ToString(), DiaChi = form["DiaChi"].ToString(), SoTang = int.Parse(form["SoTang"].ToString()), TrangThai = form["TrangThai"].ToString() },
            "types" => new { MaLoai = id, KyHieu = form["KyHieu"].ToString(), TenLoai = form["TenLoai"].ToString(), MoTa = form["MoTa"].ToString(), TrangThai = form["TrangThai"].ToString() },
            "equipment" => new { MaTB = id, KyHieu = form["KyHieu"].ToString(), TenTB = form["TenTB"].ToString(), MoTa = form["MoTa"].ToString(), TrangThai = form["TrangThai"].ToString() },
            _ => new { MaND = id, TenND = form["TenND"].ToString(), DienThoai = form["DienThoai"].ToString(), VaiTro = form["VaiTro"].ToString(), TrangThai = form["TrangThai"].ToString() }
        };

        var url = type switch { "buildings" => $"api/catalog/toanha/{id}", "types" => $"api/catalog/loaiphong/{id}", "equipment" => $"api/catalog/thietbi/{id}", _ => $"api/users/{id}" };
        var res = await client.PutAsJsonAsync(url, payload);

        if (!res.IsSuccessStatusCode)
        {
            var errorBody = await res.Content.ReadAsStringAsync();
            TempData["Error"] = $"Sửa thất bại: {errorBody}";
        }
        else TempData["Success"] = "Cập nhật thành công!";

        return RedirectToAction("Index", new { type });
    }

    [HttpPost]
    public async Task<IActionResult> Delete(string type, int id)
    {
        var client = _httpClientFactory.CreateClient("SpaceBookAPI");
        client.AddJwtToken(HttpContext.Session);

        var url = type switch { "buildings" => $"api/catalog/toanha/{id}", "types" => $"api/catalog/loaiphong/{id}", "equipment" => $"api/catalog/thietbi/{id}", _ => $"api/users/{id}" };
        var res = await client.DeleteAsync(url);

        if (!res.IsSuccessStatusCode)
        {
            var errorBody = await res.Content.ReadAsStringAsync();
            TempData["Error"] = $"Xóa thất bại: {errorBody}";
        }
        else TempData["Success"] = "Xóa thành công!";

        return RedirectToAction("Index", new { type });
    }
}