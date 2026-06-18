using DevPulse.Core.Interfaces;
using DevPulse.API.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace DevPulse.API.Hubs;

public class LiveVisitorHub : Hub
{
    private readonly ILiveVisitorTracker _tracker;

    public LiveVisitorHub(ILiveVisitorTracker tracker) => _tracker = tracker;

    public const string AdminGroup = "admins";

    public override async Task OnConnectedAsync()
    {
        _tracker.Add(Context.ConnectionId);
        await Clients.All.SendAsync("VisitorCountUpdated", _tracker.Count);
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        _tracker.Remove(Context.ConnectionId);
        await Clients.All.SendAsync("VisitorCountUpdated", _tracker.Count);
        await base.OnDisconnectedAsync(exception);
    }

    public async Task JoinAdminGroup()
    {
        if (Context.User?.IsInRole("Admin") == true)
            await Groups.AddToGroupAsync(Context.ConnectionId, AdminGroup);
    }
}
