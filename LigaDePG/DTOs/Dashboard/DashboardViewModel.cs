namespace LigaDePG.DTOs.Dashboard
{
    public class DashboardViewModel
    {
        public List<RankingItemViewModel> Ranking { get; set; } = new();

        public RankingItemViewModel? PrimeiroLugar => Ranking.ElementAtOrDefault(0);
        public RankingItemViewModel? SegundoLugar => Ranking.ElementAtOrDefault(1);
        public RankingItemViewModel? TerceiroLugar => Ranking.ElementAtOrDefault(2);
    }
}