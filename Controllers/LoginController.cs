using Microsoft.AspNetCore.Mvc;
using lottoly_pound.Services;
using lottoly_pound.Models;

namespace lottoly_pound.Controllers
{
    public class LoginController : Controller
    {
        private readonly AuthService _authService;
        private readonly SessionService _sessionService;

        public LoginController(AuthService authService, SessionService sessionService)
        {
            _authService = authService;
            _sessionService = sessionService;
        }

        // หน้า Login / 登录页面
        [HttpGet]
        public IActionResult Index()
        {
            // ถ้าล็อกอินอยู่แล้วให้ redirect ไปหน้าแรก / 如果已登录则重定向到首页
            if (IsLoggedIn())
            {
                return RedirectToAction("Index", "Home");
            }

            return View();
        }

        // จัดการการล็อกอิน / 处理登录
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string username, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                return Json(new { success = false, message = "กรุณากรอกชื่อผู้ใช้และรหัสผ่าน" });
            }

            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
            var userAgent = HttpContext.Request.Headers["User-Agent"].ToString();

            var result = await _authService.LoginAsync(username, password, ipAddress, userAgent);

            if (result.Success)
            {
                return Json(new { success = true, message = result.Message, redirectUrl = Url.Action("Index", "Home") });
            }
            else
            {
                return Json(new { success = false, message = result.Message });
            }
        }

        // ล็อกเอาท์ / 登出
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _authService.LogoutAsync();
            return Json(new { success = true, message = "ล็อกเอาท์สำเร็จ", redirectUrl = Url.Action("Index", "Login") });
        }

        // ตรวจสอบว่าล็อกอินอยู่หรือไม่ / 检查是否已登录
        private bool IsLoggedIn()
        {
            var sessionToken = HttpContext.Request.Cookies["SessionToken"];
            if (string.IsNullOrEmpty(sessionToken))
                return false;

            var session = _sessionService.ValidateSessionAsync(sessionToken).Result;
            return session != null;
        }
    }
}

