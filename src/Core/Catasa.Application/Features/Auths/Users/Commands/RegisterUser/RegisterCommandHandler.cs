using Catasa.Application.Exceptions;
using Catasa.Application.Features.Auths.Users.Commands.RegisterUser;
using Catasa.Application.Features.Auths.Users.Vms;
using Catasa.Application.Identity;
using Catasa.Domain;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Catasa.Application.Features.Auths.Users.Commands.RegisterUserUser;

public class RegisterCommandHandler : IRequestHandler<RegisterUserCommand, AuthResponse>
{
    private readonly IAuthService _authService;
    private readonly UserManager<Empleado> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public RegisterCommandHandler(IAuthService authService, UserManager<Empleado> userManager, RoleManager<IdentityRole> roleManager)
    {
        _authService = authService;
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task<AuthResponse> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        var existenteUserByEmail = await _userManager.FindByEmailAsync(request.Email!) is null? false:true;
        if (existenteUserByEmail)
        {
            throw new BadRequestException($"El email {request.Email} ya está registrado");
        }
        var existenteUserByUserName = await _userManager.FindByNameAsync(request.UserName!) is null? false:true;
        if (existenteUserByUserName)
        {
            throw new BadRequestException($"El empleado {request.UserName} ya está registrado");
        }
        var empleado = new Empleado
        {
            Nombre = request.Nombre!,
            Apellidos = request.Apellidos!,
            Email = request.Email!,
            UserName = request.UserName!,
            Fecha_alta = DateTime.Now
        };
        var result = await _userManager.CreateAsync(empleado!, request.Password!);
        if (result.Succeeded)
        {
            await _userManager.AddToRoleAsync(empleado, AppRole.User);
            var roles = await _userManager.GetRolesAsync(empleado);
            return new AuthResponse
            {
                Id = empleado.Id,
                Nombre = empleado.Nombre,
                Apellidos = empleado.Apellidos,
                UserName = empleado.UserName,
                Email = empleado.Email,
                Roles = roles,
                FechaAlta = empleado.Fecha_alta,
                Token = _authService.CreateToken(empleado, roles)
            };
        }
        else
        {
                var errors = string.Join(" | ", result.Errors.Select(e => e.Description));
    throw new Exception(errors);
            //throw new Exception("No se pudo registrar el usuario");
        }

    }
}