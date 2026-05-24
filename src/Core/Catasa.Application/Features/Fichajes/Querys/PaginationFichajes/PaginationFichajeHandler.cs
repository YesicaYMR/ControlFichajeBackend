using AutoMapper;
using catasa.Application.Features.Fichajes.Vms;
using catasa.Application.Persistence;
using Catasa.Application.Features.Shared.Queries;
using Catasa.Application.Specifications.Fichajes;
using Catasa.Domain;
using MediatR;

namespace Catasa.Application.Features.Fichajes.Querys.PaginationFichajes;

public class PaginationFichajeHandler:IRequestHandler<PaginationFichajesQuery, PaginationVm<FichajeVm>>
{
private readonly IUnitOfWork _unitOfWork;
private readonly IMapper _mapper;
    public PaginationFichajeHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<PaginationVm<FichajeVm>> Handle(PaginationFichajesQuery request, CancellationToken cancellationToken)
    {
        var fichajeSpecificationParams= new FichajeSpecificationParams
        {
            EmpleadoId = request.EmpleadoId,
            FechaDesde = request.FechaDesde,
            FechaHasta = request.FechaHasta,
            PageIndex = request.PageIndex,
            PageSize = request.PageSize,
            Sort = request.Sort,
            Search = request.Search
        };

        var spec = new FichajeSpecification(fichajeSpecificationParams);
        var fichajes = await _unitOfWork.Repository<Fichaje>().GetAllWithSpec(spec);
        var specCount = new FichajeForCountingSpecification(fichajeSpecificationParams);
        var totalFichajes = await _unitOfWork.Repository<Fichaje>().CountAsync(specCount);

        var rounded = Math.Ceiling(Convert.ToDecimal(totalFichajes) / Convert.ToDecimal(request.PageSize));
        var totalPages = (int)rounded;

        var data = _mapper.Map<List<FichajeVm>>(fichajes);
        var fichajeByPage= fichajes.Count();
        var paginator = new PaginationVm<FichajeVm>
        {
            Count = totalFichajes,
            Data = data,
            PageCount = totalPages,
            PageIndex = request.PageIndex,
            PageSize = request.PageSize,
            ResultsByPage = fichajeByPage
        };

        return paginator;
    }
}