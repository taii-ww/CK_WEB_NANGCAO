using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

namespace SpaceBook.Web.Controllers;

public class ProfileController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public ProfileController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public IActionResult Index()
    {
        ViewData["Title"] = "Thông tin cá nhân";
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> ChangePassword(string oldPassword, string newPassword)
    {
        var token = HttpContext.Session.GetString("JwtToken");
        if (string.IsNullOrEmpty(token)) return RedirectToAction("Login", "Auth");

        var client = _httpClientFactory.CreateClient("SpaceBookAPI");
        client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        var response = await client.PostAsJsonAsync("api/auth/change-password", new
        {
            MatKhauCu = oldPassword,
            MatKhauMoi = newPassword
        });

        if (response.IsSuccessStatusCode)
        {
            TempData["Success"] = "Đổi mật khẩu thành công.";
        }
        else
        {
            var errorObj = await response.Content.ReadFromJsonAsync<JsonElement>();
            TempData["Error"] = errorObj.TryGetProperty("message", out var msg) ? msg.GetString() : "Đổi mật khẩu thất bại.";
        }

        return RedirectToAction("Index");
    }
}