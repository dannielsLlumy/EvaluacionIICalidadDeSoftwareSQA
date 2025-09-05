using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using RandomUserResponse.Models;
using RandomUserResponse.Services;
using System.Threading.Tasks;

namespace RandomUserResponse.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IRandomUserService _userService;

        public HomeController(ILogger<HomeController> logger, IRandomUserService userService)
        {
            _logger = logger;
            _userService = userService;
        }

        // Index actualizado para mostrar usuarios de la API
        public async Task<IActionResult> Index(int page = 1, int pageSize = 5)
        {
            var users = await _userService.GetUsersAsync(page, pageSize);
            return View(users);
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
