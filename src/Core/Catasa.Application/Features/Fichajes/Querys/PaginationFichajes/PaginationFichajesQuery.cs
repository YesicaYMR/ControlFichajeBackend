using catasa.Application.Features.Fichajes.Vms;
using Catasa.Application.Features.Shared.Queries;
using MediatR;

namespace Catasa.Application.Features.Fichajes.Querys.PaginationFichajes;

public class PaginationFichajesQuery:PaginationBaseQuery, IRequest<PaginationVm<FichajeVm>>
{
    public string? EmpleadoId { get; set; }
    public DateTime? FechaDesde { get; set; }
    public DateTime? FechaHasta { get; set; }
}