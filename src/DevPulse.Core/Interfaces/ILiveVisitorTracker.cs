namespace DevPulse.Core.Interfaces;

public interface ILiveVisitorTracker
{
    int Count { get; }
    void Add(string connectionId);
    void Remove(string connectionId);
}
