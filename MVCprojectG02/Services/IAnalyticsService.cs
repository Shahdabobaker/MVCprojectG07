using MVCprojectG02.ViewModels;

namespace MVCprojectG02.Services;

public interface IAnalyticsService
{
    Task<AnalyticsViewModel> GetAnalyticsAsync();
}