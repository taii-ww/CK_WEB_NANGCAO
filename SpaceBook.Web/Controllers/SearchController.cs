using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using SpaceBook.Web.Helpers;
using SpaceBook.Web.Models;

namespace SpaceBook.Web.Controllers;

public class SearchController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;
    public SearchController(IHttpClientFactory httpClientFactory) => _httpClientFactory = httpClientFactory;

    public static string Query(RoomSearchCriteria criteria)
    {
        var values = new List<KeyValuePair<string, string?>>();
        void Add(string key, string? value) { if (!string.IsNullOrEmpty(value)) values.Add(new(key, value)); }
        Add("ngay", criteria.Ngay);
        Add("gioBatDau", criteria.GioBatDau);
        Add("gioKetThuc", criteria.GioKetThuc);
        Add("soNguoi", criteria.SoNguoi?.ToString());
        Add("maToa", criteria.MaToa?.ToString());
        Add("maLoai", criteria.MaLoai?.ToString());
        foreach (var id in criteria.MaTB) Add("maTB", id.ToString());
        Add("sapXep", criteria.SapXep);
        return QueryHelpers.AddQueryString("", values);
    }

    public async Task<IActionResult> Index([FromQuery] RoomSearchCriteria criteria)
    {
        var model = new RoomSearchViewModel { Criteria = criteria };
        var client = _httpClientFactory.CreateClient("SpaceBookAPI");
        client.AddJwtToken(HttpContext.Session);
        try
        {
            model.Options = await client.GetFromJsonAsync<RoomSearchOptions>("api/rooms/search-options") ?? new();
            if (!ModelState.IsValid || (criteria.SoNguoi.HasValue && criteria.SoNguoi < 1) ||
                ((criteria.Ngay != null || criteria.GioBatDau != null || criteria.GioKetThuc != null) &&
                 (!DateTime.TryParseExact(criteria.Ngay, "yyyy-MM-dd", null, System.Globalization.DateTimeStyles.None, out _) ||
                  !TimeSpan.TryParse(criteria.GioBatDau, out var start) || !TimeSpan.TryParse(criteria.GioKetThuc, out var end) || start >= end)))
            {
                model.Error = "Vui lòng nhập ngày, giờ bắt đầu, giờ kết thúc hợp lệ và số người lớn hơn 0.";
                return View(model);
            }
            var parameters = new List<KeyValuePair<string, string?>>();
            void Add(string key, string? value) { if (!string.IsNullOrEmpty(value)) parameters.Add(new(key, value)); }
            if (!string.IsNullOrEmpty(criteria.Ngay))
            {
                Add("thoiGianBatDau", $"{criteria.Ngay}T{criteria.GioBatDau}:00");
                Add("thoiGianKetThuc", $"{criteria.Ngay}T{criteria.GioKetThuc}:00");
            }
            Add("soNguoi", criteria.SoNguoi?.ToString());
            Add("maToa", criteria.MaToa?.ToString());
            Add("maLoai", criteria.MaLoai?.ToString());
            foreach (var id in criteria.MaTB) Add("maTB", id.ToString());
            Add("sapXep", criteria.SapXep);
            var result = await client.GetFromJsonAsync<RoomSearchResponse>(QueryHelpers.AddQueryString("api/rooms/available", parameters));
            model.Rooms = result?.Items ?? new();
            model.Total = result?.Total ?? 0;
        }
        catch (HttpRequestException) { model.Error = "Không thể tải dữ liệu tìm phòng từ API."; }
        catch (System.Text.Json.JsonException) { model.Error = "Dữ liệu tìm phòng từ API không hợp lệ."; }
        catch (TaskCanceledException) { model.Error = "Yêu cầu tải dữ liệu tìm phòng đã hết thời gian."; }
        return View(model);
    }
}
