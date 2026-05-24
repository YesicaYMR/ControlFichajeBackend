using Catasa.Domain;

namespace Catasa.Application.Specifications.Fichajes;
public class FichajeForCountingSpecification :BaseSpecification<Fichaje>
{
    public FichajeForCountingSpecification(FichajeSpecificationParams fichajeParams):base(x =>
    (string.IsNullOrEmpty(fichajeParams.EmpleadoId)|| x.EmpleadoId == fichajeParams.EmpleadoId)&&
    (!fichajeParams.FechaDesde.HasValue || x.Fecha >= fichajeParams.FechaDesde) &&
    (!fichajeParams.FechaHasta.HasValue || x.Fecha <= fichajeParams.FechaHasta))
    {
        
    }
}