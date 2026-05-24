using System.Linq.Expressions;
using AutoMapper;
using catasa.Application.Features.Fichajes.Vms;
using catasa.Application.Persistence;
using Catasa.Domain;
using MediatR;

namespace Catasa.Application.Features.Fichajes.Querys.GetFichajesByEmpleadoId;

public class GetFichajesByEmpleadoIdHandler : IRequestHandler<GetFichajesByEmpleadoIdQuery, List<FichajeVm>>
{

    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetFichajesByEmpleadoIdHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<List<FichajeVm>> Handle(GetFichajesByEmpleadoIdQuery request, CancellationToken cancellationToken)
    {        
        var includes = new List<Expression<Func<Fichaje, object>>>();
        includes.Add(f => f.Empleado!);
        var fichajes = await _unitOfWork.Repository<Fichaje>().GetAsync(
            x => x.EmpleadoId == request.EmpleadoId,
            x=> x.OrderByDescending(f => f.Fecha),
            includes,
            true);
            var fichajesVm = _mapper.Map<List<FichajeVm>>(fichajes);
        return fichajesVm;
    }
}