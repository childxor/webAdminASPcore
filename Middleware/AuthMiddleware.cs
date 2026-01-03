using lottoly_pound.Services;

namespace lottoly_pound.Middleware
{
    // Middleware สำหรับตรวจสอบการล็อกอิน / 登录验证中间件
    public class AuthMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly string[] _publicPaths = { "/Login", "/Home/Error" };

        public AuthMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, SessionService sessionService)
        {
            var path = context.Request.Path.Value?.ToLower() ?? "";

            // ตรวจสอบว่าเป็น path ที่ไม่ต้องล็อกอิน / 检查是否为不需要登录的路径
            if (_publicPaths.Any(p => path.StartsWith(p.ToLower())))
            {
                await _next(context);
                return;
            }

            // ตรวจสอบ session / 检查会话
            var session = await sessionService.ValidateSessionAsync();
            if (session == null)
            {
                // ถ้ายังไม่ล็อกอินให้ redirect ไปหน้า login / 如果未登录则重定向到登录页
                context.Response.Redirect("/Login");
                return;
            }

            await _next(context);
        }
    }

    // Extension method สำหรับเพิ่ม middleware / 添加中间件的扩展方法
    public static class AuthMiddlewareExtensions
    {
        public static IApplicationBuilder UseAuthMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<AuthMiddleware>();
        }
    }
}

