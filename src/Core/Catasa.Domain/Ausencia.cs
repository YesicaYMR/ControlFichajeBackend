using Catasa.Domain.Common;

namespace Catasa.Domain;

    public class Ausencia: BaseDomainmodel
    {
        public string EmpleadoId { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public int TipoAusenciaId { get; set; } 
        public virtual Empleado Empleado { get; set; }
        public virtual TipoAusencia TipoAusencia { get; set; }
    }
