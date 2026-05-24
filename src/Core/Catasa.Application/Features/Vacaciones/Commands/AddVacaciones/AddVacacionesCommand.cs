using catasa.Application.Features.Vacaciones.Vms;
using Catasa.Domain;
using MediatR;

namespace Catasa.Application.Features.Vacaciones.Commands.AddVacaciones;

public class AddVacacionesCommand : IRequest<VacacionesVm>
{
        public string EmpleadoId { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
}
