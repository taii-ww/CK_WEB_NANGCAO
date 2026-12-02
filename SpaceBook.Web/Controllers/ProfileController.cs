using Microsoft.AspNetCore.Mvc;

namespace SpaceBook.Web.Controllers;

public class ProfileController : Controller
{
    public IActionResult Index()
    {
        ViewData["Title"] = "Thông tin cá nhân";
        return View();
    }
}