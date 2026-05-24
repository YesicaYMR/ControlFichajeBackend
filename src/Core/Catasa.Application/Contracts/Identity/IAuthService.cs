using Catasa.Domain;

namespace   Catasa.Application.Identity;

public interface IAuthService
{
    string GetSessionUser();

    string CreateToken(Empleado empleado, IList<string>? roles);

}