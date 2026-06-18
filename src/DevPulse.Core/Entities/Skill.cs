namespace DevPulse.Core.Entities;

public class Skill : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public int ProficiencyLevel { get; set; }
    public int DisplayOrder { get; set; }
    public string? IconClass { get; set; }
}
