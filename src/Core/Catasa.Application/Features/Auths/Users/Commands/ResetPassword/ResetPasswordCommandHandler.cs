using Catasa.Application.Exceptions;
using Catasa.Application.Identity;
using Catasa.Domain;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Catasa.Application.Features.Auths.Users.Commands.ResetPassword;

public class ResetPasswordCommandHandler : IRequestHandler<ResetPasswordCommand>
{
    private readonly UserManager<Empleado> _userManager;
    private readonly IAuthService _authService;

    public ResetPasswordCommandHandler(UserManager<Empleado> userManager, IAuthService authService)
    {
        _userManager = userManager;
        _authService = authService;
    }
    public async Task<Unit> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
    {
       var updateEmpleado = await _userManager.FindByNameAsync(_authService.GetSessionUser());
        if (updateEmpleado == null)
        {
            throw new BadRequestException("El usuario no existe");
        }
        var resultValidateOldPassword = _userManager.PasswordHasher.VerifyHashedPassword(updateEmpleado, updateEmpleado.PasswordHash!, request.OldPassword!);
        if (resultValidateOldPassword == PasswordVerificationResult.Failed)
        {
            throw new BadRequestException("La contraseña actual es incorrecta");
        }
       var hashNewPassword = _userManager.PasswordHasher.HashPassword(updateEmpleado, request.NewPassword!);
        updateEmpleado.PasswordHash = hashNewPassword;
        var result = await _userManager.UpdateAsync(updateEmpleado);
        if (!result.Succeeded)
        {
            throw new Exception("No se pudo cambiar la contraseña");
        }
        return Unit.Value;
    }
}