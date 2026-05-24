using catasa.Application.Features.TiposAusencia.Vms;

namespace catasa.Application.Features.Ausencias.Vms;
public class AusenciaVm
{
    public DateTime FechaInicio { get; set; }
    public DateTime FechaFin { get; set; }
    public int TipoAusenciaId { get; set; }
    public string EmpleadoNombre { get; set; }      

}