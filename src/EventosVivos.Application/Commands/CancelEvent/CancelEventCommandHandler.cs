using EventosVivos.Application.Common.Exceptions;
using EventosVivos.Application.DTOs;
using EventosVivos.Domain.Entities;
using EventosVivos.Domain.Enums;
using EventosVivos.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EventosVivos.Application.Commands.CancelEvent;

public class CancelEventCommandHandler : IRequestHandler<CancelEventCommand, EventResponse>
{
    private readonly ApplicationDbContext _context;

    public CancelEventCommandHandler(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<EventResponse> Handle(
        CancelEventCommand request, CancellationToken cancellationToken)
    {
        var ev = await _context.Events
            .Include(e => e.Venue)
            .Include(e => e.Reservations)
            .FirstOrDefaultAsync(e => e.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Event), request.Id);

        if (ev.Status == EventStatus.Cancelado)
            throw new BusinessRuleException("El evento ya esta cancelado");

        if (ev.Status == EventStatus.Completado)
            throw new BusinessRuleException("No se puede cancelar un evento que ya ha sido completado");

        ev.Status = EventStatus.Cancelado;

        await _context.SaveChangesAsync(cancellationToken);

        var sold = ev.Reservations
            .Where(r => r.Status == ReservationStatus.Confirmada)
            .Sum(r => r.Amount);
        var pending = ev.Reservations
            .Where(r => r.Status == ReservationStatus.PendientePago)
            .Sum(r => r.Amount);
        var lost = ev.Reservations
            .Where(r => r.Status == ReservationStatus.Cancelada)
            .Sum(r => r.LostTickets);

        return new EventResponse
        {
            Id = ev.Id,
            Title = ev.Title,
            Description = ev.Description,
            VenueId = ev.VenueId,
            VenueName = ev.Venue.Name,
            Capacity = ev.Capacity,
            StartDate = ev.StartDate,
            EndDate = ev.EndDate,
            Price = ev.Price,
            Type = ev.Type.ToString().ToLower(),
            Status = ev.Status.ToString().ToLower(),
            AvailableTickets = ev.Capacity - sold - pending - lost,
            CreatedAt = ev.CreatedAt
        };
    }
}
