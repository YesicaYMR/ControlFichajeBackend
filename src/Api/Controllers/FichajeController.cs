using System.Net;
using catasa.Application.Features.Fichajes.Vms;
using Catasa.Application.Features.Fichajes.Commands.AddFichaje;
using Catasa.Application.Features.Fichajes.Querys.GetFichajes;
using Catasa.Application.Features.Fichajes.Querys.GetFichajesByEmpleadoId;
using Catasa.Application.Features.Fichajes.Querys.GetFichajesByEmpleadoIdToday;
using Catasa.Application.Features.Fichajes.Querys.PaginationFichajes;
using Catasa.Application.Features.Shared.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Catasa.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class FichajeController : ControllerBase
{
    private IMediator _mediator;
    public FichajeController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("list", Name = "GetFichajes")]
    [ProducesResponseType(typeof(IEnumerable<FichajeVm>), (int)HttpStatusCode.OK)]   
    public async Task<ActionResult<IEnumerable<FichajeVm>>> GetFichajes()
    {
        var query = new GetFichajesQuery();
        var fichajes = await _mediator.Send(query);
        return Ok(fichajes);
    }

    [HttpGet("paginationFichajes", Name = "PaginationFichajes")]
    [ProducesResponseType(typeof(PaginationVm<FichajeVm>), (int)HttpStatusCode.OK)]
    public async Task<ActionResult<PaginationVm<FichajeVm>>> PaginationFichajes(
        [FromQuery] PaginationFichajesQuery query)
    {
        var fichajesPaginados = await _mediator.Send(query);
        return Ok(fichajesPaginados);
    }


[HttpPost("Add", Name = "AddFichaje")]
[ProducesResponseType((int)HttpStatusCode.OK)]
public async Task<ActionResult<int>> AddFichaje([FromBody] AddFichajeCommand command)
{
    var result = await _mediator.Send(command);

    return Ok(result);
}

  
    [HttpGet("listByEmpleadoId", Name = "GetFichajesByEmpleadoId")]
    [ProducesResponseType(typeof(IEnumerable<FichajeVm>), (int)HttpStatusCode.OK)]   
    public async Task<ActionResult<IEnumerable<FichajeVm>>> GetFichajesByEmpleadoId([FromQuery] string empleadoId)
    {
        var query = new GetFichajesByEmpleadoIdQuery
    {
        EmpleadoId = empleadoId
    };
        var fichajes = await _mediator.Send(query);
        return Ok(fichajes);
    }

    [HttpGet("listByEmpleadoIdToday", Name = "GetFichajesByEmpleadoIdToday")]
    [ProducesResponseType(typeof(IEnumerable<FichajeVm>), (int)HttpStatusCode.OK)]   
    public async Task<ActionResult<IEnumerable<FichajeVm>>> GetFichajesByEmpleadoIdToday([FromQuery] string empleadoId)
    {
        var query = new GetFichajesByEmpleadoIdTodayQuery
    {
        EmpleadoId = empleadoId
    };
        var fichajes = await _mediator.Send(query);
        return Ok(fichajes);
    }


}