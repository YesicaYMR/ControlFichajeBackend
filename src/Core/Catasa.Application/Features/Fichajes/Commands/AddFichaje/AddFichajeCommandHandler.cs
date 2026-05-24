using AutoMapper;
using catasa.Application.Features.Fichajes.Vms;
using catasa.Application.Persistence;
using Catasa.Application.Exceptions;
using Catasa.Domain;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Catasa.Application.Features.Fichajes.Commands.AddFichaje;

public class AddFichajeCommandHandler : IRequestHandler<AddFichajeCommand, FichajeVm>
{
    
    private readonly UserManager<Empleado> _userManager;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

public AddFichajeCommandHandler(UserManager<Empleado> userManager,IUnitOfWork unitOfWork, IMapper mapper)
    {
       _userManager = userManager; 
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<FichajeVm> Handle(AddFichajeCommand request, CancellationToken cancellationToken)
    {
        var existente = await _userManager.FindByIdAsync(request.EmpleadoId);
        if (existente==null)
        {
            throw new BadRequestException($"No existe el usuario {request.EmpleadoId}");
        }
        var zonaHoraria = TimeZoneInfo.FindSystemTimeZoneById("Romance Standard Time");
        var ahora = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, zonaHoraria);
        var fichaje = new Fichaje
        {
            EmpleadoId = request.EmpleadoId,
            Fecha = ahora,
            HoraEntrada = ahora.TimeOfDay,
            TipoFichaje = request.TipoFichaje
        };
        var result = await _unitOfWork.Repository<Fichaje>().AddAsync(fichaje);
        return _mapper.Map<FichajeVm>(result);
    }
}

