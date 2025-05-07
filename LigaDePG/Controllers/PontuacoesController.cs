using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;
using System.Linq;
using Microsoft.AspNetCore.Authorization;

public class PontuacoesController : Controller
{
    private readonly AppDbContext _context;

    public PontuacoesController(AppDbContext context)
    {
        _context = context;
    }

    [Authorize]
    public async Task<IActionResult> Index()
    {
        var pontuacoes = _context.Pontuacoes.Include(p => p.PG);
        return View(await pontuacoes.ToListAsync());
    }

    [Authorize]
    public IActionResult Create()
    {
        ViewData["ID_PG"] = new SelectList(_context.PGs, "ID_PG", "Nome_PG");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Evento,Pontos,ID_PG")] Pontuacao pontuacao)
    {
        if (ModelState.IsValid)
        {
            pontuacao.Usuario = User.Identity?.Name;

            _context.Add(pontuacao);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewData["ID_PG"] = new SelectList(_context.PGs, "ID_PG", "Nome_PG", pontuacao.ID_PG);
        return View(pontuacao);
    }

    [Authorize]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var pontuacao = await _context.Pontuacoes.FindAsync(id);
        if (pontuacao == null) return NotFound();

        ViewData["ID_PG"] = new SelectList(_context.PGs, "ID_PG", "Nome_PG", pontuacao.ID_PG);
        return View(pontuacao);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("ID_Pontuacao,Evento,Pontos,ID_PG")] Pontuacao pontuacao)
    {
        if (id != pontuacao.ID_Pontuacao) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(pontuacao);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Pontuacoes.Any(e => e.ID_Pontuacao == id)) return NotFound();
                else throw;
            }
            return RedirectToAction(nameof(Index));
        }
        ViewData["ID_PG"] = new SelectList(_context.PGs, "ID_PG", "Nome_PG", pontuacao.ID_PG);
        return View(pontuacao);
    }

    [Authorize]

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var pontuacao = await _context.Pontuacoes
            .Include(p => p.PG)
            .FirstOrDefaultAsync(m => m.ID_Pontuacao == id);

        if (pontuacao == null) return NotFound();

        return View(pontuacao);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var pontuacao = await _context.Pontuacoes.FindAsync(id);
        _context.Pontuacoes.Remove(pontuacao);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
