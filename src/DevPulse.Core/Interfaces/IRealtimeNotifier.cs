using DevPulse.Core.DTOs;

namespace DevPulse.Core.Interfaces;

public interface IRealtimeNotifier
{
    Task BroadcastLiveStatsAsync();
    Task NotifyNewContactMessageAsync(ContactMessageDto message);
}
