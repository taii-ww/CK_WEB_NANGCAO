using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

namespace SpaceBook.Web.Controllers;

public class ProfileController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;
    public ProfileController(IHttpClientFactory httpClientFactory) => _httpClientFactory = httpClientFactory;

    public IActionResult Index() { ViewData["Title"] = "Thông tin cá nhân"; return View(); }

    [HttpPost]
    public async Task<IActionResult> UpdateProfile(string fullName, string phone)
    {
        var client = _httpClientFactory.CreateClient("SpaceBookAPI");
        var token = HttpContext.Session.GetString("JwtToken");
        if (string.IsNullOrEmpty(token)) return RedirectToAction("Login", "Auth");
        client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        var res = await client.PutAsJsonAsync("api/auth/profile", new { TenND = fullName, DienThoai = phone });
        if (res.IsSuccessStatusCode)
        {
            HttpContext.Session.SetString("FullName", fullName);
            TempData["Success"] = "Cập nhật thông tin cá nhân thành công!";
        }
        else TempData["Error"] = "Cập nhật thất bại.";

        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> ChangePassword(string oldPassword, string newPassword)
    {
        var client = _httpClientFactory.CreateClient("SpaceBookAPI");
        var token = HttpContext.Session.GetString("JwtToken");
        if (string.IsNullOrEmpty(token)) return RedirectToAction("Login", "Auth");
        client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        var res = await client.PostAsJsonAsync("api/auth/change-password", new { MatKhauCu = oldPassword, MatKhauMoi = newPassword });
        if (res.IsSuccessStatusCode) TempData["Success"] = "Đổi mật khẩu thành công.";
        else
        {
            var errorObj = await res.Content.ReadFromJsonAsync<JsonElement>();
            TempData["Error"] = errorObj.TryGetProperty("message", out var msg) ? msg.GetString() : "Đổi mật khẩu thất bại.";
        }

        return RedirectToAction("Index");
    }
}