using EventosVivos.Application.DTOs;
using MediatR;

namespace EventosVivos.Application.Commands.CancelReservation;

public record CancelReservationCommand(long Id) : IRequest<ReservationResponse>;
