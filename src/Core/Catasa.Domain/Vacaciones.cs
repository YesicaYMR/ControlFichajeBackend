using Catasa.Domain.Common;

namespace Catasa.Domain;

    public class Vacaciones: BaseDomainmodel
    {
        public string EmpleadoId { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public virtual Empleado Empleado { get; set; }
   
    }