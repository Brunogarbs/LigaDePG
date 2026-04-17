namespace LigaDePG.DTOs.Dashboard
{
    public class RankingItemViewModel
    {
        public int IdPG { get; set; }
        public string? NomePG { get; set; }
        public int TotalPontos { get; set; }
        public byte[]? Imagem { get; set; }
    }
}