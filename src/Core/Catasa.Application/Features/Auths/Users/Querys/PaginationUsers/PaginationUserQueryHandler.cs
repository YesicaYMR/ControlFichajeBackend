using catasa.Application.Persistence;
using Catasa.Application.Features.Shared.Queries;
using Catasa.Application.Specifications.Users;
using Catasa.Domain;
using MediatR;

namespace Catasa.Application.Features.Auths.Users.Querys.PaginationUsers;

public class PaginationUserQueryHandler : IRequestHandler<PaginationUserQuery, PaginationVm<Empleado>>
{
   private readonly IUnitOfWork _unitOfWork;
    
    public PaginationUserQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<PaginationVm<Empleado>> Handle(PaginationUserQuery request, CancellationToken cancellationToken)
    {
        var userSpecificationParams = new UserSpecificationParams
        {
            PageIndex = request.PageIndex,
            PageSize = request.PageSize,
            Search = request.Search,
            Sort = request.Sort
        };
        var spec = new UserSpecification(userSpecificationParams);
        var empleados = await _unitOfWork.Repository<Empleado>().GetAllWithSpec(spec);
        var specCount = new UserForCountingSpecification(userSpecificationParams);
        var totalEmpleados = await _unitOfWork.Repository<Empleado>().CountAsync(specCount);
        var rounded = Math.Ceiling(Convert.ToDecimal(totalEmpleados)/Convert.ToDecimal(request.PageSize));
        var totalPages = Convert.ToInt32(rounded);
        var empleadoByPage = empleados.Count();
        
        var paginationVm = new PaginationVm<Empleado>
        {
            Count = totalEmpleados,
            Data = (List<Empleado>)empleados,
            PageIndex = request.PageIndex,
            PageCount = totalPages,
            PageSize = request.PageSize,
            ResultsByPage = empleadoByPage
        };
        return paginationVm;
    }
}