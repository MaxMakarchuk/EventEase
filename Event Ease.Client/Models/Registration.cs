namespace EventEase.Client.Models;

public class Registration
{
    public int Id { get; set; }
    public Event Event { get; set; } = new Event();
    public Location Location { get; set; } = new Location();
    public string AttendeeName { get; set; } = string.Empty;
    public string AttendeeEmail { get; set; } = string.Empty;
    public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;
}