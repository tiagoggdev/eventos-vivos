using EventosVivos.Application.DTOs;
using MediatR;

namespace EventosVivos.Application.Commands.CancelEvent;

public record CancelEventCommand(long Id) : IRequest<EventResponse>;
