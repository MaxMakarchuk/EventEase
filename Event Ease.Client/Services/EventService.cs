
using System.Net.Http.Json;
using EventEase.Client.Models;

namespace EventEase.Client.Services;

public class EventService : IEventService
{
    private readonly HttpClient _http;
    private const string DataPath = "data/events.sample.json";

    private List<EventEase.Client.Models.Event>? _cache;

    public EventService(HttpClient http) => _http = http;

    public async Task<List<EventEase.Client.Models.Event>> GetEventsAsync(CancellationToken ct = default)
    {
        if (_cache is not null) return _cache;

        var events = await _http.GetFromJsonAsync<List<EventEase.Client.Models.Event>>(DataPath, cancellationToken: ct);
        _cache = events ?? new List<EventEase.Client.Models.Event>();
        return _cache;
    }

    public async Task<EventEase.Client.Models.Event?> GetEventByIdAsync(int id, CancellationToken ct = default)
    {
        var events = _cache ?? await GetEventsAsync(ct);
        return events.FirstOrDefault(e => e.Id == id);
    }

    Task<List<Models.Event>> IEventService.GetEventsAsync(CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    Task<Models.Event?> IEventService.GetEventByIdAsync(int id, CancellationToken ct)
    {
        throw new NotImplementedException();
    }
}

