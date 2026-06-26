using EventosVivos.Domain.Enums;

namespace EventosVivos.Domain.Entities;

public class Reservation
{
    public long Id { get; set; }
    public long EventId { get; set; }
    public Event Event { get; set; } = null!;
    public int Amount { get; set; }
    public required string BuyerName { get; set; }
    public required string BuyerEmail { get; set; }
    public ReservationStatus Status { get; set; } = ReservationStatus.PendientePago;
    public string? ReservationCode { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CanceledAt { get; set; }
    public int LostTickets { get; set; }
}
