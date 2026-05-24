using Catasa.Application.Features.Auths.Users.Vms;
using MediatR;

namespace Catasa.Application.Features.Auths.Users.Querys.GetUserById;

public class GetUserByIdQuery : IRequest<AuthResponse>
{
    public string? Id { get; set; }

    public GetUserByIdQuery(string id)
    {
        Id= id ?? throw new ArgumentNullException(nameof(id));        
    }
}