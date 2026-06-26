namespace EventosVivos.Application.DTOs;

public class EventResponse
{
    public long Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public long VenueId { get; set; }
    public string VenueName { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal Price { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public int AvailableTickets { get; set; }
    public DateTime CreatedAt { get; set; }
}
