using DevPulse.Core.DTOs;
using DevPulse.Core.Entities;
using DevPulse.Core.Exceptions;
using DevPulse.Core.Interfaces;

namespace DevPulse.Infrastructure.Services;

public class ExperienceService : IExperienceService
{
    private readonly IExperienceRepository _repository;

    public ExperienceService(IExperienceRepository repository) => _repository = repository;

    public async Task<IEnumerable<ExperienceDto>> GetAllAsync()
    {
        var items = await _repository.GetAllAsync();
        return items.Select(MapToDto);
    }

    public async Task<ExperienceDto?> GetByIdAsync(int id)
    {
        var item = await _repository.GetByIdAsync(id);
        return item is null ? null : MapToDto(item);
    }

    public async Task<ExperienceDto> CreateAsync(CreateExperienceDto dto)
    {
        Validate(dto.Company, dto.Role, dto.Description, dto.StartDate, dto.EndDate, dto.IsCurrent);

        var experience = new Experience
        {
            Company = dto.Company.Trim(),
            Role = dto.Role.Trim(),
            Description = dto.Description.Trim(),
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            IsCurrent = dto.IsCurrent,
            DisplayOrder = dto.DisplayOrder
        };

        var created = await _repository.CreateAsync(experience);
        return MapToDto(created);
    }

    public async Task<ExperienceDto?> UpdateAsync(int id, UpdateExperienceDto dto)
    {
        Validate(dto.Company, dto.Role, dto.Description, dto.StartDate, dto.EndDate, dto.IsCurrent);

        var experience = new Experience
        {
            Company = dto.Company.Trim(),
            Role = dto.Role.Trim(),
            Description = dto.Description.Trim(),
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            IsCurrent = dto.IsCurrent,
            DisplayOrder = dto.DisplayOrder
        };

        var updated = await _repository.UpdateAsync(id, experience);
        return updated is null ? null : MapToDto(updated);
    }

    public async Task<bool> DeleteAsync(int id) => await _repository.DeleteAsync(id);

    private static void Validate(
        string company, string role, string description,
        DateTime startDate, DateTime? endDate, bool isCurrent)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(company))
            errors.Add("Company is required.");
        if (string.IsNullOrWhiteSpace(role))
            errors.Add("Role is required.");
        if (string.IsNullOrWhiteSpace(description))
            errors.Add("Description is required.");
        if (!isCurrent && endDate.HasValue && endDate < startDate)
            errors.Add("End date cannot be before start date.");

        if (errors.Count > 0)
            throw new ValidationException(errors);
    }

    private static ExperienceDto MapToDto(Experience experience) => new()
    {
        Id = experience.Id,
        Company = experience.Company,
        Role = experience.Role,
        Description = experience.Description,
        StartDate = experience.StartDate,
        EndDate = experience.EndDate,
        IsCurrent = experience.IsCurrent,
        DisplayOrder = experience.DisplayOrder
    };
}
