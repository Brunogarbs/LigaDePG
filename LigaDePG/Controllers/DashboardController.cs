using LigaDePG.Services;
using Microsoft.AspNetCore.Mvc;

namespace LigaDePG.Controllers
{
    public class DashboardController : Controller
    {
        private readonly DashboardService _service;

        public DashboardController(DashboardService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index()
        {
            var viewModel = await _service.GetDashboardAsync();
            return View(viewModel);
        }
    }
}