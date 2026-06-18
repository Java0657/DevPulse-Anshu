namespace DevPulse.Core.Entities;

public class SiteVisit : BaseEntity
{
    public string PagePath { get; set; } = "/";
    public DateTime VisitedAt { get; set; } = DateTime.UtcNow;
}
