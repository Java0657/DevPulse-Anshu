using DevPulse.Core.DTOs;
using DevPulse.Core.Interfaces;

namespace DevPulse.Infrastructure.Services;

public class AnalyticsService : IAnalyticsService
{
    private readonly IAnalyticsRepository _analyticsRepository;
    private readonly ISiteVisitRepository _siteVisitRepository;

    public AnalyticsService(
        IAnalyticsRepository analyticsRepository,
        ISiteVisitRepository siteVisitRepository)
    {
        _analyticsRepository = analyticsRepository;
        _siteVisitRepository = siteVisitRepository;
    }

    public async Task TrackVisitAsync(string pagePath)
    {
        var path = string.IsNullOrWhiteSpace(pagePath) ? "/" : pagePath.Trim();
        if (path.Length > 300)
            path = path[..300];

        await _siteVisitRepository.LogVisitAsync(path);
    }

    public Task<DashboardAnalyticsDto> GetDashboardAsync() =>
        _analyticsRepository.GetDashboardStatsAsync();

    public Task<IEnumerable<ProjectViewCountDto>> GetProjectViewCountsAsync(int top = 10) =>
        _analyticsRepository.GetProjectViewCountsAsync(top);

    public Task<IEnumerable<SkillDistributionDto>> GetSkillDistributionAsync() =>
        _analyticsRepository.GetSkillDistributionAsync();

    public Task<ContactSummaryDto> GetContactSummaryAsync() =>
        _analyticsRepository.GetContactMessagesSummaryAsync();

    public Task<IEnumerable<DailyVisitStatDto>> GetVisitorStatsAsync(int days = 30) =>
        _analyticsRepository.GetVisitorStatsByDateAsync(days);
}
