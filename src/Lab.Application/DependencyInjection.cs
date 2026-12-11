using Lab.Application.Items.Interfaces;
using Lab.Application.Items.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Lab.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IItemService, ItemService>();
        return services;
    }
}
