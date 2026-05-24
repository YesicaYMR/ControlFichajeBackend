using AutoMapper;
using catasa.Application.Features.Vacaciones.Vms;
using catasa.Application.Persistence;
using Catasa.Application.Exceptions;
using Catasa.Domain;
using MediatR;
using Microsoft.AspNetCore.Identity;
using VacacionesEntity = Catasa.Domain.Vacaciones;

namespace Catasa.Application.Features.Vacaciones.Commands.AddVacaciones;

public class AddVacacionesCommandHandler : IRequestHandler<AddVacacionesCommand, VacacionesVm>
{
    
    private readonly UserManager<Empleado> _userManager;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

public AddVacacionesCommandHandler(UserManager<Empleado> userManager,IUnitOfWork unitOfWork, IMapper mapper)
    {
       _userManager = userManager; 
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<VacacionesVm> Handle(AddVacacionesCommand request, CancellationToken cancellationToken)
    {
        var existente = await _userManager.FindByIdAsync(request.EmpleadoId);
        if (existente==null)
        {
            throw new BadRequestException($"No existe el usuario {request.EmpleadoId}");
        }
        var vacaciones = new VacacionesEntity
        {
            EmpleadoId = request.EmpleadoId,
            FechaInicio = request.FechaInicio,
            FechaFin = request.FechaFin
        };
        var result = await _unitOfWork.Repository<VacacionesEntity>().AddAsync(vacaciones);
        return _mapper.Map<VacacionesVm>(result);
    }
}

