using FluentValidation;

namespace Catasa.Application.Features.Auths.Users.Commands.UpdateUser;

public class UpdateUserCommanValidator : AbstractValidator<UpdateUserCommand>
{
    public UpdateUserCommanValidator()
    {
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre es requerido");
        
        RuleFor(x => x.Apellidos)
            .NotEmpty().WithMessage("Los apellidos son requeridos");
        
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("El email es requerido");
    }
}