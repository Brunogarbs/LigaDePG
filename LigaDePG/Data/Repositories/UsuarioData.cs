using LigaDePG.Data;
using LigaDePG.Models;
using Microsoft.EntityFrameworkCore;

namespace LigaDePG.Data.Repositories
{
    public class UsuarioData
    {
        private readonly AppDbContext _context;

        public UsuarioData(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Usuario>> GetAllAsync()
        {
            return await _context.Usuarios.ToListAsync();
        }

        public async Task<Usuario?> GetByIdAsync(int id)
        {
            return await _context.Usuarios.FirstOrDefaultAsync(x => x.IdUsuario == id);
        }

        public async Task<Usuario?> GetByUsernameAsync(string username)
        {
            return await _context.Usuarios.FirstOrDefaultAsync(x => x.NomeUsuario == username);
        }

        public async Task AddAsync(Usuario model)
        {
            await _context.Usuarios.AddAsync(model);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Usuario model)
        {
            _context.Usuarios.Update(model);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Usuario model)
        {
            _context.Usuarios.Remove(model);
            await _context.SaveChangesAsync();
        }
    }
}