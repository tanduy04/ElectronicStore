using ElectronicStore.Application.Common.Behaviors;
using ElectronicStore.Application.Features.Products;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace ElectronicStore.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;

        services.AddMediatR(config =>
        {
            config.RegisterServicesFromAssembly(assembly);
            config.AddOpenBehavior(typeof(LoggingBehavior<,>));
            config.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });
        services.AddValidatorsFromAssembly(assembly, includeInternalTypes: true);
        services.AddScoped<ProductReader>();

        return services;
    }
}
