using EventosVivos.Application.Common;
using EventosVivos.Application.Common.Exceptions;
using EventosVivos.Application.DTOs;
using EventosVivos.Domain.Entities;
using EventosVivos.Domain.Enums;
using EventosVivos.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EventosVivos.Application.Commands.CreateEvent;

public class CreateEventCommandHandler : IRequestHandler<CreateEventCommand, EventResponse>
{
    private static readonly TimeZoneInfo BogotaTz =
        TimeZoneInfo.FindSystemTimeZoneById("America/Bogota");

    private readonly ApplicationDbContext _context;

    public CreateEventCommandHandler(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<EventResponse> Handle(
        CreateEventCommand request, CancellationToken cancellationToken)
    {
        var venue = await _context.Venues
            .FirstOrDefaultAsync(v => v.Id == request.VenueId, cancellationToken)
            ?? throw new NotFoundException(nameof(Venue), request.VenueId);

        if (request.Capacity > venue.Capacity)
            throw new BusinessRuleException(
                "La capacidad del evento no puede exceder la capacidad del venue");

        var overlapping = await _context.Events
            .AnyAsync(e => e.VenueId == request.VenueId
                && e.Status == EventStatus.Activo
                && request.StartDate < e.EndDate
                && request.EndDate > e.StartDate, cancellationToken);

        if (overlapping)
            throw new BusinessRuleException(
                "El venue ya tiene un evento programado en ese horario");

        var bogotaLocal = TimeZoneInfo.ConvertTimeFromUtc(request.StartDate, BogotaTz);
        if (bogotaLocal.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday
            && bogotaLocal.TimeOfDay > new TimeSpan(21, 59, 59))
            throw new BusinessRuleException(
                "No se permiten registros a partir de las 22:00 (hora Colombia).");

        var eventType = Enum.Parse<EventType>(request.Type, true);

        var entity = new Event
        {
            Title = request.Title,
            Description = request.Description,
            VenueId = request.VenueId,
            Capacity = request.Capacity,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            Price = request.Price,
            Type = eventType,
            Status = EventStatus.Activo
        };

        _context.Events.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return new EventResponse
        {
            Id = entity.Id,
            Title = entity.Title,
            Description = entity.Description,
            VenueId = entity.VenueId,
            VenueName = venue.Name,
            Capacity = entity.Capacity,
            StartDate = entity.StartDate,
            EndDate = entity.EndDate,
            Price = entity.Price,
            Type = entity.Type.ToString().ToLower(),
            Status = entity.Status.ToString().ToLower(),
            AvailableTickets = entity.Capacity,
            CreatedAt = entity.CreatedAt
        };
    }
}
