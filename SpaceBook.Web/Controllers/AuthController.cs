using Microsoft.AspNetCore.Mvc;

namespace SpaceBook.Web.Controllers;

public class AuthController : Controller
{
    // Tạm thời bỏ IHttpClientFactory vì chưa dùng tới API
    public AuthController() { }

    [HttpGet]
    public IActionResult Login() => View();

    [HttpPost]
    public IActionResult Login(string email, string password, string role)
    {
        // Đăng nhập giả lập cho giao diện (bỏ qua kiểm tra email/password)
        HttpContext.Session.SetString("JwtToken", "demo-token");
        HttpContext.Session.SetString("FullName",
            role == "admin" ? "Phạm Quốc Huy" :
            role == "user" ? "Nguyễn Văn An" : "Lê Văn Bình");
        HttpContext.Session.SetString("Role", role ?? "manager");

        // Chuyển thẳng vào trang Dashboard
        return RedirectToAction("Index", "Dashboard");
    }

    [HttpPost]
    public IActionResult SwitchRole(string role)
    {
        HttpContext.Session.SetString("Role", role);
        var fullName = role == "admin" ? "Phạm Quốc Huy"
                     : role == "user" ? "Nguyễn Văn An" : "Lê Văn Bình";
        HttpContext.Session.SetString("FullName", fullName);

        // Chuyển về Dashboard mỗi khi đổi quyền
        return RedirectToAction("Index", "Dashboard");
    }

    [HttpPost]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login");
    }
}