using LigaDePG.DTOs.Pontuacao;
using LigaDePG.DTOs.Pontuacao;
using LigaDePG.Services;
using Microsoft.AspNetCore.Mvc;

namespace LigaDePG.Controllers
{
    public class PontuacaoController : Controller
    {
        private readonly PontuacaoService _service;

        public PontuacaoController(PontuacaoService service)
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
        public async Task<IActionResult> Create(PontuacaoCreateDTO dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            var ok = await _service.CreateAsync(dto);
            if (!ok)
            {
                ModelState.AddModelError("", "PG não encontrado.");
                return View(dto);
            }

            return RedirectToAction(nameof(Index));
        }
    }
}