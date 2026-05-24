using Catasa.Application.Features.Auths.Users.Vms;
using MediatR;

namespace Catasa.Application.Features.Auths.Users.Commands.LoginUser;

public class LoginUserCommand : IRequest<AuthResponse>
{
    public string? Email { get; set; }
    public string? Password { get; set; }
}