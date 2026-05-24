using System.Drawing;
using AutoMapper;
using Catasa.Application.Behaviors;
using Catasa.Application.Mappings;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Catasa.Application;

public static class ApplicationServiceRegistration
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
    {
        var mapperConfig= new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>());
        IMapper mapper=mapperConfig.CreateMapper();
        services.AddSingleton(mapper);
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(UnhandledExceptionBehavior<,>));
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        return services;
    }
}