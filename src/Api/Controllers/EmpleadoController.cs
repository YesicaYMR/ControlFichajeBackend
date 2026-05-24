using System.Net;
using Catasa.Application.Features.Auths.Roles.Query.GetRoles;
using Catasa.Application.Features.Auths.Users.Commands.LoginUser;
using Catasa.Application.Features.Auths.Users.Commands.RegisterUser;
using Catasa.Application.Features.Auths.Users.Commands.ResetPassword;
using Catasa.Application.Features.Auths.Users.Commands.UpdateAdminStatusUser;
using Catasa.Application.Features.Auths.Users.Commands.UpdateAdminUser;
using Catasa.Application.Features.Auths.Users.Commands.UpdateUser;
using Catasa.Application.Features.Auths.Users.Querys.GetUserById;
using Catasa.Application.Features.Auths.Users.Querys.PaginationUsers;
using Catasa.Application.Features.Auths.Users.Vms;
using Catasa.Application.Features.Shared.Queries;
using Catasa.Application.Models.Authorization;
using Catasa.Domain;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Catasa.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class EmpleadoController : ControllerBase
{
    private IMediator _mediator;

    public EmpleadoController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [AllowAnonymous]
    [HttpPost("login", Name = "Login")]
    [ProducesResponseType((int) HttpStatusCode.OK)]
    public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginUserCommand command)
    {
        return await _mediator.Send(command);
    }

    [HttpPost("register", Name = "Register")]
    [ProducesResponseType((int) HttpStatusCode.OK)]
    public async Task<ActionResult<AuthResponse>> Register([FromForm] RegisterUserCommand command)
    {
        return await _mediator.Send(command);
    }

    [HttpPut("updatePassword", Name = "UpdatePassword")]
    [ProducesResponseType((int) HttpStatusCode.OK)]
    public async Task<ActionResult<Unit>> UpdatePassword([FromBody] ResetPasswordCommand command)
    {
        return await _mediator.Send(command);
    }

    [HttpPut("update", Name = "Update")]
    [ProducesResponseType((int) HttpStatusCode.OK)]
    public async Task<ActionResult<AuthResponse>> Update([FromForm] UpdateUserCommand command)
    {
        return await _mediator.Send(command);
    }

    [Authorize(Roles = Role.ADMIN)]
    [HttpPut("updateAdminUser", Name = "UpdateAdminUser")]
    [ProducesResponseType(typeof(Empleado), (int) HttpStatusCode.OK)]
    public async Task<ActionResult<Empleado>> UpdateAdminUser([FromBody] UpdateAdminUserCommand command)
    {
        return await _mediator.Send(command);
    }

    [Authorize(Roles = Role.ADMIN)]
    [HttpPut("updateAdminStatusUser", Name = "UpdateAdminStatusUser")]
    [ProducesResponseType(typeof(Empleado), (int) HttpStatusCode.OK)]
    public async Task<ActionResult<Empleado>> UpdateAdminStatusUser([FromBody] UpdateAdminStatusUserCommand command)
    {
        return await _mediator.Send(command);
    }

    [Authorize(Roles = Role.ADMIN)]
    [HttpGet("{id}", Name = "GetEmpleadoById")]
    [ProducesResponseType(typeof(AuthResponse), (int) HttpStatusCode.OK)]
    public async Task<ActionResult<AuthResponse>> GetEmpleadoById(string id)
    {        
        var query = new GetUserByIdQuery(id);
        return await _mediator.Send(query);
    }

    [Authorize(Roles = Role.ADMIN)]
    [HttpGet("paginationEmpleados", Name = "PaginationEmpleados")]
    [ProducesResponseType(typeof(PaginationVm<Empleado>), (int) HttpStatusCode.OK)]
    public async Task<ActionResult<PaginationVm<Empleado>>> PaginationEmpleados([FromQuery] PaginationUserQuery query)
    {
        var pagintationUser =  await _mediator.Send(query);
        return Ok(pagintationUser);
    }

    [AllowAnonymous]
    [HttpGet("getRoles", Name = "GetRolesList")]
    [ProducesResponseType(typeof(List<string>), (int) HttpStatusCode.OK)]
    public async Task<ActionResult<List<string>>> GetRolesList()
    {
        var query = new GetRolesQuery();
        return Ok(await _mediator.Send(query));
    }

}