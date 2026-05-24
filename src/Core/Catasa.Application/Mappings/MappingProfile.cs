using AutoMapper;
using catasa.Application.Features.Fichajes.Vms;
using catasa.Application.Features.Vacaciones.Vms;
using catasa.Application.Features.Ausencias.Vms;
using catasa.Application.Features.TiposAusencia.Vms;
using Catasa.Domain;

namespace Catasa.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
       CreateMap<Fichaje, FichajeVm>()
       .ForMember(f => f.EmpleadoNombre, x => x.MapFrom(e => e.Empleado.Nombre));

       CreateMap<Vacaciones, VacacionesVm>()
       .ForMember(v => v.EmpleadoNombre, x => x.MapFrom(e => e.Empleado.Nombre));

       CreateMap<Ausencia, AusenciaVm>()
       .ForMember(a => a.EmpleadoNombre, x => x.MapFrom(e => e.Empleado.Nombre));

       CreateMap<TipoAusencia, TipoAusenciaVm>();
    }
}
