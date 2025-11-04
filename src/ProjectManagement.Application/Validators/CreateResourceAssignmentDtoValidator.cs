using FluentValidation;
using ProjectManagement.Application.DTOs;

namespace ProjectManagement.Application.Validators;

public class CreateResourceAssignmentDtoValidator : AbstractValidator<CreateResourceAssignmentDto>
{
    public CreateResourceAssignmentDtoValidator()
    {
        RuleFor(x => x.ResourceId)
            .NotEmpty().WithMessage("El ID del recurso es requerido")
            .NotEqual(Guid.Empty).WithMessage("El ID del recurso no puede ser vacío");

        RuleFor(x => x.HoursAssigned)
            .GreaterThan(0).WithMessage("Las horas asignadas deben ser mayores a 0")
            .LessThanOrEqualTo(10000).WithMessage("Las horas asignadas no pueden exceder 10000");

        RuleFor(x => x.StartDate)
            .NotEmpty().WithMessage("La fecha de inicio es requerida")
            .Must(BeValidDate).WithMessage("La fecha de inicio debe tener el formato yyyy-MM-dd");

        RuleFor(x => x.EndDate)
            .NotEmpty().WithMessage("La fecha de fin es requerida")
            .Must(BeValidDate).WithMessage("La fecha de fin debe tener el formato yyyy-MM-dd");

        RuleFor(x => x)
            .Must(x => BeDateRangeValid(x.StartDate, x.EndDate))
            .WithMessage("La fecha de fin debe ser posterior a la fecha de inicio");
    }

    private bool BeValidDate(string date)
    {
        return DateTime.TryParseExact(date, "yyyy-MM-dd", null, System.Globalization.DateTimeStyles.None, out _);
    }

    private bool BeDateRangeValid(string startDate, string endDate)
    {
        if (!DateTime.TryParseExact(startDate, "yyyy-MM-dd", null, System.Globalization.DateTimeStyles.None, out var start))
            return false;
        if (!DateTime.TryParseExact(endDate, "yyyy-MM-dd", null, System.Globalization.DateTimeStyles.None, out var end))
            return false;
        return end > start;
    }
}

