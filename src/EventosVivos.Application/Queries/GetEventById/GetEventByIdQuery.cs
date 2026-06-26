using EventosVivos.Application.DTOs;
using MediatR;

namespace EventosVivos.Application.Queries.GetEventById;

public record GetEventByIdQuery(long Id) : IRequest<EventResponse>;
