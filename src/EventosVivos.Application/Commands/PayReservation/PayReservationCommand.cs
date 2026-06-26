using EventosVivos.Application.DTOs;
using MediatR;

namespace EventosVivos.Application.Commands.PayReservation;

public record PayReservationCommand(long Id) : IRequest<ReservationResponse>;
