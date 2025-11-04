using FluentValidation;
using ProjectManagement.Application.DTOs;
using ProjectManagement.Domain.Entities;

namespace ProjectManagement.Application.Validators;

public class ProjectDtoValidator : AbstractValidator<ProjectDto>
{
    public ProjectDtoValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("El ID del proyecto es requerido")
            .NotEqual(Guid.Empty).WithMessage("El ID del proyecto no puede ser vacío");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre del proyecto es requerido")
            .MaximumLength(200).WithMessage("El nombre no puede exceder 200 caracteres");

        RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage("La descripción no puede exceder 1000 caracteres");

        RuleFor(x => x.StartDate)
            .NotEmpty().WithMessage("La fecha de inicio es requerida")
            .Must(BeValidDate).WithMessage("La fecha de inicio debe tener el formato yyyy-MM-dd");

        RuleFor(x => x.EndDate)
            .NotEmpty().WithMessage("La fecha de fin es requerida")
            .Must(BeValidDate).WithMessage("La fecha de fin debe tener el formato yyyy-MM-dd");

        RuleFor(x => x)
            .Must(x => BeDateRangeValid(x.StartDate, x.EndDate))
            .WithMessage("La fecha de fin debe ser posterior a la fecha de inicio");

        RuleFor(x => x.TotalBudget)
            .GreaterThan(0).WithMessage("El presupuesto total debe ser mayor a 0")
            .LessThanOrEqualTo(999999999.99m).WithMessage("El presupuesto total es demasiado grande");

        RuleFor(x => x.ManagerId)
            .NotEmpty().WithMessage("El ID del manager es requerido")
            .NotEqual(Guid.Empty).WithMessage("El ID del manager no puede ser vacío");

        RuleFor(x => x.Status)
            .NotEmpty().WithMessage("El estado es requerido")
            .Must(BeValidStatus).WithMessage("El estado debe ser uno de: active, paused, closed");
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

    private bool BeValidStatus(string status)
    {
        return Enum.TryParse<ProjectStatus>(status, true, out _);
    }
}

