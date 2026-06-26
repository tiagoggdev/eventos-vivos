using EventosVivos.Application.Common.Exceptions;
using EventosVivos.Application.DTOs;
using EventosVivos.Domain.Entities;
using EventosVivos.Domain.Enums;
using EventosVivos.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EventosVivos.Application.Queries.GetOccupancyReport;

public class GetOccupancyReportQueryHandler : IRequestHandler<GetOccupancyReportQuery, OccupancyReportResponse>
{
    private readonly ApplicationDbContext _context;

    public GetOccupancyReportQueryHandler(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<OccupancyReportResponse> Handle(
        GetOccupancyReportQuery request, CancellationToken cancellationToken)
    {
        var ev = await _context.Events
            .Include(e => e.Venue)
            .Include(e => e.Reservations)
            .FirstOrDefaultAsync(e => e.Id == request.EventId, cancellationToken)
            ?? throw new NotFoundException(nameof(Event), request.EventId);

        var sold = ev.Reservations
            .Where(r => r.Status == ReservationStatus.Confirmada)
            .Sum(r => r.Amount);
        var lost = ev.Reservations
            .Where(r => r.Status == ReservationStatus.Cancelada)
            .Sum(r => r.LostTickets);

        var available = ev.Capacity - sold - lost;
        var percentage = ev.Capacity > 0
            ? Math.Round((decimal)sold / ev.Capacity * 100, 2)
            : 0;
        var revenue = sold * ev.Price;

        return new OccupancyReportResponse
        {
            EventId = ev.Id,
            EventTitle = ev.Title,
            VenueName = ev.Venue.Name,
            TotalCapacity = ev.Capacity,
            TotalSold = sold,
            TotalLost = lost,
            TotalAvailable = available,
            OccupancyPercentage = percentage,
            TotalRevenue = revenue,
            EventStatus = ev.Status.ToString().ToLower()
        };
    }
}
