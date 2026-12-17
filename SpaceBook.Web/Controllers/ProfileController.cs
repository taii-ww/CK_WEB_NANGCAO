using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using SpaceBook.Web.Helpers;
using SpaceBook.Web.Models;

namespace SpaceBook.Web.Controllers;

public class ProfileController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public ProfileController(IHttpClientFactory httpClientFactory) => _httpClientFactory = httpClientFactory;

    private static async Task<string> ReadErrorMessageAsync(HttpResponseMessage response, string fallback)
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
            // Giữ thông báo mặc định nếu response không phải JSON hợp lệ
        }

        return fallback;
    }

    public async Task<IActionResult> Index()
    {
        ViewData["Title"] = "Thông tin cá nhân";
        var token = HttpContext.Session.GetString("JwtToken");
        if (string.IsNullOrEmpty(token))
            return RedirectToAction("Login", "Auth");

        var client = _httpClientFactory.CreateClient("SpaceBookAPI");
        client.AddJwtToken(HttpContext.Session);

        try
        {
            var response = await client.GetAsync("api/auth/profile");
            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                HttpContext.Session.Clear();
                TempData["Error"] = "Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại.";
                return RedirectToAction("Login", "Auth");
            }

            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = await ReadErrorMessageAsync(response, "Không thể tải thông tin hồ sơ cá nhân.");
                return View(new ProfileViewModel());
            }

            var profile = await response.Content.ReadFromJsonAsync<ProfileViewModel>();
            if (profile != null)
            {
                HttpContext.Session.SetString("FullName", profile.TenND);
                HttpContext.Session.SetString("Role", profile.VaiTro);
            }

            return View(profile ?? new ProfileViewModel());
        }
        catch
        {
            TempData["Error"] = "Không thể kết nối tới máy chủ API.";
            return View(new ProfileViewModel());
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateProfile(string fullName, string? phone)
    {
        var token = HttpContext.Session.GetString("JwtToken");
        if (string.IsNullOrEmpty(token))
            return RedirectToAction("Login", "Auth");

        if (string.IsNullOrWhiteSpace(fullName))
        {
            TempData["Error"] = "Họ và tên không được để trống.";
            return RedirectToAction("Index");
        }

        var client = _httpClientFactory.CreateClient("SpaceBookAPI");
        client.AddJwtToken(HttpContext.Session);

        try
        {
            var res = await client.PutAsJsonAsync("api/auth/profile", new
            {
                TenND = fullName.Trim(),
                DienThoai = string.IsNullOrWhiteSpace(phone) ? null : phone.Trim()
            });

            if (res.StatusCode == HttpStatusCode.Unauthorized)
            {
                HttpContext.Session.Clear();
                return RedirectToAction("Login", "Auth");
            }

            if (res.IsSuccessStatusCode)
            {
                HttpContext.Session.SetString("FullName", fullName.Trim());
                TempData["Success"] = "Cập nhật thông tin cá nhân thành công!";
            }
            else
            {
                TempData["Error"] = await ReadErrorMessageAsync(res, "Cập nhật thông tin cá nhân thất bại.");
            }
        }
        catch
        {
            TempData["Error"] = "Lỗi kết nối khi cập nhật hồ sơ.";
        }

        return RedirectToAction("Index");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(string oldPassword, string newPassword)
    {
        var token = HttpContext.Session.GetString("JwtToken");
        if (string.IsNullOrEmpty(token))
            return RedirectToAction("Login", "Auth");

        if (string.IsNullOrWhiteSpace(oldPassword) || string.IsNullOrWhiteSpace(newPassword))
        {
            TempData["Error"] = "Vui lòng nhập đầy đủ mật khẩu hiện tại và mật khẩu mới.";
            return RedirectToAction("Index");
        }

        var client = _httpClientFactory.CreateClient("SpaceBookAPI");
        client.AddJwtToken(HttpContext.Session);

        try
        {
            var res = await client.PostAsJsonAsync("api/auth/change-password", new
            {
                MatKhauCu = oldPassword,
                MatKhauMoi = newPassword
            });

            if (res.StatusCode == HttpStatusCode.Unauthorized)
            {
                HttpContext.Session.Clear();
                return RedirectToAction("Login", "Auth");
            }

            if (res.IsSuccessStatusCode)
                TempData["Success"] = "Đổi mật khẩu thành công.";
            else
                TempData["Error"] = await ReadErrorMessageAsync(res, "Đổi mật khẩu thất bại.");
        }
        catch
        {
            TempData["Error"] = "Lỗi kết nối khi đổi mật khẩu.";
        }

        return RedirectToAction("Index");
    }
}
