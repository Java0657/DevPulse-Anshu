using DevPulse.Core.DTOs;
using DevPulse.Core.Entities;
using DevPulse.Core.Exceptions;
using DevPulse.Core.Interfaces;

namespace DevPulse.Infrastructure.Services;

public class ProjectService : IProjectService
{
    private readonly IProjectRepository _projectRepository;

    public ProjectService(IProjectRepository projectRepository)
    {
        _projectRepository = projectRepository;
    }

    public async Task<IEnumerable<ProjectDto>> GetAllAsync(bool publishedOnly = false)
    {
        var projects = await _projectRepository.GetAllAsync(publishedOnly);
        return projects.Select(MapToDto);
    }

    public async Task<ProjectDto?> GetByIdAsync(int id, bool incrementView = false)
    {
        var project = await _projectRepository.GetByIdAsync(id);
        if (project is null) return null;

        if (incrementView)
            await _projectRepository.IncrementViewCountAsync(id);

        return MapToDto(project);
    }

    public async Task<ProjectDto> CreateAsync(CreateProjectDto dto)
    {
        ValidateProject(dto.Title, dto.Description, dto.Technologies);

        var project = new Project
        {
            Title = dto.Title.Trim(),
            Description = dto.Description.Trim(),
            LongDescription = dto.LongDescription?.Trim(),
            Technologies = dto.Technologies.Trim(),
            GitHubUrl = dto.GitHubUrl?.Trim(),
            LiveUrl = dto.LiveUrl?.Trim(),
            ImageUrl = dto.ImageUrl?.Trim(),
            Category = dto.Category.Trim(),
            DisplayOrder = dto.DisplayOrder,
            IsFeatured = dto.IsFeatured,
            IsPublished = dto.IsPublished
        };

        var created = await _projectRepository.CreateAsync(project);
        return MapToDto(created);
    }

    public async Task<ProjectDto?> UpdateAsync(int id, UpdateProjectDto dto)
    {
        ValidateProject(dto.Title, dto.Description, dto.Technologies);

        var project = new Project
        {
            Title = dto.Title.Trim(),
            Description = dto.Description.Trim(),
            LongDescription = dto.LongDescription?.Trim(),
            Technologies = dto.Technologies.Trim(),
            GitHubUrl = dto.GitHubUrl?.Trim(),
            LiveUrl = dto.LiveUrl?.Trim(),
            ImageUrl = dto.ImageUrl?.Trim(),
            Category = dto.Category.Trim(),
            DisplayOrder = dto.DisplayOrder,
            IsFeatured = dto.IsFeatured,
            IsPublished = dto.IsPublished
        };

        var updated = await _projectRepository.UpdateAsync(id, project);
        return updated is null ? null : MapToDto(updated);
    }

    public async Task<bool> DeleteAsync(int id) =>
        await _projectRepository.DeleteAsync(id);

    private static void ValidateProject(string title, string description, string technologies)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(title))
            errors.Add("Title is required.");
        if (string.IsNullOrWhiteSpace(description))
            errors.Add("Description is required.");
        if (string.IsNullOrWhiteSpace(technologies))
            errors.Add("Technologies is required.");

        if (errors.Count > 0)
            throw new ValidationException(errors);
    }

    private static ProjectDto MapToDto(Project project) => new()
    {
        Id = project.Id,
        Title = project.Title,
        Description = project.Description,
        LongDescription = project.LongDescription,
        Technologies = project.Technologies,
        GitHubUrl = project.GitHubUrl,
        LiveUrl = project.LiveUrl,
        ImageUrl = project.ImageUrl,
        Category = project.Category,
        DisplayOrder = project.DisplayOrder,
        IsFeatured = project.IsFeatured,
        IsPublished = project.IsPublished,
        ViewCount = project.ViewCount,
        CreatedAt = project.CreatedAt
    };
}
