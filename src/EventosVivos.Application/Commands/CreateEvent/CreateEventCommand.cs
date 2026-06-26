using EventosVivos.Application.DTOs;
using MediatR;

namespace EventosVivos.Application.Commands.CreateEvent;

public record CreateEventCommand(
    string Title,
    string Description,
    long VenueId,
    int Capacity,
    DateTime StartDate,
    DateTime EndDate,
    decimal Price,
    string Type
) : IRequest<EventResponse>;
