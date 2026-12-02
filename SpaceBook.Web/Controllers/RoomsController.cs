using Microsoft.AspNetCore.Mvc;
using SpaceBook.Web.Helpers;
using SpaceBook.Web.Models;

namespace SpaceBook.Web.Controllers;

public class RoomsController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;
    public RoomsController(IHttpClientFactory httpClientFactory) => _httpClientFactory = httpClientFactory;

    // Hàm Index duy nhất (đã hỗ trợ tìm kiếm)
    public async Task<IActionResult> Index(string? search, int? maToa, string? trangThai)
    {
        ViewData["Title"] = "Quản lý phòng học";
        var client = _httpClientFactory.CreateClient("SpaceBookAPI");
        client.AddJwtToken(HttpContext.Session);

        try
        {
            var url = $"api/rooms?search={search}&maToa={maToa}&trangThai={trangThai}";
            var rooms = await client.GetFromJsonAsync<List<PhongDto>>(url);

            ViewBag.Search = search;
            return View(rooms);
        }
        catch
        {
            TempData["Error"] = "Lỗi khi tải danh sách phòng.";
            return View(new List<PhongDto>());
        }
    }

    [HttpPost]
    public async Task<IActionResult> Create(IFormCollection form)
    {
        var client = _httpClientFactory.CreateClient("SpaceBookAPI");
        client.AddJwtToken(HttpContext.Session);

        try
        {
            var payload = new
            {
                KyHieu = form["KyHieu"].ToString(),
                TenPhong = form["TenPhong"].ToString(),
                MaToa = int.Parse(form["MaToa"].ToString()),
                MaLoai = int.Parse(form["MaLoai"].ToString()),
                Tang = string.IsNullOrEmpty(form["Tang"].ToString()) ? (int?)null : int.Parse(form["Tang"].ToString()),
                SucChua = int.Parse(form["SucChua"].ToString()),
                TrangThai = form["TrangThai"].ToString(),
                MoTa = form["MoTa"].ToString()
            };

            var res = await client.PostAsJsonAsync("api/rooms", payload);

            if (!res.IsSuccessStatusCode)
            {
                var errorBody = await res.Content.ReadAsStringAsync();
                TempData["Error"] = $"Thêm phòng thất bại. Chi tiết: {errorBody}";
            }
            else
            {
                TempData["Success"] = "Thêm phòng thành công!";
            }
        }
        catch (Exception ex)
        {
            TempData["Error"] = $"Lỗi nhập liệu: {ex.Message}";
        }

        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, IFormCollection form)
    {
        var client = _httpClientFactory.CreateClient("SpaceBookAPI");
        client.AddJwtToken(HttpContext.Session);

        try
        {
            var payload = new
            {
                KyHieu = form["KyHieu"].ToString(),
                TenPhong = form["TenPhong"].ToString(),
                MaToa = int.Parse(form["MaToa"].ToString()),
                MaLoai = int.Parse(form["MaLoai"].ToString()),
                Tang = string.IsNullOrEmpty(form["Tang"].ToString()) ? (int?)null : int.Parse(form["Tang"].ToString()),
                SucChua = int.Parse(form["SucChua"].ToString()),
                TrangThai = form["TrangThai"].ToString(),
                MoTa = form["MoTa"].ToString()
            };

            var res = await client.PutAsJsonAsync($"api/rooms/{id}", payload);

            if (!res.IsSuccessStatusCode)
            {
                var errorBody = await res.Content.ReadAsStringAsync();
                TempData["Error"] = $"Sửa phòng thất bại: {errorBody}";
            }
            else TempData["Success"] = "Cập nhật phòng thành công!";
        }
        catch (Exception ex) { TempData["Error"] = $"Lỗi nhập liệu: {ex.Message}"; }

        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var client = _httpClientFactory.CreateClient("SpaceBookAPI");
        client.AddJwtToken(HttpContext.Session);

        var res = await client.DeleteAsync($"api/rooms/{id}");

        if (!res.IsSuccessStatusCode)
        {
            var errorBody = await res.Content.ReadAsStringAsync();
            TempData["Error"] = $"Xóa thất bại: {errorBody}";
        }
        else TempData["Success"] = "Xóa phòng thành công!";

        return RedirectToAction("Index");
    }
}