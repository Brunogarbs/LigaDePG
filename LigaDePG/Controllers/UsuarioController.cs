using LigaDePG.DTOs.Usuario;
using LigaDePG.DTOs.Usuario;
using LigaDePG.Services;
using Microsoft.AspNetCore.Mvc;

namespace LigaDePG.Controllers
{
    public class UsuarioController : Controller
    {
        private readonly UsuarioService _service;

        public UsuarioController(UsuarioService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(UsuarioCreateDTO dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            var ok = await _service.CreateAsync(dto);
            if (!ok)
            {
                ModelState.AddModelError("", "Usuário já existe.");
                return View(dto);
            }

            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(UsuarioLoginDTO dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            var user = await _service.LoginAsync(dto);
            if (user == null)
            {
                ModelState.AddModelError("", "Usuário ou senha inválidos.");
                return View(dto);
            }

            return RedirectToAction("Index", "Home");
        }
    }
}