namespace EventosVivos.Application.DTOs;

public class ReservationResponse
{
    public long Id { get; set; }
    public long EventId { get; set; }
    public string EventTitle { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public string BuyerName { get; set; } = string.Empty;
    public string BuyerEmail { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? ReservationCode { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? CanceledAt { get; set; }
    public int LostTickets { get; set; }
}
