using EventosVivos.Domain.Common;

namespace EventosVivos.Application.Common;

public class SystemDateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow => DateTime.UtcNow;
}
