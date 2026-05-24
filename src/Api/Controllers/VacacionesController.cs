using System.Net;
using catasa.Application.Features.Vacaciones.Vms;
using Catasa.Application.Features.Vacaciones.Commands.AddVacaciones;
using Catasa.Application.Features.Vacaciones.Querys.GetVacacionesByEmpleadoId;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Catasa.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class VacacionesController : ControllerBase
{
    private IMediator _mediator;
    public VacacionesController(IMediator mediator)
    {
        _mediator = mediator;
    }

   


[HttpPost("Add", Name = "AddVacaciones")]
[ProducesResponseType((int)HttpStatusCode.OK)]
public async Task<ActionResult<int>> AddVacaciones([FromBody] AddVacacionesCommand command)
{
    var result = await _mediator.Send(command);

    return Ok(result);
}

  
    [HttpGet("listByEmpleadoId", Name = "GetVacacionesByEmpleadoId")]
    [ProducesResponseType(typeof(IEnumerable<VacacionesVm>), (int)HttpStatusCode.OK)]   
    public async Task<ActionResult<IEnumerable<VacacionesVm>>> GetVacacionessByEmpleadoId([FromQuery] string empleadoId)
    {
        var query = new GetVacacionesByEmpleadoIdQuery
    {
        EmpleadoId = empleadoId
    };
        var vacaciones = await _mediator.Send(query);
        return Ok(vacaciones);
    }
}