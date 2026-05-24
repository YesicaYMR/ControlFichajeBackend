using FluentValidation;

namespace Catasa.Application.Features.Auths.Users.Commands.UpdateAdminUser;

public class UpdateAdminUserValidator : AbstractValidator<UpdateAdminUserCommand>
{
    public UpdateAdminUserValidator()
    {
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre es requerido");
        
        RuleFor(x => x.Apellidos)
            .NotEmpty().WithMessage("Los apellidos son requeridos");
        
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("El email es requerido");
        
        RuleFor(x => x.Role)
            .NotEmpty().WithMessage("El rol es requerido");
    }
}