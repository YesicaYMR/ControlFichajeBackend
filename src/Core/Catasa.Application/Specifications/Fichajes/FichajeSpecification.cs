using Catasa.Domain;

namespace Catasa.Application.Specifications.Fichajes;

public class FichajeSpecification:BaseSpecification<Fichaje>
{
    public FichajeSpecification(FichajeSpecificationParams fichajeParams):base(x =>
    (string.IsNullOrEmpty(fichajeParams.EmpleadoId) || x.EmpleadoId == fichajeParams.EmpleadoId)&&
    (!fichajeParams.FechaDesde.HasValue || x.Fecha >= fichajeParams.FechaDesde) &&
    (!fichajeParams.FechaHasta.HasValue || x.Fecha <= fichajeParams.FechaHasta))
    {
        AddInclude(x => x.Empleado);
        ApplyPaging(fichajeParams.PageSize * (fichajeParams.PageIndex - 1), fichajeParams.PageSize);

    if(!string.IsNullOrEmpty(fichajeParams.Sort))
            {
                switch (fichajeParams.Sort.ToLower())
                {
                    case "fechaasc":
                        AddOrderBy(x => x.Fecha);
                        break;
                    case "fechadesc":
                        AddOrderByDescending(x => x.Fecha);
                        break;
                    default:
                        AddOrderByDescending(x => x.Fecha);
                        break;
                }
            }
        else
        {
            AddOrderByDescending(x => x.Fecha);
        }
    }
}