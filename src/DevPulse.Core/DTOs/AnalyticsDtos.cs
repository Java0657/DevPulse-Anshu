namespace DevPulse.Core.DTOs;

public class DashboardAnalyticsDto
{
    public int TotalProjects { get; set; }
    public int PublishedProjects { get; set; }
    public int TotalSkills { get; set; }
    public int TotalExperiences { get; set; }
    public int TotalContactMessages { get; set; }
    public int UnreadContactMessages { get; set; }
    public int TotalProjectViews { get; set; }
    public int TotalSiteVisits { get; set; }
}

public class ProjectViewCountDto
{
    public int ProjectId { get; set; }
    public string Title { get; set; } = string.Empty;
    public int ViewCount { get; set; }
    public string Category { get; set; } = string.Empty;
}

public class SkillDistributionDto
{
    public string Category { get; set; } = string.Empty;
    public int SkillCount { get; set; }
    public double AverageProficiency { get; set; }
}

public class DailyVisitStatDto
{
    public DateTime VisitDate { get; set; }
    public int VisitCount { get; set; }
}

public class TrackVisitDto
{
    public string PagePath { get; set; } = "/";
}
