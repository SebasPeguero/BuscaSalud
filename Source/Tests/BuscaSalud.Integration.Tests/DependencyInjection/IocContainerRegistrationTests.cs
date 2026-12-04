using BuscaSalud.IOC;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace BuscaSalud.Integration.Tests.DependencyInjection;

public class IocContainerRegistrationTests
{
    [Fact]
    public void IocModules_ShouldRegisterAndBuildServiceProviderCleanly()
    {
        var services = new ServiceCollection();
        var configuration = new ConfigurationBuilder().Build();

        services.AddApplicationDependencies();
        services.AddInfrastructurePersistence(configuration);
        services.AddInfrastructureIdentity(configuration);
        services.AddInfrastructureShared(configuration);

        using var provider = services.BuildServiceProvider();
        provider.Should().NotBeNull();
    }
}
