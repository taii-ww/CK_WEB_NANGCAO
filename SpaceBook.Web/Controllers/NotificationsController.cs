using Microsoft.AspNetCore.Mvc;
using SpaceBook.Web.Helpers;
using SpaceBook.Web.Models;

namespace SpaceBook.Web.Controllers;

public class NotificationsController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public NotificationsController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    [HttpGet]
    public async Task<IActionResult> List(int take = 20)
    {
        var token = HttpContext.Session.GetString("JwtToken");
        if (string.IsNullOrEmpty(token))
            return Unauthorized(new { message = "Phiên đăng nhập đã hết hạn." });

        var client = _httpClientFactory.CreateClient("SpaceBookAPI");
        client.AddJwtToken(HttpContext.Session);

        var response = await client.GetAsync($"api/notifications?take={take}");
        if (!response.IsSuccessStatusCode)
            return StatusCode((int)response.StatusCode, new { message = "Không thể tải thông báo." });

        var data = await response.Content.ReadFromJsonAsync<NotificationsResponseDto>();
        return Json(data ?? new NotificationsResponseDto());
    }

    [HttpGet]
    public async Task<IActionResult> UnreadCount()
    {
        var token = HttpContext.Session.GetString("JwtToken");
        if (string.IsNullOrEmpty(token))
            return Unauthorized();

        var client = _httpClientFactory.CreateClient("SpaceBookAPI");
        client.AddJwtToken(HttpContext.Session);

        var response = await client.GetAsync("api/notifications/unread-count");
        if (!response.IsSuccessStatusCode)
            return StatusCode((int)response.StatusCode);

        var content = await response.Content.ReadAsStringAsync();
        return Content(content, "application/json");
    }

    [HttpPost]
    public async Task<IActionResult> MarkRead(int id)
    {
        var token = HttpContext.Session.GetString("JwtToken");
        if (string.IsNullOrEmpty(token))
            return Unauthorized(new { message = "Phiên đăng nhập đã hết hạn." });

        var client = _httpClientFactory.CreateClient("SpaceBookAPI");
        client.AddJwtToken(HttpContext.Session);

        var response = await client.PostAsync($"api/notifications/{id}/read", null);
        var content = await response.Content.ReadAsStringAsync();
        return new ContentResult
        {
            StatusCode = (int)response.StatusCode,
            Content = string.IsNullOrWhiteSpace(content) ? "{}" : content,
            ContentType = "application/json"
        };
    }
}
