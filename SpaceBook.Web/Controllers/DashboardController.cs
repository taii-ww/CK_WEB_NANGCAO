using Microsoft.AspNetCore.Mvc;

namespace SpaceBook.Web.Controllers;

public class DashboardController : Controller
{
    public IActionResult Index()
    {
        ViewData["Title"] = "Tổng quan";
        return View();
    }
}