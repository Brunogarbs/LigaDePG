using LigaDePG.DTOs.Usuario;
using LigaDePG.Data.Repositories;
using LigaDePG.DTOs.Usuario;
using LigaDePG.Models;

namespace LigaDePG.Services
{
    public class UsuarioService
    {
        private readonly UsuarioData _usuarioData;

        public UsuarioService(UsuarioData usuarioData)
        {
            _usuarioData = usuarioData;
        }

        public async Task<bool> CreateAsync(UsuarioCreateDTO dto)
        {
            var existUser = await _usuarioData.GetByUsernameAsync(dto.NomeUsuario);
            if (existUser != null)
                return false;

            var model = new Usuario
            {
                NomeUsuario = dto.NomeUsuario,
                Senha = BCrypt.Net.BCrypt.HashPassword(dto.Senha)
            };

            await _usuarioData.AddAsync(model);
            return true;
        }

        public async Task<Usuario?> LoginAsync(UsuarioLoginDTO dto)
        {
            var user = await _usuarioData.GetByUsernameAsync(dto.NomeUsuario);
            if (user == null)
                return null;

            var senhaValida = BCrypt.Net.BCrypt.Verify(dto.Senha, user.Senha);
            return senhaValida ? user : null;
        }
    }
}