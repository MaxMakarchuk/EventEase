using EventEase.Client.Models;

namespace EventEase.Client.Services;

public interface IEventService
{
    Task<List<EventEase.Client.Models.Event>> GetEventsAsync(CancellationToken ct = default);
    Task<EventEase.Client.Models.Event?> GetEventByIdAsync(int id, CancellationToken ct = default);
}
