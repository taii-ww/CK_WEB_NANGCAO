using Microsoft.AspNetCore.Mvc;

namespace SpaceBook.Web.Controllers;

public class SearchController : Controller
{
    public IActionResult Index()
    {
        ViewData["Title"] = "Tìm kiếm phòng";
        return View();
    }
}