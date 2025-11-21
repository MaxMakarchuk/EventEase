
namespace EventEase.Client.Models;

public class Event
{
    public int Id { get; set; }                        // Use int for sample data; switch to Guid later if desired
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }           // Used in details page (optional)
    public string? Category { get; set; }

    public Location Location { get; set; } = new Location();

    public DateTimeOffset StartDateTime { get; set; }
    public DateTimeOffset? EndDateTime { get; set; }

    public string TimeZone { get; set; } = "Europe/Kyiv"; // Display label only at this stage
    public string? ImageUrl { get; set; }

    public string? OrganizerName { get; set; }
}
