namespace LigaDePG.DTOs.Pontuacao
{
    public class PontuacaoUpdateDTO
    {
        public int IdPontuacao { get; set; }
        public string? Evento { get; set; }
        public int Pontos { get; set; }
        public int IdPG { get; set; }
        public string? Usuario { get; set; }
    }
}