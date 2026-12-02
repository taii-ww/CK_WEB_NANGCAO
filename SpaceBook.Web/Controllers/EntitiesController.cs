using Microsoft.AspNetCore.Mvc;

namespace SpaceBook.Web.Controllers;

public class EntitiesController : Controller
{
    // Dùng chung 1 Action, nhận diện trang qua tham số "type"
    public IActionResult Index(string type = "accounts")
    {
        ViewBag.Type = type;

        // Tiêu đề theo từng danh mục
        ViewData["Title"] = type switch
        {
            "accounts" => "Quản lý tài khoản",
            "buildings" => "Quản lý tòa nhà",
            "types" => "Quản lý loại phòng",
            "equipment" => "Quản lý thiết bị",
            _ => "Quản lý danh mục"
        };
        return View();
    }
}