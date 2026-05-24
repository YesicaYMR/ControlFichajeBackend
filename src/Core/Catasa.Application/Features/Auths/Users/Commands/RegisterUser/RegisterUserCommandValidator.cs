using FluentValidation;

namespace Catasa.Application.Features.Auths.Users.Commands.RegisterUser;

public class RegisterUserCommandValidator : AbstractValidator<RegisterUserCommand>
{
    public RegisterUserCommandValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("El email es obligatorio");
        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("La contraseña es obligatoria");
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre es obligatorio");
        RuleFor(x => x.Apellidos)
            .NotEmpty().WithMessage("Los apellidos son obligatorios");
        RuleFor(x => x.UserName)
            .NotEmpty().WithMessage("El nombre de usuario es obligatorio");
            RuleFor(x => x.Password)
    .NotEmpty().WithMessage("La contraseña es obligatoria")
    .MinimumLength(7).WithMessage("La contraseña debe tener al menos 7 caracteres")
    .Matches("[A-Z]").WithMessage("La contraseña debe contener al menos una mayúscula")
    .Matches("[a-z]").WithMessage("La contraseña debe contener al menos una minúscula")
    .Matches("[0-9]").WithMessage("La contraseña debe contener al menos un número")
    .Matches("[^a-zA-Z0-9]").WithMessage("La contraseña debe contener al menos un símbolo");

    }
}