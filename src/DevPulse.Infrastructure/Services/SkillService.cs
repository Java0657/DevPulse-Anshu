using DevPulse.Core.DTOs;
using DevPulse.Core.Entities;
using DevPulse.Core.Exceptions;
using DevPulse.Core.Interfaces;

namespace DevPulse.Infrastructure.Services;

public class SkillService : ISkillService
{
    private readonly ISkillRepository _repository;

    public SkillService(ISkillRepository repository) => _repository = repository;

    public async Task<IEnumerable<SkillDto>> GetAllAsync(string? category = null)
    {
        var skills = await _repository.GetAllAsync(category);
        return skills.Select(MapToDto);
    }

    public async Task<SkillDto?> GetByIdAsync(int id)
    {
        var skill = await _repository.GetByIdAsync(id);
        return skill is null ? null : MapToDto(skill);
    }

    public async Task<SkillDto> CreateAsync(CreateSkillDto dto)
    {
        Validate(dto.Name, dto.Category, dto.ProficiencyLevel);

        var skill = new Skill
        {
            Name = dto.Name.Trim(),
            Category = dto.Category.Trim(),
            ProficiencyLevel = dto.ProficiencyLevel,
            DisplayOrder = dto.DisplayOrder,
            IconClass = dto.IconClass?.Trim()
        };

        var created = await _repository.CreateAsync(skill);
        return MapToDto(created);
    }

    public async Task<SkillDto?> UpdateAsync(int id, UpdateSkillDto dto)
    {
        Validate(dto.Name, dto.Category, dto.ProficiencyLevel);

        var skill = new Skill
        {
            Name = dto.Name.Trim(),
            Category = dto.Category.Trim(),
            ProficiencyLevel = dto.ProficiencyLevel,
            DisplayOrder = dto.DisplayOrder,
            IconClass = dto.IconClass?.Trim()
        };

        var updated = await _repository.UpdateAsync(id, skill);
        return updated is null ? null : MapToDto(updated);
    }

    public async Task<bool> DeleteAsync(int id) => await _repository.DeleteAsync(id);

    private static void Validate(string name, string category, int proficiency)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(name))
            errors.Add("Name is required.");
        if (string.IsNullOrWhiteSpace(category))
            errors.Add("Category is required.");
        if (proficiency is < 0 or > 100)
            errors.Add("Proficiency level must be between 0 and 100.");

        if (errors.Count > 0)
            throw new ValidationException(errors);
    }

    private static SkillDto MapToDto(Skill skill) => new()
    {
        Id = skill.Id,
        Name = skill.Name,
        Category = skill.Category,
        ProficiencyLevel = skill.ProficiencyLevel,
        DisplayOrder = skill.DisplayOrder,
        IconClass = skill.IconClass
    };
}
