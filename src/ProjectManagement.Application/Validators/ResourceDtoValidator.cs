using FluentValidation;
using ProjectManagement.Application.DTOs;
using ProjectManagement.Domain.Entities;

namespace ProjectManagement.Application.Validators;

public class ResourceDtoValidator : AbstractValidator<ResourceDto>
{
    public ResourceDtoValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("El ID del recurso es requerido")
            .NotEqual(Guid.Empty).WithMessage("El ID del recurso no puede ser vacío");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre del recurso es requerido")
            .MaximumLength(200).WithMessage("El nombre no puede exceder 200 caracteres");

        RuleFor(x => x.Type)
            .NotEmpty().WithMessage("El tipo de recurso es requerido")
            .Must(BeValidResourceType).WithMessage("El tipo debe ser uno de: human, infrastructure, software");

        RuleFor(x => x.HourlyRate)
            .GreaterThanOrEqualTo(0).WithMessage("La tarifa por hora no puede ser negativa")
            .LessThanOrEqualTo(999999.99m).WithMessage("La tarifa por hora es demasiado grande");

        RuleFor(x => x.AssignedHours)
            .GreaterThanOrEqualTo(0).WithMessage("Las horas asignadas no pueden ser negativas")
            .LessThanOrEqualTo(100000).WithMessage("Las horas asignadas son demasiado grandes");

        RuleFor(x => x.AvailableHours)
            .GreaterThanOrEqualTo(0).WithMessage("Las horas disponibles no pueden ser negativas")
            .LessThanOrEqualTo(100000).WithMessage("Las horas disponibles son demasiado grandes");

        RuleFor(x => x.TotalHours)
            .GreaterThan(0).WithMessage("Las horas totales deben ser mayores a 0")
            .LessThanOrEqualTo(100000).WithMessage("Las horas totales son demasiado grandes");

        RuleFor(x => x)
            .Must(x => x.AssignedHours + x.AvailableHours <= x.TotalHours)
            .WithMessage("La suma de horas asignadas y disponibles no puede exceder las horas totales");
    }

    private bool BeValidResourceType(string type)
    {
        return Enum.TryParse<ResourceType>(type, true, out _);
    }
}

