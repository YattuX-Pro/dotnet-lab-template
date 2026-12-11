using Lab.Application.Behaviors;
using Lab.Application.Messaging.Interfaces;
using Lab.Application.Messaging.Senders;
using Mapster;
using Microsoft.Extensions.DependencyInjection;

namespace Lab.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;

        // Charge toutes les configurations Mapster (classes IRegister des dossiers Mappings).
        TypeAdapterConfig.GlobalSettings.Scan(assembly);

        services.AddScoped<ISender, Sender>();
        AddRequestHandlers(services);

        // Pipeline : chaque message traverse ces comportements, dans cet ordre, avant son handler.
        // Pour en ajouter un (validation, transaction...), ajoutez une ligne ici : aucun handler ne change.
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));

        return services;
    }

    // Enregistre chaque classe qui implémente IRequestHandler<,> : un nouveau handler est pris en compte
    // sans toucher à ce fichier.
    private static void AddRequestHandlers(IServiceCollection services)
    {
        var handlers = typeof(DependencyInjection).Assembly.GetTypes()
            .Where(type => type is { IsClass: true, IsAbstract: false, IsGenericTypeDefinition: false });

        foreach (var handler in handlers)
        {
            var contracts = handler.GetInterfaces()
                .Where(contract => contract.IsGenericType
                    && contract.GetGenericTypeDefinition() == typeof(IRequestHandler<,>));

            foreach (var contract in contracts)
            {
                services.AddScoped(contract, handler);
            }
        }
    }
}
