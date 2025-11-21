
namespace EventEase.Client.Utils;

public static class Routes
{
    public static string EventDetailsUrl(int eventId) => $"/events/{eventId}";
    public static string EventRegistrationUrl(int eventId) => $"/events/{eventId}/register";
}

