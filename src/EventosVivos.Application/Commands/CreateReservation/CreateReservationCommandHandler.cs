using EventosVivos.Application.Common;
using EventosVivos.Application.Common.Exceptions;
using EventosVivos.Domain.Common;
using EventosVivos.Application.DTOs;
using EventosVivos.Domain.Entities;
using EventosVivos.Domain.Enums;
using EventosVivos.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EventosVivos.Application.Commands.CreateReservation;

public class CreateReservationCommandHandler : IRequestHandler<CreateReservationCommand, ReservationResponse>
{
    private readonly ApplicationDbContext _context;
    private readonly IDateTimeProvider _time;

    public CreateReservationCommandHandler(
        ApplicationDbContext context,
        IDateTimeProvider time)
    {
        _context = context;
        _time = time;
    }

    public async Task<ReservationResponse> Handle(
        CreateReservationCommand request, CancellationToken cancellationToken)
    {
        var ev = await _context.Events
            .Include(e => e.Reservations)
            .FirstOrDefaultAsync(e => e.Id == request.EventId, cancellationToken)
            ?? throw new NotFoundException(nameof(Event), request.EventId);

        if (ev.Status != EventStatus.Activo)
            throw new BusinessRuleException("No se puede reservar en un evento no activo");

        var now = _time.UtcNow;

        if (ev.StartDate <= now.AddHours(1))
            throw new BusinessRuleException(
                "No se permiten reservas para eventos que inicien en menos de 1 hora");

        var sold = ev.Reservations
            .Where(r => r.Status == ReservationStatus.Confirmada)
            .Sum(r => r.Amount);
        var pending = ev.Reservations
            .Where(r => r.Status == ReservationStatus.PendientePago)
            .Sum(r => r.Amount);
        var lost = ev.Reservations
            .Where(r => r.Status == ReservationStatus.Cancelada)
            .Sum(r => r.LostTickets);
        var available = ev.Capacity - sold - pending - lost;

        if (request.Quantity > available)
            throw new BusinessRuleException(
                $"No hay suficientes entradas disponibles. Disponibles: {available}");

        var isUrgent = ev.StartDate <= now.AddHours(24);
        if (isUrgent && request.Quantity > 5)
            throw new BusinessRuleException(
                "Faltan menos de 24 horas para el evento. Maximo 5 entradas por transaccion.");

        if (ev.Price > 100 && !isUrgent && request.Quantity > 10)
            throw new BusinessRuleException(
                "El precio del evento supera los $100. Maximo 10 entradas por transaccion");

        var reservation = new Reservation
        {
            EventId = request.EventId,
            Amount = request.Quantity,
            BuyerName = request.BuyerName,
            BuyerEmail = request.BuyerEmail,
            Status = ReservationStatus.PendientePago
        };

        _context.Reservations.Add(reservation);
        await _context.SaveChangesAsync(cancellationToken);

        return new ReservationResponse
        {
            Id = reservation.Id,
            EventId = reservation.EventId,
            EventTitle = ev.Title,
            Quantity = reservation.Amount,
            BuyerName = reservation.BuyerName,
            BuyerEmail = reservation.BuyerEmail,
            Status = reservation.Status.ToSnakeCase(),
            CreatedAt = reservation.CreatedAt
        };
    }
}
