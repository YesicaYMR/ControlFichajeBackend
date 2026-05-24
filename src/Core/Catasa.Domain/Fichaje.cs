using Catasa.Domain.Common;

namespace Catasa.Domain;

    public class Fichaje: BaseDomainmodel
    {
        public string EmpleadoId { get; set; }
        public DateTime Fecha { get; set; }
        public TimeSpan HoraEntrada { get; set; }
        public TipoFichaje TipoFichaje { get; set; }
        public TimeSpan? HoraSalida { get; set; }
        public virtual Empleado Empleado { get; set; }
    }
