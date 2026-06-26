using EventosVivos.Infrastructure.BackgroundServices;
using EventosVivos.Infrastructure.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace EventosVivos.Tests;

public class EventosVivosWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("ConnectionStrings:DefaultConnection", "InMemory");

        builder.ConfigureServices(services =>
        {
            var bgDescriptor = services.SingleOrDefault(
                d => d.ImplementationType == typeof(EventStatusUpdater));
            if (bgDescriptor is not null)
                services.Remove(bgDescriptor);
        });
    }
}
