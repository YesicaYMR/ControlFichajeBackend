using catasa.Application.Features.Fichajes.Vms;
using Catasa.Domain;
using MediatR;

namespace Catasa.Application.Features.Fichajes.Querys.GetFichajesByEmpleadoIdToday;

public class GetFichajesByEmpleadoIdTodayQuery:IRequest<List<FichajeVm>>
{
    public DateTime Fecha { get; set; }
     public TimeSpan HoraEntrada { get; set; }
    public TipoFichaje TipoFichaje { get; set; }
    public TimeSpan? HoraSalida { get; set; }
    public string EmpleadoId { get; set; }
}