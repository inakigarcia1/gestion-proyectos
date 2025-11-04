using FluentValidation;
using ProjectManagement.Application.DTOs;
using ProjectManagement.Domain.Entities;

namespace ProjectManagement.Application.Validators;

public class UpdateTaskDtoValidator : AbstractValidator<UpdateTaskDto>
{
    public UpdateTaskDtoValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("El ID de la tarea es requerido")
            .NotEqual(Guid.Empty).WithMessage("El ID de la tarea no puede ser vacío");

        RuleFor(x => x.ProjectId)
            .NotEmpty().WithMessage("El ID del proyecto es requerido")
            .NotEqual(Guid.Empty).WithMessage("El ID del proyecto no puede ser vacío");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre de la tarea es requerido")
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

        RuleFor(x => x.AssigneeId)
            .NotEmpty().WithMessage("El ID del asignado es requerido")
            .NotEqual(Guid.Empty).WithMessage("El ID del asignado no puede ser vacío");

        RuleFor(x => x.Priority)
            .NotEmpty().WithMessage("La prioridad es requerida")
            .Must(BeValidPriority).WithMessage("La prioridad debe ser una de: low, medium, high");

        RuleFor(x => x.Status)
            .NotEmpty().WithMessage("El estado es requerido")
            .Must(BeValidStatus).WithMessage("El estado debe ser uno de: not_started, in_progress, completed, blocked");

        RuleFor(x => x.Progress)
            .InclusiveBetween(0, 100).WithMessage("El progreso debe estar entre 0 y 100");

        RuleFor(x => x.BudgetAllocated)
            .GreaterThanOrEqualTo(0).WithMessage("El presupuesto asignado no puede ser negativo")
            .LessThanOrEqualTo(999999999.99m).WithMessage("El presupuesto asignado es demasiado grande");

        RuleFor(x => x.EstimatedHours)
            .GreaterThan(0).WithMessage("Las horas estimadas deben ser mayores a 0")
            .LessThanOrEqualTo(10000).WithMessage("Las horas estimadas no pueden exceder 10000");

        RuleForEach(x => x.Assignments)
            .SetValidator(new CreateResourceAssignmentDtoValidator());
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

    private bool BeValidPriority(string priority)
    {
        return Enum.TryParse<Priority>(priority, true, out _);
    }

    private bool BeValidStatus(string status)
    {
        return status.ToLower() switch
        {
            "not_started" => true,
            "in_progress" => true,
            "completed" => true,
            "blocked" => true,
            _ => false
        };
    }
}

