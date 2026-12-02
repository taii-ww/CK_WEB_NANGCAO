using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using SpaceBook.Web.Models;

namespace SpaceBook.Web.Controllers;

public class AuthController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public AuthController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    [HttpGet]
    public IActionResult Login() => View();

    [HttpPost]
    public async Task<IActionResult> Login(string email, string password, bool rememberMe)
    {
        var client = _httpClientFactory.CreateClient("SpaceBookAPI");
        var response = await client.PostAsJsonAsync("api/auth/login", new LoginRequest { Email = email, MatKhau = password });

        if (response.IsSuccessStatusCode)
        {
            var result = await response.Content.ReadFromJsonAsync<LoginResponse>();
            if (result != null)
            {
                // Lưu JWT vào Session
                HttpContext.Session.SetString("JwtToken", result.Token);
                HttpContext.Session.SetString("FullName", result.TenND);
                HttpContext.Session.SetString("Role", result.VaiTro);
                HttpContext.Session.SetInt32("UserId", result.MaND);

                // Xử lý Remember Me (nếu cần thiết có thể lưu vào Cookie bảo mật, 
                // nhưng theo yêu cầu đồ án cơ bản, ta tạm dùng Session với thời gian dài)
                if (rememberMe)
                {
                    HttpContext.Session.SetString("RememberMe", "true");
                }

                return RedirectToAction("Index", "Dashboard");
            }
        }
        else
        {
            // Đọc lỗi từ API trả về
            var errorObj = await response.Content.ReadFromJsonAsync<JsonElement>();
            ViewBag.Error = errorObj.TryGetProperty("message", out var msg) ? msg.GetString() : "Đăng nhập thất bại.";
        }

        return View();
    }

    [HttpGet]
    public IActionResult Register() => View();

    [HttpPost]
    public async Task<IActionResult> Register(string fullName, string email, string password, string mssv)
    {
        var client = _httpClientFactory.CreateClient("SpaceBookAPI");
        var response = await client.PostAsJsonAsync("api/auth/register", new
        {
            TenND = fullName,
            Email = email,
            MatKhau = password,
            MaDinhDanh = mssv
        });

        if (response.IsSuccessStatusCode)
        {
            TempData["Success"] = "Đăng ký thành công! Vui lòng đăng nhập.";
            return RedirectToAction("Login");
        }

        var errorObj = await response.Content.ReadFromJsonAsync<JsonElement>();
        ViewBag.Error = errorObj.TryGetProperty("message", out var msg) ? msg.GetString() : "Đăng ký thất bại.";

        // Giữ lại dữ liệu đã nhập
        ViewBag.FullName = fullName;
        ViewBag.Email = email;
        ViewBag.MSSV = mssv;

        return View();
    }

    [HttpPost]
    public async Task<IActionResult> UpdateProfile(string fullName, string phone)
    {
        var client = _httpClientFactory.CreateClient("SpaceBookAPI");
        var token = HttpContext.Session.GetString("JwtToken");
        client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        var res = await client.PutAsJsonAsync("api/auth/profile", new { TenND = fullName, DienThoai = phone });
        if (res.IsSuccessStatusCode)
        {
            HttpContext.Session.SetString("FullName", fullName); // Cập nhật lại Session
            TempData["Success"] = "Cập nhật hồ sơ thành công!";
        }
        else TempData["Error"] = "Cập nhật thất bại.";

        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear(); // Xóa sạch Token
        return RedirectToAction("Login");
    }
}