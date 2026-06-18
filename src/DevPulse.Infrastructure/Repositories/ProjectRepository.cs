using DevPulse.Core.Entities;
using DevPulse.Core.Interfaces;
using DevPulse.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DevPulse.Infrastructure.Repositories;

public class ProjectRepository : IProjectRepository
{
    private readonly ApplicationDbContext _context;

    public ProjectRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Project>> GetAllAsync(bool publishedOnly = false)
    {
        var query = _context.Projects.AsQueryable();

        if (publishedOnly)
            query = query.Where(p => p.IsPublished);

        return await query
            .OrderBy(p => p.DisplayOrder)
            .ThenByDescending(p => p.CreatedAt)
            .ToListAsync();
    }

    public async Task<Project?> GetByIdAsync(int id) =>
        await _context.Projects.FindAsync(id);

    public async Task<Project> CreateAsync(Project project)
    {
        _context.Projects.Add(project);
        await _context.SaveChangesAsync();
        return project;
    }

    public async Task<Project?> UpdateAsync(int id, Project project)
    {
        var existing = await _context.Projects.FindAsync(id);
        if (existing is null) return null;

        existing.Title = project.Title;
        existing.Description = project.Description;
        existing.LongDescription = project.LongDescription;
        existing.Technologies = project.Technologies;
        existing.GitHubUrl = project.GitHubUrl;
        existing.LiveUrl = project.LiveUrl;
        existing.ImageUrl = project.ImageUrl;
        existing.Category = project.Category;
        existing.DisplayOrder = project.DisplayOrder;
        existing.IsFeatured = project.IsFeatured;
        existing.IsPublished = project.IsPublished;
        existing.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var project = await _context.Projects.FindAsync(id);
        if (project is null) return false;

        _context.Projects.Remove(project);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task IncrementViewCountAsync(int id)
    {
        var project = await _context.Projects.FindAsync(id);
        if (project is null) return;

        project.ViewCount++;
        project.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
    }
}
