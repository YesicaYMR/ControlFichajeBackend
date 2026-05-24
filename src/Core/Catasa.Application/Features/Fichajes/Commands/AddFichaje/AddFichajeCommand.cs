using catasa.Application.Features.Fichajes.Vms;
using Catasa.Domain;
using MediatR;

namespace Catasa.Application.Features.Fichajes.Commands.AddFichaje;

public class AddFichajeCommand : IRequest<FichajeVm>
{
    public TipoFichaje TipoFichaje { get; set; }

    public string EmpleadoId { get; set; }
}
