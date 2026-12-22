using QLChiTieu.Models.ViewModels;

namespace QLChiTieu.Services;

public interface IDashboardService
{
    Task<DashboardViewModel> GetDashboardAsync(int month, int year, CancellationToken cancellationToken = default);
}
