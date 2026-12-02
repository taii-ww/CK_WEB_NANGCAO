using Microsoft.AspNetCore.Mvc;

namespace SpaceBook.Web.Controllers;

public class AnalyticsController : Controller
{
    public IActionResult Index()
    {
        ViewData["Title"] = "Báo cáo thống kê";
        return View();
    }
}
