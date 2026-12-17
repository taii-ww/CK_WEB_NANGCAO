namespace SpaceBook.Web.Middleware;

public class AuthMiddleware
{
    private readonly RequestDelegate _next;

    public AuthMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var path = (context.Request.Path.Value ?? "").ToLowerInvariant();

        // Bỏ qua các file tĩnh và trang Auth
        if (path.StartsWith("/auth") || path.StartsWith("/css") || path.StartsWith("/js") || path.StartsWith("/lib") || path == "/" || path == "/home")
        {
            await _next(context);
            return;
        }

        var token = context.Session.GetString("JwtToken");
        if (string.IsNullOrEmpty(token))
        {
            context.Response.Redirect("/Auth/Login");
            return;
        }

        var role = context.Session.GetString("Role") ?? "";
        var isAdmin = role == "Admin";
        var isStaff = role == "Admin" || role == "Manager";

        // GV/SV không được truy cập khu vực quản trị
        if (!isStaff && (path.StartsWith("/entities") || path.StartsWith("/settings") || path.StartsWith("/analytics") || path.StartsWith("/requests")))
        {
            context.Response.Redirect("/Dashboard/Index");
            return;
        }

        // Chỉ Admin mới được vào Cài đặt hệ thống
        if (!isAdmin && path.StartsWith("/settings"))
        {
            context.Response.Redirect("/Dashboard/Index");
            return;
        }

        // Tab Quản lý tài khoản (/entities hoặc /entities?type=accounts) chỉ dành cho Admin
        if (!isAdmin && path.StartsWith("/entities"))
        {
            var typeQuery = context.Request.Query["type"].ToString().ToLowerInvariant();
            if (string.IsNullOrEmpty(typeQuery) || typeQuery == "accounts")
            {
                context.Response.Redirect("/Entities/Index?type=buildings");
                return;
            }
        }

        await _next(context);
    }
}
