using Microsoft.Extensions.DependencyInjection;

namespace BuscaSalud.IOC;

public static class ApplicationDependencies
{
    public static IServiceCollection AddApplicationDependencies(this IServiceCollection services)
    {
        return services;
    }
}
