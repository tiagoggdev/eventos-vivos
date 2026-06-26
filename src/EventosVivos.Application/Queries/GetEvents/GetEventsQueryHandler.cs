using EventosVivos.Application.DTOs;
using EventosVivos.Domain.Enums;
using EventosVivos.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EventosVivos.Application.Queries.GetEvents;

public class GetEventsQueryHandler : IRequestHandler<GetEventsQuery, List<EventResponse>>
{
    private readonly ApplicationDbContext _context;

    public GetEventsQueryHandler(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<EventResponse>> Handle(
        GetEventsQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Events
            .Include(e => e.Venue)
            .Include(e => e.Reservations)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Type)
            && Enum.TryParse<EventType>(request.Type, true, out var type))
            query = query.Where(e => e.Type == type);

        if (request.VenueId.HasValue)
            query = query.Where(e => e.VenueId == request.VenueId);

        if (!string.IsNullOrWhiteSpace(request.Status)
            && Enum.TryParse<EventStatus>(request.Status, true, out var status))
            query = query.Where(e => e.Status == status);

        if (request.StartDateFrom.HasValue)
            query = query.Where(e => e.StartDate >= request.StartDateFrom.Value);

        if (request.StartDateTo.HasValue)
            query = query.Where(e => e.StartDate <= request.StartDateTo.Value);

        if (!string.IsNullOrWhiteSpace(request.Search))
            query = query.Where(e => EF.Functions.ILike(e.Title, $"%{request.Search}%"));

        var events = await query.ToListAsync(cancellationToken);

        return events.Select(e =>
        {
            var sold = e.Reservations
                .Where(r => r.Status == ReservationStatus.Confirmada)
                .Sum(r => r.Amount);
            var pending = e.Reservations
                .Where(r => r.Status == ReservationStatus.PendientePago)
                .Sum(r => r.Amount);
            var lost = e.Reservations
                .Where(r => r.Status == ReservationStatus.Cancelada)
                .Sum(r => r.LostTickets);

            return new EventResponse
            {
                Id = e.Id,
                Title = e.Title,
                Description = e.Description,
                VenueId = e.VenueId,
                VenueName = e.Venue.Name,
                Capacity = e.Capacity,
                StartDate = e.StartDate,
                EndDate = e.EndDate,
                Price = e.Price,
                Type = e.Type.ToString().ToLower(),
                Status = e.Status.ToString().ToLower(),
                AvailableTickets = e.Capacity - sold - pending - lost,
                CreatedAt = e.CreatedAt
            };
        }).ToList();
    }
}
