namespace DevPulse.Core.DTOs;

public class ContactNotificationDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class LiveStatsDto
{
    public int LiveVisitors { get; set; }
    public int TotalSiteVisits { get; set; }
}
