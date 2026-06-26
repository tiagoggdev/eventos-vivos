using EventosVivos.Application.Common.Exceptions;
using EventosVivos.Application.DTOs;
using EventosVivos.Domain.Entities;
using EventosVivos.Domain.Enums;
using EventosVivos.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EventosVivos.Application.Queries.GetEventById;

public class GetEventByIdQueryHandler : IRequestHandler<GetEventByIdQuery, EventResponse>
{
    private readonly ApplicationDbContext _context;

    public GetEventByIdQueryHandler(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<EventResponse> Handle(
        GetEventByIdQuery request, CancellationToken cancellationToken)
    {
        var e = await _context.Events
            .Include(ev => ev.Venue)
            .Include(ev => ev.Reservations)
            .FirstOrDefaultAsync(ev => ev.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Event), request.Id);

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
    }
}
