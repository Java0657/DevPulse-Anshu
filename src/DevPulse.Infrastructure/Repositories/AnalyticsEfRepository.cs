using DevPulse.Core.DTOs;
using DevPulse.Core.Interfaces;
using DevPulse.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DevPulse.Infrastructure.Repositories;

/// <summary>EF Core analytics fallback when SQL Server stored procedures are unavailable (e.g. SQLite dev).</summary>
public class AnalyticsEfRepository : IAnalyticsRepository
{
    private readonly ApplicationDbContext _context;

    public AnalyticsEfRepository(ApplicationDbContext context) => _context = context;

    public async Task<DashboardAnalyticsDto> GetDashboardStatsAsync()
    {
        return new DashboardAnalyticsDto
        {
            TotalProjects = await _context.Projects.CountAsync(),
            PublishedProjects = await _context.Projects.CountAsync(p => p.IsPublished),
            TotalSkills = await _context.Skills.CountAsync(),
            TotalExperiences = await _context.Experiences.CountAsync(),
            TotalContactMessages = await _context.ContactMessages.CountAsync(),
            UnreadContactMessages = await _context.ContactMessages.CountAsync(c => !c.IsRead),
            TotalProjectViews = await _context.Projects.SumAsync(p => p.ViewCount),
            TotalSiteVisits = await _context.SiteVisits.CountAsync()
        };
    }

    public async Task<IEnumerable<ProjectViewCountDto>> GetProjectViewCountsAsync(int top = 10)
    {
        return await _context.Projects
            .OrderByDescending(p => p.ViewCount)
            .ThenBy(p => p.Title)
            .Take(top)
            .Select(p => new ProjectViewCountDto
            {
                ProjectId = p.Id,
                Title = p.Title,
                ViewCount = p.ViewCount,
                Category = p.Category
            })
            .ToListAsync();
    }

    public async Task<IEnumerable<SkillDistributionDto>> GetSkillDistributionAsync()
    {
        return await _context.Skills
            .GroupBy(s => s.Category)
            .Select(g => new SkillDistributionDto
            {
                Category = g.Key,
                SkillCount = g.Count(),
                AverageProficiency = g.Average(s => (double)s.ProficiencyLevel)
            })
            .OrderBy(x => x.Category)
            .ToListAsync();
    }

    public async Task<ContactSummaryDto> GetContactMessagesSummaryAsync()
    {
        var todayStart = DateTime.UtcNow.Date;
        var weekStart = todayStart.AddDays(-7);

        return new ContactSummaryDto
        {
            TotalMessages = await _context.ContactMessages.CountAsync(),
            UnreadMessages = await _context.ContactMessages.CountAsync(c => !c.IsRead),
            TodayMessages = await _context.ContactMessages.CountAsync(c => c.CreatedAt >= todayStart),
            ThisWeekMessages = await _context.ContactMessages.CountAsync(c => c.CreatedAt >= weekStart)
        };
    }

    public async Task<IEnumerable<DailyVisitStatDto>> GetVisitorStatsByDateAsync(int days = 30)
    {
        if (days < 1) days = 1;
        if (days > 365) days = 365;

        var startDate = DateTime.UtcNow.Date.AddDays(-(days - 1));

        var visits = await _context.SiteVisits
            .Where(v => v.VisitedAt >= startDate)
            .GroupBy(v => v.VisitedAt.Date)
            .Select(g => new { Date = g.Key, Count = g.Count() })
            .ToListAsync();

        var visitMap = visits.ToDictionary(v => v.Date, v => v.Count);
        var results = new List<DailyVisitStatDto>();

        for (var date = startDate; date <= DateTime.UtcNow.Date; date = date.AddDays(1))
        {
            results.Add(new DailyVisitStatDto
            {
                VisitDate = date,
                VisitCount = visitMap.GetValueOrDefault(date, 0)
            });
        }

        return results;
    }
}
