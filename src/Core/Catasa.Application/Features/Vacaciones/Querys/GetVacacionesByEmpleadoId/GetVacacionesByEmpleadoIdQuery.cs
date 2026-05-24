using catasa.Application.Features.Vacaciones.Vms;
using Catasa.Domain;
using MediatR;

namespace Catasa.Application.Features.Vacaciones.Querys.GetVacacionesByEmpleadoId;

public class GetVacacionesByEmpleadoIdQuery:IRequest<List<VacacionesVm>>
{
    public DateTime FechaInicio { get; set; }
   public DateTime FechaFin { get; set; }
    public string EmpleadoId { get; set; }
}