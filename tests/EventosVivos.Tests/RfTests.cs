using System.Net;
using System.Net.Http.Json;
using EventosVivos.Application.DTOs;
using EventosVivos.Domain.Entities;
using EventosVivos.Infrastructure.Data;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace EventosVivos.Tests;

public class RfTests : IClassFixture<EventosVivosWebApplicationFactory>
{
    private readonly EventosVivosWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public RfTests(EventosVivosWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
        SeedVenues().GetAwaiter().GetResult();
    }

    private async Task SeedVenues()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        if (!await db.Venues.AnyAsync())
        {
            db.Venues.AddRange(
                new Venue { Id = 1, Name = "Auditorio Central", Capacity = 200, City = "Bogotá" },
                new Venue { Id = 2, Name = "Sala Norte", Capacity = 50, City = "Bogotá" },
                new Venue { Id = 3, Name = "Arena Sur", Capacity = 500, City = "Medellín" }
            );
            await db.SaveChangesAsync();
        }
    }

    private static DateTime SafeFuture(int daysFromNow)
    {
        return DateTime.UtcNow.Date.AddDays(daysFromNow).AddHours(14);
    }

    [Fact]
    public async Task HappyPath_FullFlow()
    {
        var future = SafeFuture(30);

        var createResponse = await _client.PostAsJsonAsync("/api/admin/events", new
        {
            title = "Conferencia de Innovacion 2026",
            description = "Evento sobre innovacion tecnologica empresarial",
            venueId = 1,
            capacity = 100,
            startDate = future,
            endDate = future.AddHours(8),
            price = 75.00m,
            type = "conferencia"
        });
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var createdEvent = await createResponse.Content.ReadFromJsonAsync<EventResponse>();
        createdEvent!.Title.Should().Be("Conferencia de Innovacion 2026");
        createdEvent.Status.Should().Be("activo");

        var listResponse = await _client.GetAsync("/api/events?type=conferencia");
        listResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var events = await listResponse.Content.ReadFromJsonAsync<List<EventResponse>>();
        events.Should().Contain(e => e.Id == createdEvent.Id);

        var reserveResponse = await _client.PostAsJsonAsync("/api/reservations", new
        {
            eventId = createdEvent.Id,
            quantity = 3,
            buyerName = "Carlos Lopez",
            buyerEmail = "carlos@email.com"
        });
        reserveResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var reservation = await reserveResponse.Content.ReadFromJsonAsync<ReservationResponse>();
        reservation!.Status.Should().Be("pendiente_pago");
        reservation.Quantity.Should().Be(3);

        var payResponse = await _client.PutAsync(
            $"/api/admin/reservations/{reservation.Id}/pay", null);
        payResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var paidReservation = await payResponse.Content.ReadFromJsonAsync<ReservationResponse>();
        paidReservation!.Status.Should().Be("confirmada");
        paidReservation.ReservationCode.Should().Match("EV-??????");

        var reportResponse = await _client.GetAsync(
            $"/api/admin/events/{createdEvent.Id}/report");
        reportResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var report = await reportResponse.Content.ReadFromJsonAsync<OccupancyReportResponse>();
        report!.TotalSold.Should().Be(3);
        report.TotalCapacity.Should().Be(100);
        report.TotalLost.Should().Be(0);
        report.TotalAvailable.Should().Be(97);
        report.OccupancyPercentage.Should().Be(3.0m);
        report.TotalRevenue.Should().Be(225.00m);
    }

    [Fact]
    public async Task Cancel_Within48h_LostTickets()
    {
        var soon = DateTime.UtcNow.AddHours(12);

        var createResponse = await _client.PostAsJsonAsync("/api/admin/events", new
        {
            title = "Taller Express de Docker",
            description = "Taller intensivo de Docker y contenedores",
            venueId = 2,
            capacity = 20,
            startDate = soon,
            endDate = soon.AddHours(3),
            price = 50.00m,
            type = "taller"
        });
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var createdEvent = await createResponse.Content.ReadFromJsonAsync<EventResponse>();

        var reserveResponse = await _client.PostAsJsonAsync("/api/reservations", new
        {
            eventId = createdEvent!.Id,
            quantity = 4,
            buyerName = "Ana Garcia",
            buyerEmail = "ana@email.com"
        });
        var reservation = await reserveResponse.Content.ReadFromJsonAsync<ReservationResponse>();

        await _client.PutAsync(
            $"/api/admin/reservations/{reservation!.Id}/pay", null);

        var cancelResponse = await _client.PutAsync(
            $"/api/reservations/{reservation.Id}/cancel", null);
        cancelResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var canceled = await cancelResponse.Content.ReadFromJsonAsync<ReservationResponse>();
        canceled!.Status.Should().Be("cancelada");
        canceled.LostTickets.Should().Be(4);
        canceled.CanceledAt.Should().NotBeNull();

        var reportResponse = await _client.GetAsync(
            $"/api/admin/events/{createdEvent.Id}/report");
        var report = await reportResponse.Content.ReadFromJsonAsync<OccupancyReportResponse>();
        report!.TotalSold.Should().Be(0);
        report.TotalLost.Should().Be(4);
        report.TotalAvailable.Should().Be(16);
    }

    [Fact]
    public async Task BusinessRule_Validations_AllRejected()
    {
        var future = SafeFuture(15);

        var createResponse = await _client.PostAsJsonAsync("/api/admin/events", new
        {
            title = "Concierto de Prueba",
            description = "Concierto para pruebas de validacion",
            venueId = 1,
            capacity = 10,
            startDate = future,
            endDate = future.AddHours(4),
            price = 50.00m,
            type = "concierto"
        });
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var smallEvent = await createResponse.Content.ReadFromJsonAsync<EventResponse>();

        var reserveOk = await _client.PostAsJsonAsync("/api/reservations", new
        {
            eventId = smallEvent!.Id,
            quantity = 6,
            buyerName = "Pedro",
            buyerEmail = "pedro@email.com"
        });
        reserveOk.StatusCode.Should().Be(HttpStatusCode.Created);
        var firstReservation = await reserveOk.Content.ReadFromJsonAsync<ReservationResponse>();

        var reserveOver = await _client.PostAsJsonAsync("/api/reservations", new
        {
            eventId = smallEvent.Id,
            quantity = 6,
            buyerName = "Luisa",
            buyerEmail = "luisa@email.com"
        });
        reserveOver.StatusCode.Should().Be(HttpStatusCode.Conflict);

        var otraFecha = SafeFuture(20);
        var firstOk = await _client.PostAsJsonAsync("/api/admin/events", new
        {
            title = "Evento Original en Auditorio",
            description = "Primer evento en el auditorio central",
            venueId = 1,
            capacity = 50,
            startDate = otraFecha,
            endDate = otraFecha.AddHours(6),
            price = 30.00m,
            type = "conferencia"
        });
        firstOk.StatusCode.Should().Be(HttpStatusCode.Created);

        var overlapResponse = await _client.PostAsJsonAsync("/api/admin/events", new
        {
            title = "Evento Superpuesto",
            description = "Segundo evento en el mismo horario y venue",
            venueId = 1,
            capacity = 30,
            startDate = otraFecha.AddHours(2),
            endDate = otraFecha.AddHours(8),
            price = 25.00m,
            type = "taller"
        });
        overlapResponse.StatusCode.Should().Be(HttpStatusCode.Conflict);

        var casiAhorita = DateTime.UtcNow.AddMinutes(59);
        var tardioResponse = await _client.PostAsJsonAsync("/api/admin/events", new
        {
            title = "Evento Urgente en Sala Norte",
            description = "Evento que empieza en menos de 1 hora",
            venueId = 2,
            capacity = 20,
            startDate = casiAhorita,
            endDate = casiAhorita.AddHours(2),
            price = 20.00m,
            type = "taller"
        });
        tardioResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var tardioEvent = await tardioResponse.Content.ReadFromJsonAsync<EventResponse>();

        var tardeReserve = await _client.PostAsJsonAsync("/api/reservations", new
        {
            eventId = tardioEvent!.Id,
            quantity = 1,
            buyerName = "Rosa",
            buyerEmail = "rosa@email.com"
        });
        tardeReserve.StatusCode.Should().Be(HttpStatusCode.Conflict);

        var cancelSinPago = await _client.PutAsync(
            $"/api/reservations/{firstReservation!.Id}/cancel", null);
        cancelSinPago.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Weekend_NightRestriction_RN03()
    {
        var sabadoBogota = new DateTime(2026, 6, 28, 4, 0, 0, DateTimeKind.Utc);

        var nocheResponse = await _client.PostAsJsonAsync("/api/admin/events", new
        {
            title = "Fiesta Nocturna Sabado",
            description = "Evento prohibido por horario nocturno en fin de semana",
            venueId = 3,
            capacity = 50,
            startDate = sabadoBogota,
            endDate = sabadoBogota.AddHours(3),
            price = 30.00m,
            type = "concierto"
        });
        nocheResponse.StatusCode.Should().Be(HttpStatusCode.Conflict);

        var domingoDia = new DateTime(2026, 6, 28, 14, 0, 0, DateTimeKind.Utc);
        var diaResponse = await _client.PostAsJsonAsync("/api/admin/events", new
        {
            title = "Matinee Dominical",
            description = "Evento en domingo antes de las 22:00",
            venueId = 3,
            capacity = 30,
            startDate = domingoDia,
            endDate = domingoDia.AddHours(4),
            price = 20.00m,
            type = "taller"
        });
        diaResponse.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [Fact]
    public async Task TicketLimit_24hRule_Overrides_PriceRule()
    {
        var pronto = DateTime.UtcNow.AddHours(12);
        var lejano = SafeFuture(10);

        var caroYUrgente = await _client.PostAsJsonAsync("/api/admin/events", new
        {
            title = "Concierto VIP Urgente",
            description = "Evento caro que empieza en menos de 24h",
            venueId = 1,
            capacity = 50,
            startDate = pronto,
            endDate = pronto.AddHours(3),
            price = 150.00m,
            type = "concierto"
        });
        caroYUrgente.StatusCode.Should().Be(HttpStatusCode.Created);
        var eventoUrgente = await caroYUrgente.Content.ReadFromJsonAsync<EventResponse>();

        var reservaBloqueada = await _client.PostAsJsonAsync("/api/reservations", new
        {
            eventId = eventoUrgente!.Id,
            quantity = 7,
            buyerName = "Test",
            buyerEmail = "test@email.com"
        });
        reservaBloqueada.StatusCode.Should().Be(HttpStatusCode.Conflict);

        var caroNoUrgente = await _client.PostAsJsonAsync("/api/admin/events", new
        {
            title = "Conferencia Premium",
            description = "Evento caro pero sin urgencia horaria",
            venueId = 1,
            capacity = 50,
            startDate = lejano,
            endDate = lejano.AddHours(6),
            price = 200.00m,
            type = "conferencia"
        });
        caroNoUrgente.StatusCode.Should().Be(HttpStatusCode.Created);
        var eventoNoUrgente = await caroNoUrgente.Content.ReadFromJsonAsync<EventResponse>();

        var reservaPermitida = await _client.PostAsJsonAsync("/api/reservations", new
        {
            eventId = eventoNoUrgente!.Id,
            quantity = 7,
            buyerName = "Test",
            buyerEmail = "test@email.com"
        });
        reservaPermitida.StatusCode.Should().Be(HttpStatusCode.Created);
    }
}
