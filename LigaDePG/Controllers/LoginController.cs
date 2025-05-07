using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

public class LoginController : Controller
{
    private readonly AppDbContext _context;

    public LoginController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(string username, string senha)
    {
        Console.WriteLine(username);
        Console.WriteLine(senha);
        var user = await _context.Usuarios.FirstOrDefaultAsync(u => u.Usuario == username);

        if (user == null || !BCrypt.Net.BCrypt.Verify(senha, user.Senha))
        {
            ViewBag.Erro = "Login inválido!";
            return View("Index");
        }

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, user.Usuario!),
            new Claim("Username", user.Usuario!)
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

        return RedirectToAction("Index", "Dashboard");
    }

    [Authorize]
    [HttpGet]
    public IActionResult Registrar()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Registrar(Usuarios model)
    {
        if (ModelState.IsValid)
        {
            var usuarioExistente = await _context.Usuarios.FirstOrDefaultAsync(u => u.Usuario == model.Usuario);
            if (usuarioExistente != null)
            {
                ViewBag.Erro = ("Nome de usuário já está em uso.");
                return View(model);
            }

            var senhaHash = BCrypt.Net.BCrypt.HashPassword(model.Senha);

            var novoUsuario = new Usuarios
            {
                Usuario = model.Usuario,
                Senha = senhaHash
            };

            _context.Usuarios.Add(novoUsuario);
            await _context.SaveChangesAsync();


            return RedirectToAction("Index", "Dashboard");
        }

        return View(model);
    }

    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Dashboard");
    }
}
