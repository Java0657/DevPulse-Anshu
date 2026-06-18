using DevPulse.Core.Entities;
using DevPulse.Core.Interfaces;
using DevPulse.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DevPulse.Infrastructure.Repositories;

public class SkillRepository : ISkillRepository
{
    private readonly ApplicationDbContext _context;

    public SkillRepository(ApplicationDbContext context) => _context = context;

    public async Task<IEnumerable<Skill>> GetAllAsync(string? category = null)
    {
        var query = _context.Skills.AsQueryable();

        if (!string.IsNullOrWhiteSpace(category))
            query = query.Where(s => s.Category == category);

        return await query
            .OrderBy(s => s.DisplayOrder)
            .ThenBy(s => s.Name)
            .ToListAsync();
    }

    public async Task<Skill?> GetByIdAsync(int id) =>
        await _context.Skills.FindAsync(id);

    public async Task<Skill> CreateAsync(Skill skill)
    {
        _context.Skills.Add(skill);
        await _context.SaveChangesAsync();
        return skill;
    }

    public async Task<Skill?> UpdateAsync(int id, Skill skill)
    {
        var existing = await _context.Skills.FindAsync(id);
        if (existing is null) return null;

        existing.Name = skill.Name;
        existing.Category = skill.Category;
        existing.ProficiencyLevel = skill.ProficiencyLevel;
        existing.DisplayOrder = skill.DisplayOrder;
        existing.IconClass = skill.IconClass;
        existing.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var skill = await _context.Skills.FindAsync(id);
        if (skill is null) return false;

        _context.Skills.Remove(skill);
        await _context.SaveChangesAsync();
        return true;
    }
}
