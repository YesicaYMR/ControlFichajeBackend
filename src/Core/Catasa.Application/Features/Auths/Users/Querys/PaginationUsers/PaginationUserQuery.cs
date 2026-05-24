using Catasa.Application.Features.Shared.Queries;
using Catasa.Domain;
using MediatR;

namespace Catasa.Application.Features.Auths.Users.Querys.PaginationUsers;

public class PaginationUserQuery: PaginationBaseQuery, IRequest<PaginationVm<Empleado>>
{
    
}