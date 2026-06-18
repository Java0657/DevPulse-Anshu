using DevPulse.API.Hubs;
using DevPulse.Core.DTOs;
using DevPulse.Core.Interfaces;
using Microsoft.AspNetCore.SignalR;

namespace DevPulse.API.Services;

public class RealtimeNotifierService : IRealtimeNotifier
{
    private readonly IHubContext<LiveVisitorHub> _hubContext;
    private readonly IAnalyticsRepository _analyticsRepository;
    private readonly ILiveVisitorTracker _visitorTracker;

    public RealtimeNotifierService(
        IHubContext<LiveVisitorHub> hubContext,
        IAnalyticsRepository analyticsRepository,
        ILiveVisitorTracker visitorTracker)
    {
        _hubContext = hubContext;
        _analyticsRepository = analyticsRepository;
        _visitorTracker = visitorTracker;
    }

    public async Task BroadcastLiveStatsAsync()
    {
        var dashboard = await _analyticsRepository.GetDashboardStatsAsync();

        var stats = new LiveStatsDto
        {
            LiveVisitors = _visitorTracker.Count,
            TotalSiteVisits = dashboard.TotalSiteVisits
        };

        await _hubContext.Clients.All.SendAsync("LiveStatsUpdated", stats);
        await _hubContext.Clients.All.SendAsync("VisitorCountUpdated", stats.LiveVisitors);
    }

    public async Task NotifyNewContactMessageAsync(ContactMessageDto message)
    {
        var notification = new ContactNotificationDto
        {
            Id = message.Id,
            Name = message.Name,
            Email = message.Email,
            Subject = message.Subject,
            Message = message.Message,
            CreatedAt = message.CreatedAt
        };

        await _hubContext.Clients.Group(LiveVisitorHub.AdminGroup)
            .SendAsync("NewContactMessage", notification);
    }
}
