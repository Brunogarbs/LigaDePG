using LigaDePG.DTOs.PG;
using LigaDePG.Services;
using Microsoft.AspNetCore.Mvc;

namespace LigaDePG.Controllers
{
    public class PGController : Controller
    {
        private readonly PGService _service;

        public PGController(PGService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index()
        {
            var dados = await _service.GetAllAsync();
            return View(dados);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(PGCreateDTO dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            await _service.CreateAsync(dto);
            return RedirectToAction(nameof(Index));
        }
    }
}