using LigaDePG.Data.Repositories;
using LigaDePG.DTOs.PG;
using LigaDePG.Models;

namespace LigaDePG.Services
{
    public class PGService
    {
        private readonly PGData _pgData;

        public PGService(PGData pgData)
        {
            _pgData = pgData;
        }

        public async Task<List<PGResponseDTO>> GetAllAsync()
        {
            var list = await _pgData.GetAllAsync();

            return list.Select(x => new PGResponseDTO
            {
                IdPG = x.IdPG,
                NomePG = x.NomePG,
                TotalPontuacao = x.Pontuacoes.Sum(p => p.Pontos)
            }).ToList();
        }

        public async Task<bool> CreateAsync(PGCreateDTO dto)
        {
            byte[]? imagemBytes = null;

            if (dto.Imagem != null)
            {
                using var ms = new MemoryStream();
                await dto.Imagem.CopyToAsync(ms);
                imagemBytes = ms.ToArray();
            }

            var model = new PG
            {
                NomePG = dto.NomePG,
                Imagem = imagemBytes
            };

            await _pgData.AddAsync(model);
            return true;
        }
    }
}