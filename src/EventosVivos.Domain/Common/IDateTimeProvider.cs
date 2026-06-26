namespace EventosVivos.Domain.Common;

public interface IDateTimeProvider
{
    DateTime UtcNow { get; }
}
