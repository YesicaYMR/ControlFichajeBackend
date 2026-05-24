using Catasa.Application.Features.Auths.Users.Vms;
using MediatR;

namespace Catasa.Application.Features.Auths.Users.Commands.RegisterUser;

public class RegisterUserCommand : IRequest<AuthResponse>
{
    public string? Nombre { get; set; }
    public string? Apellidos { get; set; }
    public string? Email { get; set; }
    public string? Password { get; set; }

    public DateTime? Fecha_alta { get; set; }
    public string? UserName { get; set; }


}