using EventosVivos.Domain.Enums;

namespace EventosVivos.Domain.Entities;

public class Event
{
    public long Id { get; set; }
    public required string Title { get; set; }
    public required string Description { get; set; }
    public long VenueId { get; set; }
    public Venue Venue { get; set; } = null!;
    public int Capacity { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal Price { get; set; }
    public EventType Type { get; set; }
    public EventStatus Status { get; set; } = EventStatus.Activo;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Reservation> Reservations { get; set; } = [];
}
