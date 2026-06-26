namespace EventosVivos.Domain.Entities;

public class Venue
{
    public long Id { get; set; }
    public required string Name { get; set; }
    public int Capacity { get; set; }
    public required string City { get; set; }

    public ICollection<Event> Events { get; set; } = [];
}
