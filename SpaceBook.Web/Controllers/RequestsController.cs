using Microsoft.AspNetCore.Mvc;

namespace SpaceBook.Web.Controllers;

public class RequestsController : Controller
{
    public IActionResult Index()
    {
        ViewData["Title"] = "Yêu cầu đặt phòng";
        return View();
    }

    public IActionResult History()
    {
        ViewData["Title"] = "Lịch sử xét duyệt";
        return View();
    }

    public IActionResult Detail()
    {
        ViewData["Title"] = "Chi tiết yêu cầu";
        return View();
    }
}