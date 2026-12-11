using Lab.Application.Items.Interfaces;
using Lab.Application.Items.Services;
using Mapster;
using Microsoft.Extensions.DependencyInjection;

namespace Lab.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Charge toutes les configurations Mapster (classes IRegister des dossiers Mappings).
        TypeAdapterConfig.GlobalSettings.Scan(typeof(DependencyInjection).Assembly);

        services.AddScoped<IItemService, ItemService>();
        return services;
    }
}
