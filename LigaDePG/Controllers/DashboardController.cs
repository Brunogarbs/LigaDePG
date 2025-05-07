using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

public class DashboardController : Controller
{
    private readonly AppDbContext _context;

    public DashboardController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var ranking = await _context.PGs
            .Select(pg => new RankingItemViewModel
            {
                ID_PG = pg.ID_PG,
                Nome_PG = pg.Nome_PG,
                TotalPontos = pg.Pontuacoes.Sum(p => p.Pontos),
                Imagem = pg.Imagem
            })
            .OrderByDescending(r => r.TotalPontos)
            .ToListAsync();

        var viewModel = new DashboardViewModel
        {
            Ranking = ranking
        };

        return View(viewModel);
    }
public class DashboardViewModel
    {
        public required List<RankingItemViewModel> Ranking { get; set; }
    }

    public class RankingItemViewModel
    {
        public int ID_PG { get; set; }
        public string? Nome_PG { get; set; }
        public int TotalPontos { get; set; }
        public byte[]? Imagem { get; set; }
    }


}
