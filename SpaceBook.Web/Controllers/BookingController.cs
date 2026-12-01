using Microsoft.AspNetCore.Mvc;

namespace SpaceBook.Web.Controllers;

public class BookingController : Controller
{
    public IActionResult Index()
    {
        ViewData["Title"] = "Đặt phòng";
        return View();
    }
}