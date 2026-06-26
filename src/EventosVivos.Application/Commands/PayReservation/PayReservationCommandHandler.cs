using EventosVivos.Application.Common;
using EventosVivos.Application.Common.Exceptions;
using EventosVivos.Application.DTOs;
using EventosVivos.Domain.Enums;
using EventosVivos.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EventosVivos.Application.Commands.PayReservation;

public class PayReservationCommandHandler : IRequestHandler<PayReservationCommand, ReservationResponse>
{
    private readonly ApplicationDbContext _context;

    public PayReservationCommandHandler(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ReservationResponse> Handle(
        PayReservationCommand request, CancellationToken cancellationToken)
    {
        var reservation = await _context.Reservations
            .Include(r => r.Event)
            .FirstOrDefaultAsync(r => r.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException(
                nameof(Domain.Entities.Reservation), request.Id);

        if (reservation.Status == ReservationStatus.Confirmada)
            throw new BusinessRuleException("La reserva ya esta confirmada");

        if (reservation.Status == ReservationStatus.Cancelada)
            throw new BusinessRuleException("No se puede confirmar una reserva cancelada");

        if (reservation.Event.Status != EventStatus.Activo)
            throw new BusinessRuleException(
                "No se puede confirmar el pago de un evento que no esta activo");

        reservation.Status = ReservationStatus.Confirmada;
        reservation.ReservationCode = GenerateCode();

        await _context.SaveChangesAsync(cancellationToken);

        return Map(reservation);
    }

    private static string GenerateCode()
    {
        var random = Random.Shared.Next(0, 1000000);
        return $"EV-{random:D6}";
    }

    private static ReservationResponse Map(Domain.Entities.Reservation r) => new()
    {
        Id = r.Id,
        EventId = r.EventId,
        EventTitle = r.Event?.Title ?? string.Empty,
        Quantity = r.Amount,
        BuyerName = r.BuyerName,
        BuyerEmail = r.BuyerEmail,
        Status = r.Status.ToSnakeCase(),
        ReservationCode = r.ReservationCode,
        CreatedAt = r.CreatedAt,
        CanceledAt = r.CanceledAt,
        LostTickets = r.LostTickets
    };
}
