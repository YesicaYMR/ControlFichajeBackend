using System.Linq.Expressions;
using AutoMapper;
using catasa.Application.Features.Vacaciones.Vms;
using catasa.Application.Persistence;
using Catasa.Domain;
using MediatR;
using VacacionesEntity = Catasa.Domain.Vacaciones;

namespace Catasa.Application.Features.Vacaciones.Querys.GetVacacionesByEmpleadoId;

public class GetVacacionesByEmpleadoIdHandler : IRequestHandler<GetVacacionesByEmpleadoIdQuery, List<VacacionesVm>>
{

    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetVacacionesByEmpleadoIdHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<List<VacacionesVm>> Handle(GetVacacionesByEmpleadoIdQuery request, CancellationToken cancellationToken)
    {        
        var includes = new List<Expression<Func<VacacionesEntity, object>>>();
        includes.Add(f => f.Empleado!);
        var vacaciones = await _unitOfWork.Repository<VacacionesEntity>().GetAsync(
            x => x.EmpleadoId == request.EmpleadoId,
            x=>x.OrderByDescending(f => f.FechaInicio),
            includes,
            true);
            var VacacionesVm = _mapper.Map<List<VacacionesVm>>(vacaciones);
        return VacacionesVm;
    }
}