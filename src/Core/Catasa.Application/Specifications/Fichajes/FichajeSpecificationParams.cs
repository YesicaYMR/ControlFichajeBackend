namespace Catasa.Application.Specifications.Fichajes;
public class FichajeSpecificationParams:SpecificationParams
{
    public string? EmpleadoId { get; set; }
    public DateTime? FechaDesde { get; set; }
    public DateTime? FechaHasta { get; set; }
}