using EventosVivos.Application.Common;
using EventosVivos.Application.Common.Exceptions;
using EventosVivos.Domain.Common;
using EventosVivos.Application.DTOs;
using EventosVivos.Domain.Entities;
using EventosVivos.Domain.Enums;
using EventosVivos.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EventosVivos.Application.Commands.CancelReservation;

public class CancelReservationCommandHandler : IRequestHandler<CancelReservationCommand, ReservationResponse>
{
    private readonly ApplicationDbContext _context;
    private readonly IDateTimeProvider _time;

    public CancelReservationCommandHandler(
        ApplicationDbContext context,
        IDateTimeProvider time)
    {
        _context = context;
        _time = time;
    }

    public async Task<ReservationResponse> Handle(
        CancelReservationCommand request, CancellationToken cancellationToken)
    {
        var reservation = await _context.Reservations
            .Include(r => r.Event)
            .FirstOrDefaultAsync(r => r.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Reservation), request.Id);

        if (reservation.Status != ReservationStatus.Confirmada)
            throw new BusinessRuleException(
                reservation.Status == ReservationStatus.Cancelada
                    ? "La reserva ya esta cancelada"
                    : "No se puede cancelar una reserva que aun no ha sido confirmada");

        var now = _time.UtcNow;
        var isPenalized = reservation.Event.StartDate <= now.AddHours(48);

        reservation.Status = ReservationStatus.Cancelada;
        reservation.CanceledAt = now;

        if (isPenalized)
            reservation.LostTickets = reservation.Amount;
        else
            reservation.LostTickets = 0;

        await _context.SaveChangesAsync(cancellationToken);

        return new ReservationResponse
        {
            Id = reservation.Id,
            EventId = reservation.EventId,
            EventTitle = reservation.Event?.Title ?? string.Empty,
            Quantity = reservation.Amount,
            BuyerName = reservation.BuyerName,
            BuyerEmail = reservation.BuyerEmail,
            Status = reservation.Status.ToSnakeCase(),
            ReservationCode = reservation.ReservationCode,
            CreatedAt = reservation.CreatedAt,
            CanceledAt = reservation.CanceledAt,
            LostTickets = reservation.LostTickets
        };
    }
}
