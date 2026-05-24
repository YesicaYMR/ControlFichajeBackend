using Catasa.Application.Exceptions;
using Catasa.Domain;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;

namespace Catasa.Application.Features.Auths.Users.Commands.UpdateAdminStatusUser;

public class UpdateAdminStatusUserCommandHandler : IRequestHandler<UpdateAdminStatusUserCommand, Empleado>
{
    private readonly UserManager<Empleado> _userManager;

    public UpdateAdminStatusUserCommandHandler(UserManager<Empleado> userManager)
    {
        _userManager = userManager;
    }

    public async Task<Empleado> Handle(UpdateAdminStatusUserCommand request, CancellationToken cancellationToken)
    {
        var empleado = await _userManager.FindByIdAsync(request.Id!);
        if (empleado == null)
        {
            throw new BadRequestException($"No se encontró el empleado");
        }

        empleado.isActive = !empleado.isActive;
        empleado.Fecha_baja = empleado.Fecha_baja == null ? DateTime.Now : null;
        var result =await _userManager.UpdateAsync(empleado);
        if (!result.Succeeded)
        {
            throw new BadRequestException($"No se pudo actualizar el estado del empleado");
        }

        return empleado;
    }
}