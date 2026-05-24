
using catasa.Application.Features.Ausencias.Vms;

using Catasa.Domain;
using MediatR;

namespace Catasa.Application.Features.Ausencias.Commands.AddAusencia;

public class AddAusenciaCommand : IRequest<AusenciaVm>
{
        public string EmpleadoId { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
         public int TipoAusenciaId { get; set; }
}
