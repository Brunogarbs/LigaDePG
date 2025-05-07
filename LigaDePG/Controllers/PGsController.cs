using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;

public class PGsController : Controller
{
    private readonly AppDbContext _context;

    public PGsController(AppDbContext context)
    {
        _context = context;
    }

    [Authorize]
    public async Task<IActionResult> Index()
    {
        return View(await _context.PGs.ToListAsync());
    }

    [Authorize]
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PG pg, IFormFile? imagemUpload)
    {
        if (imagemUpload != null && imagemUpload.Length > 0)
        {
            using var ms = new MemoryStream();
            await imagemUpload.CopyToAsync(ms);
            pg.Imagem = ms.ToArray();
        }

        if (ModelState.IsValid)
        {
            _context.Add(pg);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        else
        {
            Console.WriteLine("ModelState inválido");
        }

        return View(pg);
    }

    [Authorize]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var pg = await _context.PGs.FindAsync(id);
        if (pg == null) return NotFound();

        return View(pg);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, IFormFile? imagemUpload, string? Nome_PG)
    {
        var pg = await _context.PGs.FindAsync(id);
        if (pg == null) return NotFound();

        if (!string.IsNullOrWhiteSpace(Nome_PG))
        {
            pg.Nome_PG = Nome_PG;
        }

        if (imagemUpload != null && imagemUpload.Length > 0)
        {
            using var ms = new MemoryStream();
            await imagemUpload.CopyToAsync(ms);
            pg.Imagem = ms.ToArray();
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [Authorize]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var pg = await _context.PGs
            .FirstOrDefaultAsync(m => m.ID_PG == id);
        if (pg == null) return NotFound();

        return View(pg);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var pg = await _context.PGs.FindAsync(id);
        _context.PGs.Remove(pg);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
