using Microsoft.AspNetCore.Mvc;
using RandomUserResponse.Models;
using RandomUserResponse.Services;
using System.Threading.Tasks;

namespace RandomUserResponse.Controllers
{
    public class UsersController : Controller
    {
        private readonly IRandomUserService _service;

        public UsersController(IRandomUserService service)
        {
            _service = service;
        }

        // Vista de lista de usuarios
        public async Task<IActionResult> Index(int page = 1, int pageSize = 5)
        {
            var vm = await _service.GetUsersAsync(page, pageSize);
            return View(vm);
        }

        // Vista de detalle de usuario
        public async Task<IActionResult> Detail(string id, int page = 1, int pageSize = 5)
        {
            var user = await _service.GetUserByIdAsync(id, page, pageSize);
            if (user == null) return NotFound();
            return View(user);
        }
    }
}
