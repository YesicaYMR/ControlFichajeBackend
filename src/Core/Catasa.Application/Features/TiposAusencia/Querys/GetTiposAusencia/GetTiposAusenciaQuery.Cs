using catasa.Application.Features.TiposAusencia.Vms;
using MediatR;

namespace Catasa.Application.Features.TiposAusencia.Query.GetTiposAusencia;

public class GetTiposAusenciaQuery:IRequest<IReadOnlyList<TipoAusenciaVm>>
{
    
}