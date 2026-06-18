using DevPulse.Core.Entities;
using DevPulse.Core.Interfaces;
using DevPulse.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DevPulse.Infrastructure.Repositories;

public class ExperienceRepository : IExperienceRepository
{
    private readonly ApplicationDbContext _context;

    public ExperienceRepository(ApplicationDbContext context) => _context = context;

    public async Task<IEnumerable<Experience>> GetAllAsync() =>
        await _context.Experiences
            .OrderByDescending(e => e.IsCurrent)
            .ThenByDescending(e => e.StartDate)
            .ThenBy(e => e.DisplayOrder)
            .ToListAsync();

    public async Task<Experience?> GetByIdAsync(int id) =>
        await _context.Experiences.FindAsync(id);

    public async Task<Experience> CreateAsync(Experience experience)
    {
        _context.Experiences.Add(experience);
        await _context.SaveChangesAsync();
        return experience;
    }

    public async Task<Experience?> UpdateAsync(int id, Experience experience)
    {
        var existing = await _context.Experiences.FindAsync(id);
        if (existing is null) return null;

        existing.Company = experience.Company;
        existing.Role = experience.Role;
        existing.Description = experience.Description;
        existing.StartDate = experience.StartDate;
        existing.EndDate = experience.EndDate;
        existing.IsCurrent = experience.IsCurrent;
        existing.DisplayOrder = experience.DisplayOrder;
        existing.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var experience = await _context.Experiences.FindAsync(id);
        if (experience is null) return false;

        _context.Experiences.Remove(experience);
        await _context.SaveChangesAsync();
        return true;
    }
}
