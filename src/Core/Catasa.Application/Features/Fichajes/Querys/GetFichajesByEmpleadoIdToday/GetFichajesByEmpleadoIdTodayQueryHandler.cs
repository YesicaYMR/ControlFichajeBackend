using System.Linq.Expressions;
using catasa.Application.Features.Fichajes.Vms;
using catasa.Application.Persistence;
using Catasa.Domain;
using MediatR;
using AutoMapper;

namespace Catasa.Application.Features.Fichajes.Querys.GetFichajesByEmpleadoIdToday;
public class GetFichajesByEmpleadoIdTodayHandler : IRequestHandler<GetFichajesByEmpleadoIdTodayQuery, List<FichajeVm>>
{

    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetFichajesByEmpleadoIdTodayHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
            _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<List<FichajeVm>> Handle(GetFichajesByEmpleadoIdTodayQuery request, CancellationToken cancellationToken)
    {        
        var includes = new List<Expression<Func<Fichaje, object>>>();
        includes.Add(f => f.Empleado!);
        var fichajes = await _unitOfWork.Repository<Fichaje>().GetAsync(
            x => x.EmpleadoId == request.EmpleadoId && x.Fecha.Date ==DateTime.Today,

            x=>x.OrderBy(f => f.Fecha),
            includes,
            true);
            var fichajesVm = _mapper.Map<List<FichajeVm>>(fichajes);
        return fichajesVm;
    }
}