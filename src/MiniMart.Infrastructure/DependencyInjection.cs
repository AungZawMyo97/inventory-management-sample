using Microsoft.Extensions.DependencyInjection;
using MiniMart.Application.Demo;
using MiniMart.Application.Dashboard;
using MiniMart.Infrastructure.Dashboard;
using MiniMart.Infrastructure.Demo;

namespace MiniMart.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<IDemoInventoryStore, InMemoryDemoInventoryStore>();
        services.AddScoped<IDashboardService, DashboardService>();

        return services;
    }
}
