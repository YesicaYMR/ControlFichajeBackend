using Catasa.Application.Exceptions;
using Catasa.Application.Features.Auths.Users.Vms;
using Catasa.Application.Identity;
using Catasa.Domain;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Catasa.Application.Features.Auths.Users.Commands.UpdateUser;

public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, AuthResponse>
{
private readonly UserManager<Empleado> _userManager;
private RoleManager<IdentityRole> _roleManager;
private readonly IAuthService _authService;

    public UpdateUserCommandHandler(UserManager<Empleado> userManager, RoleManager<IdentityRole> roleManager, IAuthService authService)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _authService = authService;
    }

    public async Task<AuthResponse> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var updateEmpleado= await _userManager.FindByNameAsync(_authService.GetSessionUser());
        if (updateEmpleado == null)
        {
            throw new BadRequestException("Usuario no encontrado");
        }
        updateEmpleado.Nombre = request.Nombre;
        updateEmpleado.Apellidos = request.Apellidos;
        updateEmpleado.Email = request.Email;
        var result=await _userManager.UpdateAsync(updateEmpleado);
        if (!result.Succeeded)
        {
            throw new Exception("Error al actualizar el usuario");
        }
        var userById= await _userManager.FindByEmailAsync(request.Email!);
        var roles = await _userManager.GetRolesAsync(userById!);

        return new AuthResponse
        {
            Id = userById!.Id,
            Nombre = userById.Nombre,
            Apellidos = userById.Apellidos,
            Email = userById.Email,
            Token = _authService.CreateToken(userById, roles),
            Roles = roles
        };

    }
}