using catasa.Application.Features.Ausencias.Vms;
using Catasa.Domain;
using MediatR;

namespace Catasa.Application.Features.Ausencias.Querys.GetAusenciasByEmpleadoId;

public class GetAusenciasByEmpleadoIdQuery:IRequest<List<AusenciaVm>>
{
    public DateTime FechaInicio { get; set; }
   public DateTime FechaFin { get; set; }
    public int TipoAusenciaId { get; set; }
    public string EmpleadoId { get; set; }
}