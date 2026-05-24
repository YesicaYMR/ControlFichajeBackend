using Catasa.Domain;
using Org.BouncyCastle.Crypto.Modes;

namespace Catasa.Application.Specifications.Users;

public class UserSpecification:BaseSpecification<Empleado>
{
    public UserSpecification(UserSpecificationParams userParams)
        : base(x =>
            string.IsNullOrEmpty(userParams.Search) || x.Nombre!.ToLower().Contains(userParams.Search)
            ||  x.Apellidos!.ToLower().Contains(userParams.Search)
            ||  x.Email!.ToLower().Contains(userParams.Search) 
        
        )
    {
        ApplyPaging(userParams.PageSize * (userParams.PageIndex - 1), userParams.PageSize);
        if(!string.IsNullOrEmpty(userParams.Sort))
        {
            switch (userParams.Sort)
            {
                case "nombreAsc":
                    AddOrderBy(x => x.Nombre);
                    break;
                case "nombreDesc":
                    AddOrderByDescending(x => x.Nombre);
                    break;
                case "apellidosAsc":
                    AddOrderBy(x => x.Apellidos);
                    break;
                case "apellidosDesc":
                    AddOrderByDescending(x => x.Apellidos);
                    break;
                default:
                    AddOrderBy(x => x.Nombre);
                    break;
            }
        }
        else
        {
            AddOrderByDescending(x => x.Nombre);
        }
    }
}