using EventosVivos.Domain.Common;
using EventosVivos.Domain.Enums;
using EventosVivos.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace EventosVivos.Infrastructure.BackgroundServices;

public class EventStatusUpdater : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<EventStatusUpdater> _logger;
    private readonly IDateTimeProvider _time;

    public EventStatusUpdater(
        IServiceScopeFactory scopeFactory,
        ILogger<EventStatusUpdater> logger,
        IDateTimeProvider time)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
        _time = time;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("EventStatusUpdater started");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessExpiredEvents(stoppingToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Error processing expired events");
            }

            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
        }

        _logger.LogInformation("EventStatusUpdater stopped");
    }

    public async Task<int> ProcessExpiredEvents(CancellationToken ct = default)
    {
        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var now = _time.UtcNow;

        var activeEvents = await db.Events
            .Where(e => e.Status == EventStatus.Activo)
            .Select(e => new { e.Id, e.Title, e.EndDate })
            .ToListAsync(ct);

        var expired = new List<long>();
        foreach (var e in activeEvents)
        {
            var isExpired = e.EndDate <= now;
            if (isExpired)
                expired.Add(e.Id);
        }

        if (expired.Count == 0)
        {
            return 0;
        }

        var toUpdate = await db.Events
            .Where(e => expired.Contains(e.Id))
            .ToListAsync(ct);

        foreach (var e in toUpdate)
        {
            e.Status = EventStatus.Completado;
            _logger.LogInformation("Event {Id} '{Title}' marked as Completed", e.Id, e.Title);
        }

        await db.SaveChangesAsync(ct);
        return expired.Count;
    }
}
