using LigaDePG.DTOs.Pontuacao;
using LigaDePG.Data.Repositories;
using LigaDePG.DTOs.Pontuacao;
using LigaDePG.Models;

namespace LigaDePG.Services
{
    public class PontuacaoService
    {
        private readonly PontuacaoData _pontuacaoData;
        private readonly PGData _pgData;

        public PontuacaoService(PontuacaoData pontuacaoData, PGData pgData)
        {
            _pontuacaoData = pontuacaoData;
            _pgData = pgData;
        }

        public async Task<List<PontuacaoResponseDTO>> GetAllAsync()
        {
            var list = await _pontuacaoData.GetAllAsync();

            return list.Select(x => new PontuacaoResponseDTO
            {
                IdPontuacao = x.IdPontuacao,
                Evento = x.Evento,
                Pontos = x.Pontos,
                IdPG = x.IdPG,
                NomePG = x.PG != null ? x.PG.NomePG : null,
                Usuario = x.Usuario
            }).ToList();
        }

        public async Task<bool> CreateAsync(PontuacaoCreateDTO dto)
        {
            var pg = await _pgData.GetByIdAsync(dto.IdPG);
            if (pg == null)
                return false;

            var model = new Pontuacao
            {
                Evento = dto.Evento,
                Pontos = dto.Pontos,
                IdPG = dto.IdPG,
                Usuario = dto.Usuario
            };

            await _pontuacaoData.AddAsync(model);
            return true;
        }
    }
}