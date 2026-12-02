using Microsoft.AspNetCore.Mvc;

namespace SpaceBook.Web.Controllers;

public class CalendarController : Controller
{
    public IActionResult Index()
    {
        ViewData["Title"] = "Lịch sử dụng phòng";
        return View();
    }
}