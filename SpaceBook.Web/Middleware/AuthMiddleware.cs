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
        var path = context.Request.Path.Value?.ToLower();

        // Bỏ qua các file tĩnh và trang Auth
        if (path != null && (path.StartsWith("/auth") || path.StartsWith("/css") || path.StartsWith("/js") || path.StartsWith("/lib") || path == "/" || path == "/home"))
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

        var role = context.Session.GetString("Role");

        // Chặn SV/GV vào các trang Admin
        if (role != "Admin" && (path.StartsWith("/entities") || path.StartsWith("/settings") || path.StartsWith("/analytics")))
        {
            context.Response.Redirect("/Dashboard/Index");
            return;
        }

        await _next(context); // Chỉ gọi 1 lần duy nhất ở đây
    }
}