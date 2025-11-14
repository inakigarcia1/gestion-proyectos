using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;
using ProjectManagement.Application.DTOs;

namespace ProjectManagement.Application.Validators;
public class UpdateTeamMemberDtoValidator : AbstractValidator<UpdateTeamMemberDto>
{
    public UpdateTeamMemberDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre es requerido")
            .MaximumLength(200).WithMessage("El nombre no puede exceder 200 caracteres");

        RuleFor(x => x.Dni)
            .MaximumLength(20).WithMessage("El DNI no puede exceder 20 caracteres");

        RuleFor(x => x.Phone)
            .MaximumLength(20).WithMessage("El teléfono no puede exceder 20 caracteres")
            .Matches(@"^[\d\s\-\+\(\)]+$").WithMessage("El formato del teléfono no es válido")
            .When(x => !string.IsNullOrEmpty(x.Phone));

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("El email es requerido")
            .MaximumLength(200).WithMessage("El email no puede exceder 200 caracteres")
            .EmailAddress().WithMessage("El formato del email no es válido");

        RuleFor(x => x.Domicilio)
            .MaximumLength(500).WithMessage("El domicilio no puede exceder 500 caracteres");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("La contraseña es requerida")
            .MinimumLength(4).WithMessage("La contraseña debe tener al menos 4 caracteres")
            .MaximumLength(100).WithMessage("La contraseña no puede exceder 100 caracteres");
    }
}
