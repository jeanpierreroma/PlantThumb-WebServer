using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using PlantThumb.Application.Interfaces;
using PlantThumb.Application.Services;

namespace PlantThumb.Application.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(typeof(ServiceCollectionExtensions).Assembly);
        services.AddScoped<IVegetablesService, VegetablesService>();
        services.AddScoped<IPestsService, PestsService>();

        return services;
    }
}
