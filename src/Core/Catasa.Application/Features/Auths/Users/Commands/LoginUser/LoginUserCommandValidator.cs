using FluentValidation;

namespace Catasa.Application.Features.Auths.Users.Commands.LoginUser;

public class loginUserCommandValidator : AbstractValidator<LoginUserCommand>
{
    public loginUserCommandValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("El email es obligatorio");
        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("La contraseña es obligatoria");
    }
}