namespace EventosVivos.Application.DTOs;

public class OccupancyReportResponse
{
    public long EventId { get; set; }
    public string EventTitle { get; set; } = string.Empty;
    public string VenueName { get; set; } = string.Empty;
    public int TotalCapacity { get; set; }
    public int TotalSold { get; set; }
    public int TotalLost { get; set; }
    public int TotalAvailable { get; set; }
    public decimal OccupancyPercentage { get; set; }
    public decimal TotalRevenue { get; set; }
    public string EventStatus { get; set; } = string.Empty;
}
