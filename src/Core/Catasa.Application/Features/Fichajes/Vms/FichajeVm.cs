using Catasa.Domain;

namespace catasa.Application.Features.Fichajes.Vms;
public class FichajeVm
{
    public int Id { get; set; }
    public DateTime Fecha { get; set; }
     public TimeSpan HoraEntrada { get; set; }
    public TipoFichaje TipoFichaje { get; set; }
    public TimeSpan? HoraSalida { get; set; }
    public string EmpleadoId { get; set; }
    public string EmpleadoNombre { get; set; }
}