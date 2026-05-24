using catasa.Application.Features.Ausencias.Vms;
using catasa.Application.Features.Fichajes.Vms;
using catasa.Application.Features.Vacaciones.Vms;
using Catasa.Domain;

namespace Catasa.Application.Features.Auths.Users.Vms;
public class AuthResponse
{
public string? Id { get; set; }
public string? Nombre { get; set; }
public string? Apellidos { get; set; }
 public string? UserName { get; set; }
public string? Email { get; set; }
public string? Token { get; set; }
public ICollection<string>? Roles { get; set; }
public DateTime? FechaAlta { get; set; }

}