using AutoMapper;
using catasa.Application.Features.Ausencias.Vms;
using catasa.Application.Persistence;
using Catasa.Application.Exceptions;
using Catasa.Domain;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Catasa.Application.Features.Ausencias.Commands.AddAusencia;

public class AddAusenciaCommandHandler : IRequestHandler<AddAusenciaCommand, AusenciaVm>
{
    
    private readonly UserManager<Empleado> _userManager;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

public AddAusenciaCommandHandler(UserManager<Empleado> userManager,IUnitOfWork unitOfWork, IMapper mapper)
    {
       _userManager = userManager; 
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<AusenciaVm> Handle(AddAusenciaCommand request, CancellationToken cancellationToken)
    {
        var existente = await _userManager.FindByIdAsync(request.EmpleadoId);
        if (existente==null)
        {
            throw new BadRequestException($"No existe el usuario {request.EmpleadoId}");
        }
        var ausencia = new Ausencia
        {
            EmpleadoId = request.EmpleadoId,
            FechaInicio = request.FechaInicio,
            FechaFin = request.FechaFin,
            TipoAusenciaId = request.TipoAusenciaId
        };
        var result = await _unitOfWork.Repository<Ausencia>().AddAsync(ausencia);
        return _mapper.Map<AusenciaVm>(result);
    }
}

