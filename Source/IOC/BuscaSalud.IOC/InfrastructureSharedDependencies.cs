using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BuscaSalud.IOC;

public static class InfrastructureSharedDependencies
{
    public static IServiceCollection AddInfrastructureShared(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        return services;
    }
}
