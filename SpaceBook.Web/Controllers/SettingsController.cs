using Microsoft.AspNetCore.Mvc;

namespace SpaceBook.Web.Controllers;

public class SettingsController : Controller
{
    public IActionResult Index()
    {
        ViewData["Title"] = "Cài đặt hệ thống";
        return View();
    }
}