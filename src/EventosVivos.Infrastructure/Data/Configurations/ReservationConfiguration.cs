using EventosVivos.Domain.Entities;
using EventosVivos.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EventosVivos.Infrastructure.Data.Configurations;

public class ReservationConfiguration : IEntityTypeConfiguration<Reservation>
{
    public void Configure(EntityTypeBuilder<Reservation> builder)
    {
        builder.ToTable("reservations");
        builder.HasKey(r => r.Id);

        builder.Property(r => r.BuyerName)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(r => r.BuyerEmail)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(r => r.Status)
            .HasConversion(
                v => ToSnakeCase(v.ToString()),
                v => FromSnakeCase(v))
            .HasMaxLength(20);

        builder.Property(r => r.ReservationCode)
            .HasMaxLength(9);

        builder.Property(r => r.CreatedAt)
            .HasConversion<UtcValueConverter>();

        builder.Property(r => r.CanceledAt)
            .HasConversion<UtcValueConverter>();

        builder.HasOne(r => r.Event)
            .WithMany(e => e.Reservations)
            .HasForeignKey(r => r.EventId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static string ToSnakeCase(string input)
    {
        return string.Concat(input.Select((c, i) =>
            i > 0 && char.IsUpper(c) ? $"_{c}" : $"{c}")).ToLower();
    }

    private static ReservationStatus FromSnakeCase(string value)
    {
        var pascalCase = string.Concat(
            value.Split('_', StringSplitOptions.RemoveEmptyEntries)
                .Select(part => char.ToUpper(part[0]) + part[1..]));
        return Enum.Parse<ReservationStatus>(pascalCase);
    }
}
