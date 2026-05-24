using Catasa.Domain;

namespace Catasa.Application.Specifications.Users;
public class UserForCountingSpecification:BaseSpecification<Empleado>
{
    public UserForCountingSpecification(UserSpecificationParams userParams)
        : base(x =>
            string.IsNullOrEmpty(userParams.Search) || x.Nombre!.ToLower().Contains(userParams.Search)
            ||  x.Apellidos!.ToLower().Contains(userParams.Search)
            ||  x.Email!.ToLower().Contains(userParams.Search)         
        )
    {        
    }
}