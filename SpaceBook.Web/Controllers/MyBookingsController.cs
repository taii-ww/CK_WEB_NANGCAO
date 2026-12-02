using Microsoft.AspNetCore.Mvc;

namespace SpaceBook.Web.Controllers;

public class MyBookingsController : Controller
{
    // Trang "Lịch đặt phòng của tôi"
    public IActionResult Index()
    {
        ViewData["Title"] = "Lịch đặt phòng của tôi";
        ViewData["IsHistory"] = false;
        return View();
    }

    // Trang "Lịch sử đặt phòng"
    public IActionResult History()
    {
        ViewData["Title"] = "Lịch sử đặt phòng";
        ViewData["IsHistory"] = true;
        return View();
    }
}