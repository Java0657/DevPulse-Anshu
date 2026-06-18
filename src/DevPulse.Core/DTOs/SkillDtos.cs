namespace DevPulse.Core.DTOs;

public class SkillDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public int ProficiencyLevel { get; set; }
    public int DisplayOrder { get; set; }
    public string? IconClass { get; set; }
}

public class CreateSkillDto
{
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public int ProficiencyLevel { get; set; }
    public int DisplayOrder { get; set; }
    public string? IconClass { get; set; }
}

public class UpdateSkillDto
{
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public int ProficiencyLevel { get; set; }
    public int DisplayOrder { get; set; }
    public string? IconClass { get; set; }
}
