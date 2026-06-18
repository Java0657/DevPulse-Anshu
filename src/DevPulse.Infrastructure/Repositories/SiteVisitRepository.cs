using DevPulse.Core.Entities;
using DevPulse.Core.Interfaces;
using DevPulse.Infrastructure.Data;

namespace DevPulse.Infrastructure.Repositories;

public class SiteVisitRepository : ISiteVisitRepository
{
    private readonly ApplicationDbContext _context;

    public SiteVisitRepository(ApplicationDbContext context) => _context = context;

    public async Task LogVisitAsync(string pagePath)
    {
        _context.SiteVisits.Add(new SiteVisit
        {
            PagePath = pagePath,
            VisitedAt = DateTime.UtcNow
        });

        await _context.SaveChangesAsync();
    }
}
