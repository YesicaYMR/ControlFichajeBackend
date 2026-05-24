using Catasa.Domain;
using MediatR;

namespace Catasa.Application.Features.Auths.Users.Commands.UpdateAdminStatusUser;

public class UpdateAdminStatusUserCommand : IRequest<Empleado>
{
    public string? Id { get; set; }

}