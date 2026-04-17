using LigaDePG.Data.Repositories;
using LigaDePG.DTOs.Dashboard;

namespace LigaDePG.Services
{
    public class DashboardService
    {
        private readonly DashboardData _dashboardData;

        public DashboardService(DashboardData dashboardData)
        {
            _dashboardData = dashboardData;
        }

        public async Task<DashboardViewModel> GetDashboardAsync()
        {
            var ranking = await _dashboardData.GetRankingAsync();

            return new DashboardViewModel
            {
                Ranking = ranking
            };
        }
    }
}