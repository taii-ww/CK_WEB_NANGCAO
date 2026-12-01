using Microsoft.AspNetCore.Mvc;

namespace SpaceBook.Web.Controllers;

public class RoomsController : Controller
{
    public IActionResult Index()
    {
        ViewData["Title"] = "Quản lý phòng học";
        return View();
    }

    public IActionResult Detail()
    {
        ViewData["Title"] = "Chi tiết phòng";
        return View();
    }
}