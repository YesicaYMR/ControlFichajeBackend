using AutoMapper;
using catasa.Application.Features.TiposAusencia.Vms;
using catasa.Application.Persistence;
using Catasa.Domain;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Math.EC.Rfc7748;

namespace Catasa.Application.Features.TiposAusencia.Query.GetTiposAusencia;

public class GetTiposAusenciaQueryHandler : IRequestHandler<GetTiposAusenciaQuery, IReadOnlyList<TipoAusenciaVm>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetTiposAusenciaQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<TipoAusenciaVm>> Handle(GetTiposAusenciaQuery request, CancellationToken cancellationToken)
    {
        var tiposAusencia = await _unitOfWork.Repository<TipoAusencia>().GetAsync(null, x=> x.OrderBy(t => t.Description), string.Empty, false);
        return _mapper.Map<IReadOnlyList<TipoAusenciaVm>>(tiposAusencia);
        
    }
}