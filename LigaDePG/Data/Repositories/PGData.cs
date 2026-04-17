using LigaDePG.Data;
using LigaDePG.Models;
using Microsoft.EntityFrameworkCore;

namespace LigaDePG.Data.Repositories
{
    public class PGData
    {
        private readonly AppDbContext _context;

        public PGData(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<PG>> GetAllAsync()
        {
            return await _context.PGs
                .Include(x => x.Pontuacoes)
                .ToListAsync();
        }

        public async Task<PG?> GetByIdAsync(int id)
        {
            return await _context.PGs
                .Include(x => x.Pontuacoes)
                .FirstOrDefaultAsync(x => x.IdPG == id);
        }

        public async Task AddAsync(PG model)
        {
            await _context.PGs.AddAsync(model);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(PG model)
        {
            _context.PGs.Update(model);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(PG model)
        {
            _context.PGs.Remove(model);
            await _context.SaveChangesAsync();
        }
    }
}