using LigaDePG.Data;
using LigaDePG.Models;
using Microsoft.EntityFrameworkCore;

namespace LigaDePG.Data.Repositories
{
    public class PontuacaoData
    {
        private readonly AppDbContext _context;

        public PontuacaoData(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Pontuacao>> GetAllAsync()
        {
            return await _context.Pontuacoes
                .Include(x => x.PG)
                .ToListAsync();
        }

        public async Task<Pontuacao?> GetByIdAsync(int id)
        {
            return await _context.Pontuacoes
                .Include(x => x.PG)
                .FirstOrDefaultAsync(x => x.IdPontuacao == id);
        }

        public async Task AddAsync(Pontuacao model)
        {
            await _context.Pontuacoes.AddAsync(model);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Pontuacao model)
        {
            _context.Pontuacoes.Update(model);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Pontuacao model)
        {
            _context.Pontuacoes.Remove(model);
            await _context.SaveChangesAsync();
        }
    }
}