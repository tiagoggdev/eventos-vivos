using EventosVivos.Application.DTOs;
using MediatR;

namespace EventosVivos.Application.Commands.CreateReservation;

public record CreateReservationCommand(
    long EventId,
    int Quantity,
    string BuyerName,
    string BuyerEmail
) : IRequest<ReservationResponse>;
