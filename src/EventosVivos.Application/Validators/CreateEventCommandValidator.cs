using EventosVivos.Application.Commands.CreateEvent;
using EventosVivos.Domain.Common;
using EventosVivos.Domain.Enums;
using FluentValidation;

namespace EventosVivos.Application.Validators;

public class CreateEventCommandValidator : AbstractValidator<CreateEventCommand>
{
    public CreateEventCommandValidator(IDateTimeProvider time)
    {
        RuleFor(v => v.Title)
            .NotEmpty().WithMessage("El titulo es obligatorio")
            .Length(5, 100).WithMessage("El titulo debe tener entre 5 y 100 caracteres");

        RuleFor(v => v.Description)
            .NotEmpty().WithMessage("La descripcion es obligatoria")
            .Length(10, 500).WithMessage("La descripcion debe tener entre 10 y 500 caracteres");

        RuleFor(v => v.VenueId)
            .GreaterThan(0).WithMessage("El venue es obligatorio");

        RuleFor(v => v.Capacity)
            .GreaterThan(0).WithMessage("La capacidad debe ser un entero positivo");

        RuleFor(v => v.StartDate)
            .GreaterThan(time.UtcNow).WithMessage("La fecha de inicio debe ser futura");

        RuleFor(v => v.EndDate)
            .GreaterThan(v => v.StartDate).WithMessage("La fecha de fin debe ser posterior al inicio");

        RuleFor(v => v.Price)
            .GreaterThan(0).WithMessage("El precio debe ser un decimal positivo");

        RuleFor(v => v.Type)
            .NotEmpty().WithMessage("El tipo de evento es obligatorio")
            .Must(t => Enum.TryParse<EventType>(t, true, out _))
            .WithMessage("Tipo de evento invalido. Valores permitidos: conferencia, taller, concierto");
    }
}
