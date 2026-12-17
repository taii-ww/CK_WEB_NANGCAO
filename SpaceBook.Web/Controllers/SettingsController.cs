using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using SpaceBook.Web.Helpers;
using SpaceBook.Web.Models;

namespace SpaceBook.Web.Controllers;

public class SettingsController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public SettingsController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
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
        catch { }
        return fallback;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        if (HttpContext.Session.GetString("Role") != "Admin")
            return RedirectToAction("Index", "Dashboard");

        ViewData["Title"] = "Cài đặt hệ thống";
        var client = _httpClientFactory.CreateClient("SpaceBookAPI");
        client.AddJwtToken(HttpContext.Session);

        try
        {
            var res = await client.GetAsync("api/settings");
            if (res.StatusCode == HttpStatusCode.Unauthorized)
            {
                HttpContext.Session.Clear();
                return RedirectToAction("Login", "Auth");
            }

            if (!res.IsSuccessStatusCode)
            {
                TempData["Error"] = await ReadApiMessageAsync(res, "Không thể tải cài đặt hệ thống.");
                return View(new SettingsViewModel());
            }

            var vm = await res.Content.ReadFromJsonAsync<SettingsViewModel>();
            return View(vm ?? new SettingsViewModel());
        }
        catch
        {
            TempData["Error"] = "Không thể kết nối tới máy chủ API.";
            return View(new SettingsViewModel());
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(SettingsViewModel model)
    {
        if (HttpContext.Session.GetString("Role") != "Admin")
            return RedirectToAction("Index", "Dashboard");

        ViewData["Title"] = "Cài đặt hệ thống";
        if (!ModelState.IsValid)
            return View(model);

        var client = _httpClientFactory.CreateClient("SpaceBookAPI");
        client.AddJwtToken(HttpContext.Session);

        try
        {
            var res = await client.PutAsJsonAsync("api/settings", model);
            if (res.StatusCode == HttpStatusCode.Unauthorized)
            {
                HttpContext.Session.Clear();
                return RedirectToAction("Login", "Auth");
            }

            if (res.IsSuccessStatusCode)
            {
                TempData["Success"] = await ReadApiMessageAsync(res, "Lưu cài đặt hệ thống thành công.");
                return RedirectToAction("Index");
            }

            var errMsg = await ReadApiMessageAsync(res, "Lưu cài đặt thất bại.");
            ModelState.AddModelError(string.Empty, errMsg);
            return View(model);
        }
        catch
        {
            ModelState.AddModelError(string.Empty, "Không thể kết nối tới máy chủ API.");
            return View(model);
        }
    }
}
