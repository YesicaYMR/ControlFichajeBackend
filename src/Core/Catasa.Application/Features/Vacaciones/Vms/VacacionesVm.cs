namespace catasa.Application.Features.Vacaciones.Vms;

    public class VacacionesVm
    {
         public int Id            { get; set; }
        public string EmpleadoId { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public string EmpleadoNombre { get; set; }
    }
