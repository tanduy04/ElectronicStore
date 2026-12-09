using System.Reflection;
using ElectronicStore.Application.Abstractions.Events;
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
            config.AddOpenBehavior(typeof(CachingBehavior<,>));
            config.AddOpenBehavior(typeof(CacheInvalidationBehavior<,>));
        });
        services.AddValidatorsFromAssembly(assembly, includeInternalTypes: true);
        services.AddScoped<ProductReader>();
        services.AddDomainEventHandlers(assembly);

        return services;
    }

    /// <summary>Registers every <see cref="IDomainEventHandler{TEvent}"/>, once per event it handles.</summary>
    private static void AddDomainEventHandlers(this IServiceCollection services, Assembly assembly)
    {
        var registrations = assembly.GetTypes()
            .Where(type => type is { IsClass: true, IsAbstract: false })
            .SelectMany(type => type.GetInterfaces()
                .Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IDomainEventHandler<>))
                .Select(contract => (contract, type)));

        foreach (var (contract, type) in registrations)
            services.AddScoped(contract, type);
    }
}
