using System.Net;
using catasa.Application.Features.Ausencias.Vms;
using catasa.Application.Features.TiposAusencia.Vms;
using Catasa.Application.Features.Ausencias.Commands.AddAusencia;
using Catasa.Application.Features.Ausencias.Querys.GetAusenciasByEmpleadoId;
using Catasa.Application.Features.TiposAusencia.Query.GetTiposAusencia;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Catasa.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class AusenciaController : ControllerBase
{
    private IMediator _mediator;

    public AusenciaController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [AllowAnonymous]
    [HttpGet("getTiposAusencia", Name = "GetTiposAusencia")]
    [ProducesResponseType(typeof(IReadOnlyList<TipoAusenciaVm>),(int) HttpStatusCode.OK)]
    public async Task<ActionResult<IReadOnlyList<TipoAusenciaVm>>> GetTiposAusencia()
    {
        var query = new GetTiposAusenciaQuery();
        return Ok(await _mediator.Send(query));
    }

    [HttpPost("Add", Name = "AddAusencias")]
[ProducesResponseType((int)HttpStatusCode.OK)]
public async Task<ActionResult<int>> AddAusencias([FromBody] AddAusenciaCommand command)
{
    var result = await _mediator.Send(command);

    return Ok(result);
}

  
    [HttpGet("listByEmpleadoId", Name = "GetAusenciasByEmpleadoId")]
    [ProducesResponseType(typeof(IEnumerable<AusenciaVm>), (int)HttpStatusCode.OK)]   
    public async Task<ActionResult<IEnumerable<AusenciaVm>>> GetAusenciasByEmpleadoId([FromQuery] string empleadoId)
    {
        var query = new GetAusenciasByEmpleadoIdQuery
    {
        EmpleadoId = empleadoId
    };
        var Ausencias = await _mediator.Send(query);
        return Ok(Ausencias);
    }
    
}