using EventosVivos.Application.DTOs;
using MediatR;

namespace EventosVivos.Application.Queries.GetEvents;

public record GetEventsQuery(
    string? Type,
    long? VenueId,
    string? Status,
    DateTime? StartDateFrom,
    DateTime? StartDateTo,
    string? Search
) : IRequest<List<EventResponse>>;
