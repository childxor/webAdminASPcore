using System.Diagnostics;
using lottoly_pound.Models;
using lottoly_pound.Services;
using Microsoft.AspNetCore.Mvc;

namespace lottoly_pound.Controllers
{
    public class HomeController : Controller
    {
        private readonly AuthService _authService;

        public HomeController(AuthService authService)
        {
            _authService = authService;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _authService.GetCurrentUserAsync();
            ViewData["CurrentUser"] = user;
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
