using System.Text.RegularExpressions;
using EventosVivos.Application.Commands.CreateReservation;
using FluentValidation;

namespace EventosVivos.Application.Validators;

public partial class CreateReservationCommandValidator : AbstractValidator<CreateReservationCommand>
{
    private static readonly Regex EmailRegex = EmailPattern();

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]{2,}$", RegexOptions.IgnoreCase)]
    private static partial Regex EmailPattern();

    public CreateReservationCommandValidator()
    {
        RuleFor(v => v.EventId).GreaterThan(0);
        RuleFor(v => v.Quantity).GreaterThanOrEqualTo(1).WithMessage("La cantidad debe ser 1 o mas");
        RuleFor(v => v.BuyerName).NotEmpty().WithMessage("El nombre del comprador es obligatorio");
        RuleFor(v => v.BuyerEmail)
            .NotEmpty().WithMessage("El email es obligatorio")
            .Must(v => EmailRegex.IsMatch(v)).WithMessage("El email no tiene un formato valido");
    }
}
