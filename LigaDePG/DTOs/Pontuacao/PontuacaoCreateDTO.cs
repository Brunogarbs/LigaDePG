namespace LigaDePG.DTOs.Pontuacao
{
    public class PontuacaoCreateDTO
    {
        public string? Evento { get; set; }
        public int Pontos { get; set; }
        public int IdPG { get; set; }
        public string? Usuario { get; set; }
    }
}