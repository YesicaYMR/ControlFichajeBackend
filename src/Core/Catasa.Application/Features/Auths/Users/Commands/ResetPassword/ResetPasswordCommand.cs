using MediatR;

namespace Catasa.Application.Features.Auths.Users.Commands.ResetPassword;

public class ResetPasswordCommand : IRequest
{
    public string? OldPassword { get; set; }
    public string? NewPassword { get; set; }
}