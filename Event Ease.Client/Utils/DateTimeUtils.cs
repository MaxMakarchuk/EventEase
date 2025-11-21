
using System.Globalization;

namespace EventEase.Client.Utils;

public static class DateTimeUtils
{
    private static readonly CultureInfo Culture = CultureInfo.InvariantCulture;

    public static string FormatRange(DateTimeOffset start, DateTimeOffset? end, string timeZoneLabel = "Europe/Kyiv")
    {
        // Display in user's local time (browser) for now; show target time zone label for clarity.
        // Later you can implement true timezone conversion using server-side helpers or libraries.
        var localStart = start.ToLocalTime();
        var startDate = localStart.ToString("ddd, dd MMM yyyy", Culture);
        var startTime = localStart.ToString("HH:mm", Culture);

        if (end is null)
        {
            return $"{startDate} · {startTime} ({timeZoneLabel})";
        }

        var localEnd = end.Value.ToLocalTime();

        if (localStart.Date == localEnd.Date)
        {
            var endTime = localEnd.ToString("HH:mm", Culture);
            return $"{startDate} · {startTime}–{endTime} ({timeZoneLabel})";
        }
        else
        {
            var endDateTime = localEnd.ToString("ddd, dd MMM yyyy HH:mm", Culture);
            return $"{startDate} {startTime} – {endDateTime} ({timeZoneLabel})";
        }
    }

    public static string FormatLocation(string city, string? venue)
        => string.IsNullOrWhiteSpace(venue) ? city : $"{city} · {venue}";
}

