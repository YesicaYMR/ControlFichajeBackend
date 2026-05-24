using Catasa.Application.Exceptions;
using Catasa.Application.Identity;
using Catasa.Domain;
using MediatR;
using Microsoft.AspNetCore.DataProtection.AuthenticatedEncryption;
using Microsoft.AspNetCore.Identity;

namespace Catasa.Application.Features.Auths.Users.Commands.UpdateAdminUser;

public class UpdateAdminUserCommandHandler : IRequestHandler<UpdateAdminUserCommand, Empleado>
{

    private readonly UserManager<Empleado> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly IAuthService _authService;

    public UpdateAdminUserCommandHandler(UserManager<Empleado> userManager, RoleManager<IdentityRole> roleManager, IAuthService authService)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _authService = authService;
    }

    public async Task<Empleado> Handle(UpdateAdminUserCommand request, CancellationToken cancellationToken)
    {
        var updateEmpleado = await _userManager.FindByIdAsync(request.Id!);
        if (updateEmpleado == null)
        {
            throw new BadRequestException("Usuario no encontrado");
        }

        updateEmpleado.Nombre = request.Nombre;
        updateEmpleado.Apellidos = request.Apellidos;
        updateEmpleado.Email = request.Email;
        if (!string.IsNullOrWhiteSpace(request.Password))
{
    updateEmpleado.PasswordHash = _userManager.PasswordHasher.HashPassword(updateEmpleado, request.Password!);
}

        var result = await _userManager.UpdateAsync(updateEmpleado);
        if (!result.Succeeded)
        {
            throw new Exception("Error al actualizar el usuario");
        }

        var role= await _roleManager.FindByNameAsync(request.Role!);
        if (role == null)
        {
            throw new BadRequestException("Rol no encontrado");
        }
        await _userManager.AddToRoleAsync(updateEmpleado, role.Name!);
        
        return updateEmpleado;
    }
}