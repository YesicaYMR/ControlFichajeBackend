using System.Diagnostics.CodeAnalysis;
using AutoMapper;
using catasa.Application.Persistence;
using Catasa.Application.Exceptions;
using Catasa.Application.Features.Auths.Users.Vms;
using Catasa.Application.Identity;
using Catasa.Domain;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Catasa.Application.Features.Auths.Users.Commands.LoginUser;

public class LoginUserCommandHandler : IRequestHandler<LoginUserCommand, AuthResponse>
{
    private readonly UserManager<Empleado> _userManager;
    private readonly SignInManager<Empleado> _signInManager;

    private readonly RoleManager<IdentityRole> _roleManager;

    private readonly IAuthService _authService;

    private readonly IMapper _mapper;

    private readonly IUnitOfWork _unitOfWork;

    public LoginUserCommandHandler(UserManager<Empleado> userManager, SignInManager<Empleado> signInManager, RoleManager<IdentityRole> roleManager, IAuthService authService, IMapper mapper, IUnitOfWork unitOfWork)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _roleManager = roleManager;
        _authService = authService;
        _mapper = mapper;
        _unitOfWork = unitOfWork;
    }

    public async Task<AuthResponse> Handle(LoginUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByEmailAsync(request.Email!);
        if (user == null) {
            throw new BadRequestException("Credenciales incorrectas");
        }
        if(!user.isActive) {
            throw new BadRequestException("Usuario inactivo");
        }
        var result = await _signInManager.CheckPasswordSignInAsync(user, request.Password!, false);
        if (!result.Succeeded) {
            throw new BadRequestException("Credenciales incorrectas");
        }


        var roles = await _userManager.GetRolesAsync(user);
        var response = new AuthResponse
        {
            Id = user.Id,
            Nombre = user.Nombre,
            Apellidos = user.Apellidos,
            UserName = user.UserName,
            Email = user.Email,
            Roles = roles,
            FechaAlta = user.Fecha_alta,
            Token = _authService.CreateToken(user, roles)
        };
        return response;
    }
}