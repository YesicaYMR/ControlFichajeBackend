using System.Linq.Expressions;
using AutoMapper;
using catasa.Application.Features.Ausencias.Vms;
using catasa.Application.Persistence;
using Catasa.Application.Features.Ausencias.Querys.GetAusenciasByEmpleadoId;
using Catasa.Domain;
using MediatR;


namespace Catasa.Application.Features.Ausencias.Querys.GetAusenciasByEmpleadoId;

public class GetAusenciaByEmpleadoIdHandler : IRequestHandler<GetAusenciasByEmpleadoIdQuery, List<AusenciaVm>>
{

    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetAusenciaByEmpleadoIdHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<List<AusenciaVm>> Handle(GetAusenciasByEmpleadoIdQuery request, CancellationToken cancellationToken)
    {        
        var includes = new List<Expression<Func<Ausencia, object>>>();
        includes.Add(f => f.Empleado!);
        includes.Add(f => f.TipoAusencia!);
        var ausencia = await _unitOfWork.Repository<Ausencia>().GetAsync(
            x => x.EmpleadoId == request.EmpleadoId,
            x=>x.OrderByDescending(f => f.FechaInicio),
            includes,
            true);
            var AusenciaVm = _mapper.Map<List<AusenciaVm>>(ausencia);
        return AusenciaVm;
    }
}