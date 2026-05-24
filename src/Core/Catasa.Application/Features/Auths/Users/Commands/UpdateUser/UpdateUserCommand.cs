using Catasa.Application.Features.Auths.Users.Vms;
using MediatR;

namespace Catasa.Application.Features.Auths.Users.Commands.UpdateUser;

public class UpdateUserCommand : IRequest<AuthResponse>
{
    public string? Nombre { get; set; }
    public string? Apellidos { get; set; }
    public string? Email { get; set; }

}