using Catasa.Application.Features.Auths.Users.Vms;
using Catasa.Domain;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Catasa.Application.Features.Auths.Users.Querys.GetUserById;

public class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, AuthResponse>
{
    private readonly UserManager<Empleado> _userManager;

    public GetUserByIdQueryHandler(UserManager<Empleado> userManager)
    {
        _userManager = userManager;
    }

    public async Task<AuthResponse> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByIdAsync(request.Id!);
        if (user == null)
        {
            throw new Exception($"No se encontró el empleado");
        }
        return new AuthResponse
        {
            Id = user.Id,
            Nombre = user.Nombre,
            Apellidos = user.Apellidos,
            Email = user.Email,
            Roles = await _userManager.GetRolesAsync(user),
            FechaAlta = user.Fecha_alta

        };
    }
}