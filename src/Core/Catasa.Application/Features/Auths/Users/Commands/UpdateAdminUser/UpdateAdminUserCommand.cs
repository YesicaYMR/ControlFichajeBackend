using Catasa.Domain;
using MediatR;

namespace Catasa.Application.Features.Auths.Users.Commands.UpdateAdminUser;

public class UpdateAdminUserCommand:IRequest<Empleado>
{
    public string? Id { get; set; }
    public string? Nombre { get; set; }
    public string? Apellidos { get; set; }
    public string? Email { get; set; }
    public string? Password { get; set; }
    public string? Role { get; set; }
}