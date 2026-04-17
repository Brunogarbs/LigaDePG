using LigaDePG.DTOs.Dashboard;
using Microsoft.EntityFrameworkCore;

namespace LigaDePG.Data.Repositories
{
    public class DashboardData
    {
        private readonly AppDbContext _context;

        public DashboardData(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<RankingItemViewModel>> GetRankingAsync()
        {
            return await _context.PGs
                .Select(pg => new RankingItemViewModel
                {
                    IdPG = pg.IdPG,
                    NomePG = pg.NomePG,
                    TotalPontos = pg.Pontuacoes.Sum(p => p.Pontos),
                    Imagem = pg.Imagem
                })
                .OrderByDescending(r => r.TotalPontos)
                .ToListAsync();
        }
    }
}